using System.ComponentModel.DataAnnotations;

namespace Template.Shared.Request;

public abstract class RequestParams
{

    [Range(1, int.MaxValue)]
    public int PageNumber { get; set; } = 1;

    [Range(2, 20)]
    public int PageSize { get; set; } = 2;

}

public class TemplateItemRequestParams : RequestParams
{
    [MaxLength(100)]
    public string? SearchTerm { get; set; }
}
