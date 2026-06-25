namespace day10.Entities;


public enum UserRole
{
    Admin = 0,
    User = 1
}

public class User: BaseEntity
{
    public string? FirstName {get; set;}
    public string? LastName {get; set;}
    public required string Email {get; set;}
    public required string PasswordHash {get; set;}
    public required UserRole Role {get; set;}
}


