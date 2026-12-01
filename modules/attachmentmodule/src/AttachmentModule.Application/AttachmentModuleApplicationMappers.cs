using AttachmentModule.Attachments;
using Riok.Mapperly.Abstractions;
using Volo.Abp.Mapperly;

namespace AttachmentModule;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class AttachmentMapper : MapperBase<Attachment, AttachmentDto>
{
    public override partial AttachmentDto Map(Attachment source);
    public override partial void Map(Attachment source, AttachmentDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class AttachmentEtoMapper : MapperBase<Attachment, AttachmentEto>
{
    public override partial AttachmentEto Map(Attachment source);
    public override partial void Map(Attachment source, AttachmentEto destination);
}