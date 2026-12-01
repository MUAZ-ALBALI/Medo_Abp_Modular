namespace AttachmentModule.Attachments;

public static class AttachmentSettings
{
    private const string Prefix = "AttachmentSettings";

    //TODO: add new option to Enable/Disable sync to Cloudflare ber attachment
    public class AttachmentLimitation
    {
        private const string LimitationPrefix = Prefix + ".Limitation";

        public const string AcceptFiles = LimitationPrefix + ".{0}.AcceptFiles";
        public const string AllowedExtensions = LimitationPrefix + ".{0}.AllowedExtensions";
        public const string ItemLimit = LimitationPrefix + ".{0}.ItemLimit";
        public const string SizeLimit = LimitationPrefix + ".{0}.SizeLimit";

        public const string CompressImage = LimitationPrefix + ".{0}.CompressImage";
        public const string AllowWatermark = LimitationPrefix + ".{0}.AllowWatermark";
        public const string WatermarkPosition = LimitationPrefix + ".{0}.WatermarkPosition";
        public const string Watermark_Persentage_Size = LimitationPrefix + ".{0}.Watermark_Persentage_Size";
        public const string Watermark_Opacity = LimitationPrefix + ".{0}.Watermark_Opacity";
        public const string Watermark_Margin_X = LimitationPrefix + ".{0}.Watermark_Margin_X";
        public const string Watermark_Margin_Y = LimitationPrefix + ".{0}.Watermark_Margin_Y";

        public const string LastStartProcess = LimitationPrefix + ".{0}.LastStartProcess";
    }

    public class Cloudflare
    {
        private const string CloudflarePrefix = Prefix + ".Cloudflare";

        public const string IsEnabled = CloudflarePrefix + ".IsEnabled";
        public const string AccountId = CloudflarePrefix + ".AccountId";
        public const string AccountHash = CloudflarePrefix + ".AccountHash";
        public const string ApiToken = CloudflarePrefix + ".ApiToken";
    }

}
