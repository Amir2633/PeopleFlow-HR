using PeopleFlow.Application.Abstractions;

namespace PeopleFlow.Infrastructure.Shared;

public sealed class SystemClock : IClock
{
    public DateTime UtcNow => DateTime.UtcNow;
}