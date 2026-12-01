using System.IO.Compression;
using Pluginz.Discovery;
using Pluginz.Hosting;

namespace Pluginz.Management;

internal sealed class PluginArchiveInstaller(
    PluginRuntime runtime,
    IPluginFolderInstaller folderInstaller,
    ILogger<PluginArchiveInstaller> logger,
    IServiceProvider services) : IPluginArchiveInstaller
{
    private string Text(string key, params object[] arguments) => PluginzText.Format(services, key, arguments);

    private const int MaxEntries = 10_000;

    public async Task<Result<PluginInfo>> InstallAsync(Stream archive, string? fileName = null, CancellationToken cancellationToken = default)
    {
        if (!runtime.Options.AllowUpload)
        {
            return Result<PluginInfo>.Forbidden(Text(PluginzStrings.Errors.UploadOff));
        }

        string staging = Path.Combine(runtime.Paths.StagingRoot, Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(staging);

        try
        {
            var extracted = await ExtractAsync(archive, staging, cancellationToken);
            if (!extracted.IsSuccess)
            {
                return extracted.To<PluginInfo>();
            }

            string? root = FindRoot(staging);
            return root is null
                ? Result<PluginInfo>.Invalid(new ValidationError(
                    "Archive", Text(PluginzStrings.Errors.ZipNoManifest, PluginNames.ManifestFileName)))
                : await folderInstaller.InstallAsync(
                root,
                new PluginOriginRecord { Origin = PluginOrigin.Archive, Source = fileName },
                cancellationToken);
        }
        catch (InvalidDataException ex)
        {
            return Result<PluginInfo>.Invalid(new ValidationError("Archive", Text(PluginzStrings.Errors.InvalidZip, ex.Message)));
        }
        finally
        {
            TryDelete(staging);
        }
    }

    private async Task<Result> ExtractAsync(Stream archive, string staging, CancellationToken cancellationToken)
    {
        using var zip = new ZipArchive(archive, ZipArchiveMode.Read, leaveOpen: true);

        if (zip.Entries.Count > MaxEntries)
        {
            return Result.Invalid(new ValidationError("Archive", Text(PluginzStrings.Errors.ZipTooMany)));
        }

        // Plugins are code, so the unpacked size is capped well above the upload size but far below a zip bomb.
        long maxBytes = (long)runtime.Options.MaxUploadMegabytes * 1024 * 1024 * 4;
        long written = 0L;
        string stagingRoot = Path.GetFullPath(staging) + Path.DirectorySeparatorChar;

        foreach (var entry in zip.Entries)
        {
            cancellationToken.ThrowIfCancellationRequested();

            string destination = Path.GetFullPath(Path.Combine(staging, entry.FullName));
            if (!destination.StartsWith(stagingRoot, StringComparison.OrdinalIgnoreCase))
            {
                logger.LogWarning("Rejected zip entry {Entry}: it points outside the staging folder", entry.FullName);
                return Result.Invalid(new ValidationError("Archive", Text(PluginzStrings.Errors.UnsafePath, entry.FullName)));
            }

            if (string.IsNullOrEmpty(entry.Name))
            {
                Directory.CreateDirectory(destination);
                continue;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(destination)!);

            await using var source = entry.Open();
            await using var target = File.Create(destination);

            byte[] buffer = new byte[81920];
            int read;
            while ((read = await source.ReadAsync(buffer, cancellationToken)) > 0)
            {
                written += read;
                if (written > maxBytes)
                {
                    return Result.Invalid(new ValidationError("Archive", Text(PluginzStrings.Errors.ZipTooLarge)));
                }

                await target.WriteAsync(buffer.AsMemory(0, read), cancellationToken);
            }
        }

        return Result.Success();
    }

    /// <summary>The folder that holds the manifest: the staging folder itself, or its single child folder.</summary>
    private static string? FindRoot(string staging)
    {
        if (File.Exists(Path.Combine(staging, PluginNames.ManifestFileName)))
        {
            return staging;
        }

        string[] children = Directory.GetDirectories(staging);
        if (Directory.GetFiles(staging).Length == 0 && children.Length == 1)
        {
            string child = children[0];
            string name = Path.GetFileName(child);
            if (File.Exists(Path.Combine(child, PluginNames.ManifestFileName)) || File.Exists(Path.Combine(child, $"{name}.dll")))
            {
                return child;
            }
        }

        return null;
    }

    private static void TryDelete(string directory)
    {
        try
        {
            if (Directory.Exists(directory))
            {
                Directory.Delete(directory, recursive: true);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Best effort.
        }
    }
}