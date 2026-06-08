using AiSprintManager.Application.Common.Interfaces;
using AiSprintManager.Domain.Entities;
using AiSprintManager.Domain.Enums;
using FluentValidation;
using MediatR;

namespace AiSprintManager.Application.Features.Projects;

public record CreateProjectCommand(string Name, string Description) : IRequest<ProjectDto>;

public class CreateProjectCommandValidator : AbstractValidator<CreateProjectCommand>
{
    public CreateProjectCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Description).MaximumLength(2000);
    }
}

public class CreateProjectCommandHandler : IRequestHandler<CreateProjectCommand, ProjectDto>
{
    private readonly IApplicationDbContext _db;

    public CreateProjectCommandHandler(IApplicationDbContext db) => _db = db;

    public async Task<ProjectDto> Handle(CreateProjectCommand request, CancellationToken cancellationToken)
    {
        var project = new Project
        {
            Name = request.Name.Trim(),
            Description = request.Description?.Trim() ?? string.Empty,
            Status = ProjectStatus.Active
        };

        _db.Projects.Add(project);
        await _db.SaveChangesAsync(cancellationToken);

        return new ProjectDto(project.Id, project.Name, project.Description, project.Status, project.CreatedAt, 0, 0);
    }
}
