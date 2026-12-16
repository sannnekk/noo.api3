using AutoFilterer.Attributes;
using AutoFilterer.Types;
using Noo.Api.Snippets.Models;

namespace Noo.Api.Snippets.Filters;

[PossibleSortings(nameof(SnippetModel.Name))]
public class SnippetFilter : PaginationFilterBase
{
    [CompareTo(nameof(SnippetModel.Name))]
    [ToLowerContainsComparison]
    public string? Search { get; set; }

    public Ulid? UserId { get; set; }
}
