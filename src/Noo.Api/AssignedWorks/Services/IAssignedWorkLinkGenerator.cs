using Noo.Api.Core.Utils;

namespace Noo.Api.AssignedWorks.Services;

public interface IAssignedWorkLinkGenerator
{
    FrontendLink GenerateViewLink(Ulid assignedWorkId);
}
