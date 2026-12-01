using System;
using System.ComponentModel.DataAnnotations;

namespace BaseModule.Attachments;

public class BaseAttachmentsSettingsDto
{
    [MaxLength(1024)]
    public string AcceptFiles { get; set; }

    [Required]
    [MaxLength(1024)]
    [RegularExpression(@"^\.[a-z0-9]+(?:,\.[a-z0-9]+)*$")]
    public string AllowedExtensions { get; set; }

    [Required]
    [Range(1, 1000)]
    public int ItemLimit { get; set; }

    [Required]
    //More than 30MB, error will be thrown: The max request body size is 30000000 bytes
    //TODO: enable chunking in fineuploader.js and FineController
    [Range(1, 30000000)]
    public long SizeLimit { get; set; }
}

public class AttachmentsSettingsDto : BaseAttachmentsSettingsDto
{
    [Required]
    public string AttachmentOwner { get; set; }
    public string EntityLocalizationKey { get; set; }

    #region Photo settings

    public bool CompressImage { get; set; }

    public bool AllowWatermark { get; set; }

    [System.Text.Json.Serialization.JsonConverter(typeof(System.Text.Json.Serialization.JsonStringEnumConverter))]
    public WatermarkPosition WatermarkPosition { get; set; }

    /// <summary>
    /// Watermark size as a Persentage of the image size, allowed values: 0 - 100, 
    /// 0 means no resize, use the original size of the watermark image
    /// </summary>
    [Range(0, 100)]
    public int Watermark_Persentage_Size { get; set; }

    /// <summary>
    /// allowed values: 0.1 - 1 , 1 means full opacity (default image, no change)
    /// </summary>
    [Range(0.1, 1)]
    public double Watermark_Opacity { get; set; } = 1;

    [Range(0, 1000)]
    public int Watermark_Margin_X { get; set; }
    [Range(0, 1000)]
    public int Watermark_Margin_Y { get; set; }

    public string WatermarkUuid { get; set; }

    public DateTime? LastStartProcess { get; set; }

    #endregion
}