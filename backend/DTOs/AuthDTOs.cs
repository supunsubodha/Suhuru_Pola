namespace Backend.DTOs;

public class RegisterDto
{
    public string Email { get; set; }
    public string UserName { get; set; }
    public string NIC { get; set; }
    public int PhoneNumber { get; set; }
    public string Password { get; set; }
    public string Role { get; set; }
}

public class LoginDto
{
    public string Identifier { get; set; }
    public string Password { get; set; }
}