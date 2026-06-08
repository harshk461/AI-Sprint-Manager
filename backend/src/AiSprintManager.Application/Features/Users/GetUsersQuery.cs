using AiSprintManager.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AiSprintManager.Application.Features.Users;

public record GetUsersQuery : IRequest<IReadOnlyList<UserDto>>;

public class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, IReadOnlyList<UserDto>>
{
    private readonly IApplicationDbContext _db;

    public GetUsersQueryHandler(IApplicationDbContext db) => _db = db;

    public async Task<IReadOnlyList<UserDto>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        return await _db.Users
            .OrderBy(u => u.Name)
            .Select(u => new UserDto(
                u.Id,
                u.Name,
                u.Email,
                u.Role,
                u.BandLevel,
                u.CapacityPerSprint,
                u.Skills
                    .Select(s => new UserSkillDto(s.SkillId, s.Skill!.Name, s.Proficiency))
                    .ToList()))
            .ToListAsync(cancellationToken);
    }
}
