using AiSprintManager.Application.Common.Exceptions;
using AiSprintManager.Application.Common.Interfaces;
using AiSprintManager.Domain.Entities;
using AiSprintManager.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AiSprintManager.Application.Features.Users;

public record CreateUserCommand(
    string Name,
    string Email,
    string Password,
    Role Role,
    BandLevel BandLevel,
    int CapacityPerSprint,
    IReadOnlyList<UserSkillInput> Skills) : IRequest<UserDto>;

public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(120);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8).MaximumLength(128);
        RuleFor(x => x.Role).IsInEnum();
        RuleFor(x => x.BandLevel).IsInEnum();
        RuleFor(x => x.CapacityPerSprint).GreaterThan(0).LessThanOrEqualTo(100);
        RuleForEach(x => x.Skills).ChildRules(s => s.RuleFor(i => i.Proficiency).IsInEnum());
    }
}

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, UserDto>
{
    private readonly IApplicationDbContext _db;
    private readonly IPasswordHasher _hasher;

    public CreateUserCommandHandler(IApplicationDbContext db, IPasswordHasher hasher)
    {
        _db = db;
        _hasher = hasher;
    }

    public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (await _db.Users.AnyAsync(u => u.Email == email, cancellationToken))
        {
            throw new BusinessRuleException("A user with this email already exists.");
        }

        var skillIds = request.Skills.Select(s => s.SkillId).Distinct().ToList();
        var validSkillIds = await _db.Skills
            .Where(s => skillIds.Contains(s.Id))
            .Select(s => s.Id)
            .ToListAsync(cancellationToken);

        var missing = skillIds.Except(validSkillIds).ToList();
        if (missing.Count != 0)
        {
            throw new NotFoundException($"Unknown skill ids: {string.Join(", ", missing)}");
        }

        var user = new User
        {
            Name = request.Name.Trim(),
            Email = email,
            PasswordHash = _hasher.Hash(request.Password),
            Role = request.Role,
            BandLevel = request.BandLevel,
            CapacityPerSprint = request.CapacityPerSprint
        };

        foreach (var skill in request.Skills)
        {
            user.Skills.Add(new UserSkill { SkillId = skill.SkillId, Proficiency = skill.Proficiency });
        }

        _db.Users.Add(user);
        await _db.SaveChangesAsync(cancellationToken);

        var names = await _db.Skills
            .Where(s => skillIds.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id, s => s.Name, cancellationToken);

        var skillDtos = user.Skills
            .Select(s => new UserSkillDto(s.SkillId, names.GetValueOrDefault(s.SkillId, string.Empty), s.Proficiency))
            .ToList();

        return new UserDto(user.Id, user.Name, user.Email, user.Role, user.BandLevel, user.CapacityPerSprint, skillDtos);
    }
}
