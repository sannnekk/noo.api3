namespace Noo.Api.Core.DataAbstraction.Model;

public interface ISoftDeletableModel
{
    bool IsDeleted { get; set; }
}
