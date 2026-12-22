using System.Text;
using System.Text.Json.Serialization;
using MaxBotApi.Extensions;
using MaxBotApi.Serialization;

namespace MaxBotApi.Models;

public class ScheduledMessage:Message
{
    /// <summary>
    /// Запланированное время отправки отложенного сообщения в формате Unix timestamp в миллисекундах
    /// Должно быть больше текущего времени
    /// Сообщение можно отложить максимум на 365 дней
    /// Если при [редактировании](/docs-api/methods/PUT/scheduled-messages/ отложенного сообщения изменить scheduled_at, то mid тоже изменится. Также mid меняет своё значение после фактической отправки отложенного сообщений. Новый идентификатор mid вернётся в событии message_created. Используйте его для дальнейшей работы с отправленным сообщением, например получения информации GET /messages
    /// </summary>
    [JsonPropertyName("scheduled_at")]
    [JsonConverter(typeof(UnixDateTimeConverter))]
    public DateTime ScheduledAt { get; set; }

    public override string ToString() => this.SerializeToString();
}