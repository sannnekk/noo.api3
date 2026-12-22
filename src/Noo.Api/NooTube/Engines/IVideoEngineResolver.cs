using Noo.Api.NooTube.Types;

namespace Noo.Api.NooTube.Engines;

public interface IVideoEngineResolver
{
    IVideoEngine Resolve(NooTubeServiceType serviceType);
}
