using System.Text.Json.Serialization;
using MaxBotApi.Extensions;

namespace MaxBotApi.Models;

public class ScheduledMessagesResponse
{
    /// <summary>
    /// Массив сообщений
    /// </summary>
    [JsonPropertyName("messages")]
    public required ScheduledMessage[]  Messages { get; set; }
    public override string ToString() => this.SerializeToString();
}