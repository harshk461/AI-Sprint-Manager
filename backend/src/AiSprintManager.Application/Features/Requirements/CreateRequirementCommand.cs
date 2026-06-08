using AiSprintManager.Application.Common.Exceptions;
using AiSprintManager.Application.Common.Interfaces;
using AiSprintManager.Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AiSprintManager.Application.Features.Requirements;

public record CreateRequirementCommand(Guid ProjectId, string Title, string Description) : IRequest<Guid>;

public class CreateRequirementCommandValidator : AbstractValidator<CreateRequirementCommand>
{
    public CreateRequirementCommandValidator()
    {
        RuleFor(x => x.ProjectId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(4000);
    }
}

public class CreateRequirementCommandHandler : IRequestHandler<CreateRequirementCommand, Guid>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUser _currentUser;

    public CreateRequirementCommandHandler(IApplicationDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<Guid> Handle(CreateRequirementCommand request, CancellationToken cancellationToken)
    {
        if (!await _db.Projects.AnyAsync(p => p.Id == request.ProjectId, cancellationToken))
        {
            throw new NotFoundException(nameof(Project), request.ProjectId);
        }

        var requirement = new Requirement
        {
            ProjectId = request.ProjectId,
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            CreatedBy = _currentUser.GetRequiredUserId()
        };

        _db.Requirements.Add(requirement);
        await _db.SaveChangesAsync(cancellationToken);

        return requirement.Id;
    }
}
