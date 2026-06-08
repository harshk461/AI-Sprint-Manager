using AiSprintManager.Application.Common.Exceptions;
using AiSprintManager.Application.Common.Interfaces;
using AiSprintManager.Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AiSprintManager.Application.Features.Skills;

public record CreateSkillCommand(string Name) : IRequest<SkillDto>;

public class CreateSkillCommandValidator : AbstractValidator<CreateSkillCommand>
{
    public CreateSkillCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(80);
    }
}

public class CreateSkillCommandHandler : IRequestHandler<CreateSkillCommand, SkillDto>
{
    private readonly IApplicationDbContext _db;

    public CreateSkillCommandHandler(IApplicationDbContext db) => _db = db;

    public async Task<SkillDto> Handle(CreateSkillCommand request, CancellationToken cancellationToken)
    {
        var name = request.Name.Trim();
        if (await _db.Skills.AnyAsync(s => s.Name.ToLower() == name.ToLower(), cancellationToken))
        {
            throw new BusinessRuleException($"A skill named '{name}' already exists.");
        }

        var skill = new Skill { Name = name };
        _db.Skills.Add(skill);
        await _db.SaveChangesAsync(cancellationToken);

        return new SkillDto(skill.Id, skill.Name);
    }
}
