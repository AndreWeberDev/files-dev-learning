namespace User.API.Models;

public class User
{
    public int id {  get; set; }
    public string Username { get; set; } = string.Empty;
    private string Password {  get; set; } = string.Empty;
    public User()
    {

    }

    public User(int id, string username, string password)
    {
        Username = username;
        Password = password;
    }

}