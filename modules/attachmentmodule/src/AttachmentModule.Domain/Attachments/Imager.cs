using BaseModule.Attachments;
using ImageMagick;
using System.IO;
using System.Threading.Tasks;

namespace AttachmentModule.Attachments;

public class Imager
{
    public static async Task<Stream> CompressAsync(Stream stream, string fileExtension)
    {
        if (fileExtension == ".gif")
            return stream;

        using var image = new MagickImage(stream);

        image.Strip();
        image.Quality = 75;
        image.Format = MagickFormat.WebP;

        return new MemoryStream(image.ToByteArray());
    }

    public static async Task<Stream> ApplyWatermarkAsync(byte[] image_stream, string fileExtension,
        byte[] watermark_Stream, WatermarkPosition watermarkPosition, int watermark_margin_x, int watermark_margin_y,
        int watermark_persentage_size, double watermark_opacity)
    {
        using var watermarkImage = new MagickImage(watermark_Stream);

        if (fileExtension == ".gif")
        {
            //https://github.com/dlemstra/Magick.NET/blob/main/docs/ResizeImage.md
            using var collection = new MagickImageCollection(image_stream);
            var i = 0;
            foreach (var image in collection)
            {
                //apply configuration to first frame only
                if (i++ == 0)
                    await ApplyWatermarkResizeAndOpacityAsync(image, watermarkImage, watermark_persentage_size, watermark_opacity);

                ApplyWatermarkPosition(image, watermarkImage, watermarkPosition, watermark_margin_x, watermark_margin_y);
            }

            return new MemoryStream(collection.ToByteArray());
        }
        else
        {
            using var image = new MagickImage(image_stream);

            await ApplyWatermarkResizeAndOpacityAsync(image, watermarkImage, watermark_persentage_size, watermark_opacity);

            ApplyWatermarkPosition(image, watermarkImage, watermarkPosition, watermark_margin_x, watermark_margin_y);

            return new MemoryStream(image.ToByteArray());
        }
    }

    private static async Task ApplyWatermarkResizeAndOpacityAsync(IMagickImage<byte> image, MagickImage watermarkImage,
        int watermark_persentage_size, double watermark_opacity)
    {
        if (watermark_persentage_size > 0)
        {
            var width = image.Width * (uint)watermark_persentage_size / 100;
            var widthChangePercentage = width * 100 / watermarkImage.Width;
            var height = image.Height * widthChangePercentage / 100;
            watermarkImage.Resize(width, height);
        }

        if (watermark_opacity < 1)
        {
            // Ensure alpha channel and apply opacity
            watermarkImage.Alpha(AlphaAction.Set);
            watermarkImage.Evaluate(Channels.Alpha, EvaluateOperator.Multiply, watermark_opacity);
        }
    }

    private static void ApplyWatermarkPosition(IMagickImage<byte> image, MagickImage watermarkImage,
        WatermarkPosition watermarkPosition, int watermark_margin_x, int watermark_margin_y)
    {
        int x;
        int y;
        if (watermarkPosition == WatermarkPosition.LeftTop)
        {
            x = 0;
            y = 0;
        }
        else if (watermarkPosition == WatermarkPosition.CenterTop)
        {
            x = (int)image.Width / 2 - (int)watermarkImage.Width / 2;
            y = 0;
        }
        else if (watermarkPosition == WatermarkPosition.RightTop)
        {
            x = (int)image.Width - (int)watermarkImage.Width;
            y = 0;
        }
        else if (watermarkPosition == WatermarkPosition.LeftMiddle)
        {
            x = 0;
            y = (int)image.Height / 2 - (int)watermarkImage.Height / 2;
        }
        else if (watermarkPosition == WatermarkPosition.Center)
        {
            x = (int)image.Width / 2 - (int)watermarkImage.Width / 2;
            y = (int)image.Height / 2 - (int)watermarkImage.Height / 2;
        }
        else if (watermarkPosition == WatermarkPosition.RightMiddle)
        {
            x = (int)image.Width - (int)watermarkImage.Width;
            y = (int)image.Height / 2 - (int)watermarkImage.Height / 2;
        }
        else if (watermarkPosition == WatermarkPosition.LeftBottom)
        {
            x = 0;
            y = (int)image.Height - (int)watermarkImage.Height;
        }
        else if (watermarkPosition == WatermarkPosition.CenterBottom)
        {
            x = (int)image.Width / 2 - (int)watermarkImage.Width / 2;
            y = (int)image.Height - (int)watermarkImage.Height;
        }
        else //RightBottom
        {
            x = (int)image.Width - (int)watermarkImage.Width;
            y = (int)image.Height - (int)watermarkImage.Height;
        }

        x += watermark_margin_x;
        y += watermark_margin_y;

        image.Composite(watermarkImage, x, y, CompositeOperator.Over);
    }
}
