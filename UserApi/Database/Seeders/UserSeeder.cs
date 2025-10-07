using UserApi.Database;
using UserApi.Models;
using Microsoft.EntityFrameworkCore;

public static class UserSeeder
{

    public static async Task Seed(AppDbContext context, CancellationToken token)
    {
        var users = new[]
        {
            new User { Firstname = "Alice", Lastname = "Dupont" },
            new User { Firstname = "Bob", Lastname = "Martin" },
            new User { Firstname = "Hadrien", Lastname = "Janssens" },

        };

        foreach (var u in users)
        {
            if (!await context.Users.AnyAsync(x => x.Firstname == u.Firstname && x.Lastname == u.Lastname, token))
                context.Users.Add(u);
        }

        await context.SaveChangesAsync(token);
    }
}