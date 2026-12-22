namespace Noo.Api.Media.DTO;

public interface IHasPresignedMedia
{
    IEnumerable<MediaDTO?> GetMediaForPresigning();
}
