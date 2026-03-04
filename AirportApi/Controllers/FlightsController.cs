using AirportApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace AirportApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FlightsController : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> CreateFlight([FromBody] Flight flight)
        {
            await SendToQueue(flight);

            return Ok(new { status = "Besked sendt til RabbitMQ", flight });
        }


        [HttpPut]
        public async Task<IActionResult> UpdateFlight([FromBody] Flight flight)
        {
            await SendToQueue(flight);

            return Ok(new { status = "Opdatering sendt", flight });
        }

        [HttpPatch("{flightNumber}")]
        public async Task<IActionResult> PatchFlight(string flightNumber, [FromBody] FlightUpdateDto updateData)
        {
            var patchInfo = new
            {
                FlightNumber = flightNumber,
                Destination = updateData.Destination,
                DepartureTime = updateData.DepartureTime,
                Gate = updateData.Gate,
                Status = updateData.Status,
                isPatch = true 
            };

            await SendToQueue(patchInfo);

            return Ok(new { message = $"Patch sendt for {flightNumber}", details = updateData });
        }


        [HttpDelete("{flightNumber}")]
        public async Task<IActionResult> DeleteFlight(string flightNumber)
        {
            await SendToQueue(new { FlightNumber = flightNumber, Status = "DELETED" });

            return Ok(new { status = "Sletning sendt", flightNumber });
        }

        // Hjælpemetode
        private async Task SendToQueue<T>(T data)
        {
            var factory = new ConnectionFactory { HostName = "localhost" };
            using var connection = await factory.CreateConnectionAsync();
            using var channel = await connection.CreateChannelAsync();

            await channel.QueueDeclareAsync(queue: "flight_queue", 
                                            durable: false, 
                                            exclusive: false, 
                                            autoDelete: false);

            var message = JsonSerializer.Serialize(data);
            var body = Encoding.UTF8.GetBytes(message);

            await channel.BasicPublishAsync(exchange: string.Empty, 
                                            routingKey: "flight_queue", 
                                            body: body);
        }

        // Hjælpe-klasse (DTO) til kun at modtage opdateringer
        public class FlightUpdateDto
        {
            public string? Destination { get; set; }
            public DateTime? DepartureTime { get; set; }
            public string? Gate { get; set; }
            public string? Status { get; set; }
        }

    }
}
