using AiSprintManager.Application.Assignment;
using AiSprintManager.Application.Features.Tickets.Commands;
using MediatR;

namespace AiSprintManager.Application.Features.Tickets.Queries;

/// <summary>Returns the ranked candidate scores for a ticket without performing the assignment.</summary>
public record PreviewAssignmentQuery(Guid TicketId) : IRequest<IReadOnlyList<AssignmentScoreDto>>;

public class PreviewAssignmentQueryHandler : IRequestHandler<PreviewAssignmentQuery, IReadOnlyList<AssignmentScoreDto>>
{
    private readonly ITicketAssignmentService _assignment;

    public PreviewAssignmentQueryHandler(ITicketAssignmentService assignment) => _assignment = assignment;

    public async Task<IReadOnlyList<AssignmentScoreDto>> Handle(PreviewAssignmentQuery request, CancellationToken cancellationToken)
    {
        var result = await _assignment.PreviewAsync(request.TicketId, cancellationToken);
        return result.RankedCandidates.Select(c => c.ToDto()).ToList();
    }
}
