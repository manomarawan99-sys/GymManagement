using GYM01.Contexts;
using GYM01.Entities;
using System.Text.Json;

namespace GymManagement.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedAsync(GymDbContext dbContext , string SeedPath , CancellationToken ct = default)
        {
            // Table 'Plan' Is Emptyyyyy!
            if (!dbContext.Plans.Any())
            {
                try
                {
                    // Load Data From JSON File >>>> Table DB
                    // Load Data From JSON
                    var plans = LoadDataFromJSONFile<Plan>("plans.json", SeedPath);

                    dbContext.AddRange(plans);
                    await dbContext.SaveChangesAsync(ct);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }  
        }

        public static IEnumerable<T> LoadDataFromJSONFile<T>(string FileName, string FolderPath)
        {
            //D:\Projects\C#\GymManagement\wwwroot\Files\plans.json
            var FilePath = Path.Combine(FolderPath, FileName);

            //Not Exist
            if(!File.Exists(FilePath))
            {
                throw new FileNotFoundException("Seeding Failed");
            }    

            // Read File
            var jsonData = File.ReadAllText(FilePath);

            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };

            // Convert From JSON -> Collection
            return JsonSerializer.Deserialize<IEnumerable<T>>(jsonData) ?? [];

        }
    }
}
