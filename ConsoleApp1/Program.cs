using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.Logging;
using HerosAndVillans.Models;

namespace HerosAndVillans
{
    public static class ApiHost
    {
        private static List<Hero> heroes = new List<Hero>();
        private static string jsonPath = Path.Combine("Api", "data.json");
        private static WebApplication? _app;

        public static async Task StartAsync(CancellationToken cancellationToken = default)
        {
            if (_app != null) return;

            var builder = WebApplication.CreateBuilder();
            builder.Logging.ClearProviders();
            builder.Logging.SetMinimumLevel(LogLevel.Warning);

            builder.Services.Configure<JsonOptions>(options =>
            {
                options.SerializerOptions.PropertyNamingPolicy = null;
            });

            var app = builder.Build();
            app.Urls.Add("http://localhost:3000");

            await LoadFromJsonFile();

            app.MapGet("/", () => Results.Ok(new { message = "HerosAndVillans API running" }));

            app.MapGet("/herosandvillans", () =>
            {
                var result = heroes.Select(h => new
                {
                    id = h.id,
                    nombre = h.nombre,
                    alias = h.alias,
                    SuperPower = h.SuperPower,
                    IsHero = h.IsHero
                });
                return Results.Ok(result);
            });

            app.MapGet("/herosandvillans/{id:int}", (int id) =>
            {
                var h = heroes.FirstOrDefault(x => x.id == id);
                if (h == null) return Results.NotFound(new { error = "Not found" });
                return Results.Ok(new
                {
                    id = h.id,
                    nombre = h.nombre,
                    alias = h.alias,
                    SuperPower = h.SuperPower,
                    IsHero = h.IsHero
                });
            });

            app.MapPut("/herosandvillans", async (HttpRequest req) =>
            {
                try
                {
                    var newHero = await req.ReadFromJsonAsync<Hero>();
                    if (newHero == null) return Results.BadRequest(new { error = "Invalid body" });

                    var nextId = heroes.Any() ? heroes.Max(h => h.id) + 1 : 1;
                    newHero.id = nextId;
                    heroes.Add(newHero);

                    await SaveToJsonFile();

                    return Results.Created($"/herosandvillans/{newHero.id}", new { id = newHero.id });
                }
                catch
                {
                    return Results.BadRequest(new { error = "Unable to parse body" });
                }
            });

            app.MapDelete("/herosandvillans/{id:int}", async (int id) =>
            {
                var h = heroes.FirstOrDefault(x => x.id == id);
                if (h == null) return Results.NotFound(new { error = "Not found" });

                heroes.Remove(h);

                // Reindexar IDs
                for (int i = 0; i < heroes.Count; i++)
                {
                    heroes[i].id = i + 1;
                }

                await SaveToJsonFile();

                return Results.Ok(new { deleted = id });
            });

            await app.StartAsync(cancellationToken);
            _app = app;
        }

        public static async Task StopAsync(CancellationToken cancellationToken = default)
        {
            if (_app == null) return;
            await _app.StopAsync(cancellationToken);
            await _app.DisposeAsync();
            _app = null;
        }

        private static async Task LoadFromJsonFile()
        {
            if (!File.Exists(jsonPath))
            {
                heroes = new List<Hero>();
                return;
            }

            var json = await File.ReadAllTextAsync(jsonPath);
            var heroArray = JsonSerializer.Deserialize<Hero[]>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (heroArray != null)
                heroes = heroArray.ToList();
        }

        private static async Task SaveToJsonFile()
        {
            var json = JsonSerializer.Serialize(heroes, new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });
            await File.WriteAllTextAsync(jsonPath, json);
        }
    }
}
