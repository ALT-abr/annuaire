namespace appWPF.Services;

public class AuthService
{
    private const string AdminPassword = "admin";

    public bool Login(string password)
    {
        return password == AdminPassword;
    }
}
