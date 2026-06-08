using AiSprintManager.Application.Common.Interfaces;
using AiSprintManager.Domain.Entities;
using AiSprintManager.Domain.Enums;
using FluentValidation;
using MediatR;

namespace AiSprintManager.Application.Features.Sprints.Commands;

public record CreateSprintCommand(string Name, DateTime StartDate, DateTime EndDate) : IRequest<Guid>;

public class CreateSprintCommandValidator : AbstractValidator<CreateSprintCommand>
{
    public CreateSprintCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(120);
        RuleFor(x => x.EndDate).GreaterThan(x => x.StartDate)
            .WithMessage("End date must be after the start date.");
    }
}

public class CreateSprintCommandHandler : IRequestHandler<CreateSprintCommand, Guid>
{
    private readonly IApplicationDbContext _db;

    public CreateSprintCommandHandler(IApplicationDbContext db) => _db = db;

    public async Task<Guid> Handle(CreateSprintCommand request, CancellationToken cancellationToken)
    {
        var sprint = new Sprint
        {
            Name = request.Name.Trim(),
            StartDate = DateTime.SpecifyKind(request.StartDate, DateTimeKind.Utc),
            EndDate = DateTime.SpecifyKind(request.EndDate, DateTimeKind.Utc),
            Status = SprintStatus.Planned
        };

        _db.Sprints.Add(sprint);
        await _db.SaveChangesAsync(cancellationToken);

        return sprint.Id;
    }
}
