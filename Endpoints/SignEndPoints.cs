using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using List;

public static class SignEndpoints
{
    public static void sign(this WebApplication app)
    {
        var group = app.MapGroup("api/user");
        group.MapPost("signUp", SignUp);
        group.MapPost("signIn", SignIn);
    }
    
    public static async Task<IResult> SignIn(SignupReq req, AppDbContext db)
    {
        var user = await db.Users.FirstOrDefaultAsync(u=>u.username==req.username);

        if (user is null || user.password != req.password)
        {
            return Results.Unauthorized();
        }
        return Results.Ok(new{token=tokenBase.generateToken(req.username)});
    }
    public static async Task<IResult> SignUp(SignupReq req, AppDbContext db)
    {
        if(await db.Users.AnyAsync(u=>u.username==req.username))return Results.Conflict();
        if(string.IsNullOrWhiteSpace(req.password)||req.password.Length<4)return Results.BadRequest();

        await db.Users.AddAsync(new User(req.username,req.password));
        Console.WriteLine($"     Зареєстрував юзера {req.username}");
        await db.SaveChangesAsync();
        return Results.Ok(new {token = tokenBase.generateToken(req.username)});
    }
}

public record SignupReq(string username, string password);