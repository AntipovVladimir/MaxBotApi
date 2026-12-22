using System.Text.Json.Serialization;
using MaxBotApi.Extensions;

namespace MaxBotApi.Models;

public class ApiScheduledMessage
{
    [JsonPropertyName("message")]
    public required ScheduledMessage Message { get; set; }

    public override string ToString() => this.SerializeToString();
}