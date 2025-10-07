using System.Threading.Tasks;
using UserApi.Database;

class DatabaseSeeder
{
    public static async Task Seed(AppDbContext context, CancellationToken token)
    {
        // call all the seeders you want
        await UserSeeder.Seed(context, token);
    }
}


