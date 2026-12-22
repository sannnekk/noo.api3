using Microsoft.EntityFrameworkCore;

namespace Noo.Api.Core.DataAbstraction.Db;

public interface IOnModelCreationExtension
{
    void OnModelCreating(ModelBuilder modelBuilder);
}
