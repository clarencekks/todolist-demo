using Todolist.Web.Domain;

namespace Todolist.UnitTests.Support;

public sealed class FixedClock(DateTimeOffset utcNow) : IClock
{
    public DateTimeOffset UtcNow { get; set; } = utcNow;
}
