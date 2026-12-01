using Volo.Abp.Application.Dtos;

namespace BaseModule.GetListDtos;

public class GetFilterListDto : PagedAndSortedResultRequestDto
{
    public string Filter { get; set; }

    public GetFilterListDto()
    {
        MaxResultCount = MaxMaxResultCount;
    }
}
