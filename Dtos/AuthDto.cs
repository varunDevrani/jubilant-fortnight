namespace day10.Dtos;

public class AuthSignupDto
{
    public string Email {get; set;} = string.Empty;
    public string Password {get; set;} = string.Empty;
    public string PasswordConfirm {get; set;} = string.Empty;
}


public class AuthLoginDto
{
    public string Email {get; set;} = string.Empty;
    public string Password {get; set;} = string.Empty;
}

