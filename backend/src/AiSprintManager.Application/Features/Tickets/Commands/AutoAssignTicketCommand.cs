using AiSprintManager.Application.Assignment;
using AiSprintManager.Application.Common.Exceptions;
using FluentValidation;
using MediatR;

namespace AiSprintManager.Application.Features.Tickets.Commands;

public record AssignmentScoreDto(
    Guid UserId,
    string Name,
    double Total,
    double SkillScore,
    double CapacityScore,
    double BandScore,
    int RemainingCapacity,
    bool IsEligible,
    string Reason);

/// <summary>Runs the deterministic engine and assigns the ticket to the top candidate.</summary>
public record AutoAssignTicketCommand(Guid TicketId) : IRequest<AssignmentScoreDto>;

public class AutoAssignTicketCommandValidator : AbstractValidator<AutoAssignTicketCommand>
{
    public AutoAssignTicketCommandValidator()
    {
        RuleFor(x => x.TicketId).NotEmpty();
    }
}

public class AutoAssignTicketCommandHandler : IRequestHandler<AutoAssignTicketCommand, AssignmentScoreDto>
{
    private readonly ITicketAssignmentService _assignment;

    public AutoAssignTicketCommandHandler(ITicketAssignmentService assignment) => _assignment = assignment;

    public async Task<AssignmentScoreDto> Handle(AutoAssignTicketCommand request, CancellationToken cancellationToken)
    {
        var chosen = await _assignment.AutoAssignAsync(request.TicketId, cancellationToken);
        if (chosen is null)
        {
            throw new BusinessRuleException("No team members are available to assign this ticket.");
        }

        return chosen.ToDto();
    }
}

internal static class AssignmentScoreMapping
{
    public static AssignmentScoreDto ToDto(this CandidateScore c) =>
        new(c.UserId, c.Name, c.Total, c.SkillScore, c.CapacityScore, c.BandScore, c.RemainingCapacity, c.IsEligible, c.Reason);
}
