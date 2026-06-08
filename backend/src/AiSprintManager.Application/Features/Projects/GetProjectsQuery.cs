using AiSprintManager.Application.Common.Exceptions;
using AiSprintManager.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AiSprintManager.Application.Features.Projects;

public record GetProjectsQuery : IRequest<IReadOnlyList<ProjectDto>>;

public class GetProjectsQueryHandler : IRequestHandler<GetProjectsQuery, IReadOnlyList<ProjectDto>>
{
    private readonly IApplicationDbContext _db;

    public GetProjectsQueryHandler(IApplicationDbContext db) => _db = db;

    public async Task<IReadOnlyList<ProjectDto>> Handle(GetProjectsQuery request, CancellationToken cancellationToken)
    {
        return await _db.Projects
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new ProjectDto(
                p.Id, p.Name, p.Description, p.Status, p.CreatedAt,
                p.Requirements.Count, p.Tickets.Count))
            .ToListAsync(cancellationToken);
    }
}

public record GetProjectByIdQuery(Guid Id) : IRequest<ProjectDto>;

public class GetProjectByIdQueryHandler : IRequestHandler<GetProjectByIdQuery, ProjectDto>
{
    private readonly IApplicationDbContext _db;

    public GetProjectByIdQueryHandler(IApplicationDbContext db) => _db = db;

    public async Task<ProjectDto> Handle(GetProjectByIdQuery request, CancellationToken cancellationToken)
    {
        var project = await _db.Projects
            .Where(p => p.Id == request.Id)
            .Select(p => new ProjectDto(
                p.Id, p.Name, p.Description, p.Status, p.CreatedAt,
                p.Requirements.Count, p.Tickets.Count))
            .FirstOrDefaultAsync(cancellationToken);

        return project ?? throw new NotFoundException(nameof(Domain.Entities.Project), request.Id);
    }
}
