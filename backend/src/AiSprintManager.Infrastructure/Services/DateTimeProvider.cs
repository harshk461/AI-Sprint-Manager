using AiSprintManager.Application.Common.Interfaces;

namespace AiSprintManager.Infrastructure.Services;

public class DateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}
