using AiSprintManager.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AiSprintManager.Application.Features.Skills;

public record GetSkillsQuery : IRequest<IReadOnlyList<SkillDto>>;

public class GetSkillsQueryHandler : IRequestHandler<GetSkillsQuery, IReadOnlyList<SkillDto>>
{
    private readonly IApplicationDbContext _db;

    public GetSkillsQueryHandler(IApplicationDbContext db) => _db = db;

    public async Task<IReadOnlyList<SkillDto>> Handle(GetSkillsQuery request, CancellationToken cancellationToken)
    {
        return await _db.Skills
            .OrderBy(s => s.Name)
            .Select(s => new SkillDto(s.Id, s.Name))
            .ToListAsync(cancellationToken);
    }
}
