using GYM01.Contexts;
using GymManagement.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace GymManagement
{
    public static class ProgramExtension
    {
        public static async Task<WebApplication> MigrateandSeed(this WebApplication app)
        {
            // After Build Container -> Already Created
            using var scope = app.Services.CreateScope();
            var dbcontext = scope.ServiceProvider.GetRequiredService<GymDbContext>();

            //Check Migrations
            if((await dbcontext.Database.GetAppliedMigrationsAsync()).Any())
            {
                await dbcontext.Database.MigrateAsync();    // Update-Database
            }    

            //D:\Projects\C#\GymManagement\wwwroot\Files\plans.json
            var FolderPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");
            await GymDataSeeding.SeedAsync(dbcontext, FolderPath);

            return app;
        }
    }
}
