using AutoFilterer.Attributes;
using AutoFilterer.Types;
using Noo.Api.SavedTasks.Models;

namespace Noo.Api.SavedTasks.Filters;

[PossibleSortings(nameof(SavedTaskModel.CreatedAt))]
public class SavedTaskFilter : PaginationFilterBase
{
    /// <summary>
    /// Matched against the work's title and its subject's name
    /// </summary>
    [IgnoreFilter]
    public string? Search { get; set; }

    /// <summary>
    /// Subjects to keep
    /// </summary>
    [IgnoreFilter]
    public IEnumerable<Ulid>? SubjectId { get; set; }
}
