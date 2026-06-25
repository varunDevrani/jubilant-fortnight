using day10.Entities;

namespace day10.Dtos;

public class UserDto
{
    public string? FirstName {get; set;}
    public string? LastName {get; set;}
    public required string Email {get; set;}
    public required UserRole Role {get; set;}
    public required DateTimeOffset CreatedAt {get; set;}
    public required DateTimeOffset UpdatedAt {get; set;}
}