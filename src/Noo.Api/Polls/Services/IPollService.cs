using Noo.Api.Core.DataAbstraction.Db;
using Noo.Api.Polls.DTO;
using Noo.Api.Polls.Filters;
using Noo.Api.Polls.Models;
using SystemTextJsonPatch;

namespace Noo.Api.Polls.Services;

public interface IPollService
{
    Ulid CreatePoll(CreatePollDTO createPollDto);
    Task UpdatePollAsync(Ulid id, JsonPatchDocument<UpdatePollDTO> updatePollDto);
    void DeletePoll(Ulid id);
    Task<PollModel?> GetPollAsync(Ulid id);
    Task<SearchResult<PollModel>> GetPollsAsync(PollFilter filter);
    Task<SearchResult<PollParticipationModel>> GetUserParticipationsAsync(
        Ulid userId,
        PollParticipationFilter filter
    );
    Task ParticipateAsync(Ulid pollId, CreatePollParticipationDTO participationDto);
    Task<SearchResult<PollParticipationModel>> GetPollParticipationsAsync(
        Ulid pollId,
        PollParticipationFilter filter
    );
    Task<PollParticipationModel?> GetPollParticipationAsync(Ulid participationId);
    Task UpdatePollAnswerAsync(
        Ulid answerId,
        JsonPatchDocument<UpdatePollAnswerDTO> updateAnswerDto
    );
}
