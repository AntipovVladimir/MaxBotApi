using System.Text.Json.Serialization;
using MaxBotApi.Enums;
using MaxBotApi.Extensions;
using MaxBotApi.Serialization;

namespace MaxBotApi.Models;

public class NewScheduledMessageBody : NewMessageBody
{
    /// <summary>
    /// Запланированное время отправки отложенного сообщения в формате Unix timestamp в миллисекундах
    /// Должно быть больше текущего времени
    /// Сообщение можно отложить максимум на 365 дней
    /// </summary>
    [JsonPropertyName("scheduled_at")]
    [JsonConverter(typeof(UnixDateTimeConverter))]
    public required DateTime ScheduledAt { get; set; }

    public override string ToString() => this.SerializeToString();
}