namespace List;
using System.ComponentModel.DataAnnotations;

public class User
{
    [Key]
    public string username{get;set;}=null!;
    public string password{get;set;}=null!;
    public User(string name, string Password)
    {
        username=name;
        password=Password;
    }
    public User() { }
}
