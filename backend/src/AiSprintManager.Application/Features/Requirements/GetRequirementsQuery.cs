using AiSprintManager.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AiSprintManager.Application.Features.Requirements;

public record GetRequirementsQuery(Guid ProjectId) : IRequest<IReadOnlyList<RequirementDto>>;

public class GetRequirementsQueryHandler : IRequestHandler<GetRequirementsQuery, IReadOnlyList<RequirementDto>>
{
    private readonly IApplicationDbContext _db;

    public GetRequirementsQueryHandler(IApplicationDbContext db) => _db = db;

    public async Task<IReadOnlyList<RequirementDto>> Handle(GetRequirementsQuery request, CancellationToken cancellationToken)
    {
        return await _db.Requirements
            .Where(r => r.ProjectId == request.ProjectId)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new RequirementDto(
                r.Id,
                r.ProjectId,
                r.Title,
                r.Description,
                r.CreatedBy,
                r.CreatedByUser != null ? r.CreatedByUser.Name : null,
                r.CreatedAt,
                r.Tickets.Count))
            .ToListAsync(cancellationToken);
    }
}
