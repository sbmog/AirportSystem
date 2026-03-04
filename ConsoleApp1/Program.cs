using AirportApi.Models;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

List<Flight> flightList = new List<Flight>();
object listLock = new object();

var factory = new ConnectionFactory { HostName = "localhost" };
using var connection = await factory.CreateConnectionAsync();
using var channel = await connection.CreateChannelAsync();

await channel.QueueDeclareAsync(queue: "flight_queue",
                             durable: false,
                             exclusive: false,
                             autoDelete: false,
                             arguments: null);

Console.WriteLine("--- LUFTHAVN INFORMATIONSSKÆRM ---");
Console.WriteLine("Venter på opdateringer...");

var consumer = new AsyncEventingBasicConsumer(channel);

consumer.ReceivedAsync += async (model, ea) =>
{
    var body = ea.Body.ToArray();
    var message = Encoding.UTF8.GetString(body);

    using var jsonDoc = JsonDocument.Parse(message);
    var root = jsonDoc.RootElement;

    string? flightNo = null;
    if (root.TryGetProperty("flightNumber", out var f1)) flightNo = f1.GetString();
    else if (root.TryGetProperty("FlightNumber", out var f2)) flightNo = f2.GetString();

    if (string.IsNullOrEmpty(flightNo)) return;


    lock (listLock)
    {
        var existingFlight = flightList.FirstOrDefault(f => f.FlightNumber.Equals(flightNo, StringComparison.OrdinalIgnoreCase));


        string? status = null;
        if (root.TryGetProperty("status", out var s1)) status = s1.GetString();
        else if (root.TryGetProperty("Status", out var s2)) status = s2.GetString();

        //Sletning
        if (status == "DELETED")
        {
            flightList.RemoveAll(f => f.FlightNumber.Equals(flightNo, StringComparison.OrdinalIgnoreCase));
        }
        // Tjek om det er en PATCH (vi ser om 'isPatch' er true i JSON)
        else if (root.TryGetProperty("isPatch", out var patchProp) && patchProp.GetBoolean() && existingFlight != null)
        {
            // Opdaterer kun de felter, der rent faktisk er sendt med i JSON
            if ((root.TryGetProperty("destination", out var d) || root.TryGetProperty("Destination", out d)) && d.ValueKind != JsonValueKind.Null)
                existingFlight.Destination = d.GetString();

            if ((root.TryGetProperty("gate", out var g) || root.TryGetProperty("Gate", out g)) && g.ValueKind != JsonValueKind.Null)
                existingFlight.Gate = g.GetString();

            if ((root.TryGetProperty("status", out var s) || root.TryGetProperty("Status", out s)) && s.ValueKind != JsonValueKind.Null)
                existingFlight.Status = s.GetString();

            if ((root.TryGetProperty("departureTime", out var t) || root.TryGetProperty("DepartureTime", out t)) && t.ValueKind != JsonValueKind.Null)
                existingFlight.DepartureTime = t.GetDateTime();
        }
        // POST/PUT: Erstat eller tilføj hele flyet
        else
        {
            var updatedFlight = JsonSerializer.Deserialize<Flight>(message, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (updatedFlight != null)
            {
                if (existingFlight != null)
                {
                    int index = flightList.IndexOf(existingFlight);
                    flightList[index] = updatedFlight;
                }
                else
                {
                    flightList.Add(updatedFlight);
                }
            }
        }
        RenderScreen(flightList);
    }
};

await channel.BasicConsumeAsync(queue: "flight_queue",
                             autoAck: true,
                             consumer: consumer);

Console.ReadLine();

//Hjælpe metode til at tegne taballen til skærmen
void RenderScreen(List<Flight> flights)
{
    Console.Clear();
    Console.WriteLine("--- LUFTHAVN INFORMATIONSSKÆRM ---");
    Console.WriteLine($"Sidst opdateret: {DateTime.Now:HH:mm:ss}\n");
    Console.WriteLine($"{"FLY",-10} | {"DESTINATION",-20} | {"AFGANG",-10} | {"GATE",-5} | {"STATUS"}");
    Console.WriteLine(new string('-', 65));
    foreach (var f in flights.OrderBy(f => f.DepartureTime))
    {
        Console.WriteLine($"{f.FlightNumber,-10} | {f.Destination,-20} | {f.DepartureTime,-10:HH:mm} | {f.Gate,-5} | {f.Status}");
    }
    Console.WriteLine("\nVenter på nye opdateringer...");
}