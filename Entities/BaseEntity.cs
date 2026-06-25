namespace day10.Entities;


public class BaseEntity
{
    public Guid Id {get; set;}
    public DateTimeOffset CreatedAt {get; set;} = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt {get; set;} = DateTimeOffset.UtcNow;
}