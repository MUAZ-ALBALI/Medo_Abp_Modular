using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace AttachmentModule.Attachments;

public static class AttachmentExtensions
{
    public const string Watermark_folder_name = "Watermarked";
    public static string WebRoot_Path => Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

    public static bool IsExist(this string path, string? webRootPath = null)
    {
        try
        {
            webRootPath ??= WebRoot_Path;

            var sourceFile = Path.Combine(webRootPath, path);
            return File.Exists(sourceFile);
        }
        catch
        {
            return false;
        }
    }

    public static AttachmentType GetAttachmentTypeByFileExtension(this string extension)
    {
        var photo = new string[] { ".jpg", ".jpeg", ".png", ".webp", ".gif", ".tiff", ".jfif" };
        var audio = new string[] { ".mp3", ".wav", ".wma", ".pcm", ".ogg", ".m4a" };
        var video = new string[] { ".mp4", ".avi", ".mov", ".flv", ".wmv" };
        var pdf = new string[] { ".pdf" };

        if (photo.Contains(extension)) return AttachmentType.Photo;
        if (audio.Contains(extension)) return AttachmentType.Audio;
        if (video.Contains(extension)) return AttachmentType.Video;
        if (pdf.Contains(extension)) return AttachmentType.PDF;

        return AttachmentType.Document;
    }

    #region IO Reade Write

    public static async Task<byte[]> ReadAllBytes(this string filePath)
    {
        return File.Exists(filePath) ? await File.ReadAllBytesAsync(filePath) : [];
    }

    public static async Task WriteAllBytesAsync(this string filePath, byte[] bytes)
    {
        await File.WriteAllBytesAsync(filePath, bytes);
    }

    public static async Task<string> ReadAllTextAsync(this string path, Encoding encoding)
    {
        await using var fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var streamReader = new StreamReader(fileStream, encoding);
        return await streamReader.ReadToEndAsync();
    }

    public static async Task WriteAllTextAsync(this string path, string contents, Encoding encoding)
    {
        await File.WriteAllTextAsync(path, contents, encoding);
    }

    //public static string ReadFormFile(IFormFile file)
    //{
    //    if (file == null || file.Length == 0)
    //    {
    //        return null;
    //    }

    //    using var reader = new StreamReader(file.OpenReadStream());
    //    return reader.ReadToEnd();
    //}
    //public static async Task<string> ReadFormFileAsync(IFormFile file)
    //{
    //    if (file == null || file.Length == 0)
    //    {
    //        return await Task.FromResult((string)null);
    //    }

    //    using var reader = new StreamReader(file.OpenReadStream());
    //    return await reader.ReadToEndAsync();
    //}

    #endregion IO Reade Write
}
