using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using HerosAndVillans.Models;

namespace main
{
    class MainApp
    {
        static async Task Main(string[] args)
        {
            await HerosAndVillans.ApiHost.StartAsync();

            using HttpClient client = new HttpClient();
            client.BaseAddress = new Uri("http://localhost:3000/");
            string url = "herosandvillans";

            while (true)
            {
                try
                {
                    Console.Clear();
                    Console.WriteLine("==== Heroes y Villanos ====\n");
                    Console.WriteLine("1. Buscar heroe/villano por id");
                    Console.WriteLine("2. Ver lista de Heroes y Villanos");
                    Console.WriteLine("3. Añadir Heroe/Villano");
                    Console.WriteLine("4. Eliminar Heroe/Villano");
                    Console.WriteLine("5. Salir");
                    Console.Write("Seleccione una opción: ");
                    string opcion = Console.ReadLine()?.Trim() ?? "";

                    switch (opcion)
                    {
                        case "1":
                            Console.Write("Introduce el id del heroe o del villano: ");
                            if (!int.TryParse(Console.ReadLine(), out int id))
                            {
                                Console.WriteLine("Id inválido.");
                                Console.ReadKey();
                                break;
                            }

                            var response = await client.GetAsync($"{url}/{id}");
                            if (response.IsSuccessStatusCode)
                            {
                                var content = await response.Content.ReadAsStringAsync();
                                using var json = JsonDocument.Parse(content);
                                var item = json.RootElement;
                                Console.WriteLine("\n==== Detalles ====");
                                Console.WriteLine($"Id: {item.GetProperty("id").GetInt32()}");
                                Console.WriteLine($"Nombre: {item.GetProperty("nombre").GetString()}");
                                Console.WriteLine($"Alias: {item.GetProperty("alias").GetString()}");
                                Console.WriteLine($"Poderes: {item.GetProperty("SuperPower").GetString()}");
                                Console.WriteLine($"¿Heroe?: {item.GetProperty("IsHero").GetBoolean()}");
                            }
                            else
                            {
                                Console.WriteLine("No se encontró el heroe o villano con ese id.");
                            }
                            Console.ReadKey();
                            break;

                        case "2":
                            var listResponse = await client.GetAsync(url);
                            if (listResponse.IsSuccessStatusCode)
                            {
                                var content = await listResponse.Content.ReadAsStringAsync();
                                using var json = JsonDocument.Parse(content);
                                Console.WriteLine("\n==== Lista de Heroes y Villanos ====");
                                foreach (var h in json.RootElement.EnumerateArray())
                                {
                                    Console.WriteLine($"Id: {h.GetProperty("id").GetInt32()} - {h.GetProperty("nombre").GetString()} ({(h.GetProperty("IsHero").GetBoolean() ? "Heroe" : "Villano")})");
                                    Console.WriteLine($"  Alias: {h.GetProperty("alias").GetString()}");
                                    Console.WriteLine($"  Poderes: {h.GetProperty("SuperPower").GetString()}");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Error al obtener la lista.");
                            }
                            Console.ReadKey();
                            break;

                        case "3":
                            Console.WriteLine("\n==== Añadir Heroe/Villano ====");
                            Console.Write("Nombre: ");
                            string nombre = Console.ReadLine() ?? "";
                            Console.Write("Alias: ");
                            string alias = Console.ReadLine() ?? "";
                            Console.Write("SuperPower: ");
                            string power = Console.ReadLine() ?? "";
                            Console.Write("¿Es Heroe? (true/false): ");
                            if (!bool.TryParse(Console.ReadLine(), out bool isHero))
                            {
                                Console.WriteLine("Valor inválido, usando false.");
                                isHero = false;
                            }

                            var newHero = new Hero
                            {
                                nombre = nombre,
                                alias = alias,
                                SuperPower = power,
                                IsHero = isHero
                            };

                            var jsonContent = new StringContent(JsonSerializer.Serialize(newHero), System.Text.Encoding.UTF8, "application/json");
                            var putResponse = await client.PutAsync(url, jsonContent);

                            if (putResponse.IsSuccessStatusCode)
                                Console.WriteLine("Heroe/Villano añadido exitosamente.");
                            else
                                Console.WriteLine("Error al añadir heroe/villano.");
                            Console.ReadKey();
                            break;

                        case "4":
                            Console.Write("Introduce el id del heroe o villano a eliminar: ");
                            if (!int.TryParse(Console.ReadLine(), out int delId))
                            {
                                Console.WriteLine("Id inválido.");
                                Console.ReadKey();
                                break;
                            }

                            var delResponse = await client.DeleteAsync($"{url}/{delId}");
                            if (delResponse.IsSuccessStatusCode)
                                Console.WriteLine($"Heroe/Villano con id {delId} eliminado exitosamente y IDs reindexados.");
                            else
                                Console.WriteLine("No se pudo eliminar. Revisar si el id existe.");
                            Console.ReadKey();
                            break;

                        case "5":
                            Console.WriteLine("Saliendo...");
                            await HerosAndVillans.ApiHost.StopAsync();
                            return;

                        default:
                            Console.WriteLine("Opción no válida.");
                            Console.ReadKey();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ocurrió un error inesperado: {ex.Message}");
                    Console.ReadKey();
                }
            }
        }
    }
}
