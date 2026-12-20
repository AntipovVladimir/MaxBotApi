using System.Text;
using System.Text.Json.Serialization;
using MaxBotApi.Models;
using MaxBotApi.Serialization;

namespace MaxBotApi.Requests;

public class GetScheduledMessagesRequest : ParameterlessRequest<ScheduledMessagesResponse>
{
    private const string base1 = "scheduled-messages?chat_id={0}";
    private const string base2 = "scheduled-messages?messages_ids={0}";

    /// <summary>
    /// Устаревший параметр, скоро будет удалён. Используйте параметр before
    /// </summary>
    [JsonConverter(typeof(UnixDateTimeConverter))]
    [JsonPropertyName("from")]
    public DateTime? From { get; set; }

    /// <summary>
    /// Устаревший параметр, скоро будет удалён. Используйте параметр after
    /// </summary>
    [JsonConverter(typeof(UnixDateTimeConverter))]
    [JsonPropertyName("to")]
    public DateTime? To { get; set; }

    /// <summary>
    /// Время, до которого будут запрошены все отложенные сообщения или посты, начиная с первого опубликованного.
    /// </summary>
    [JsonConverter(typeof(UnixDateTimeConverter))]
    [JsonPropertyName("before")]
    public DateTime? Before { get; set; }

    /// <summary>
    /// Время, начиная с которого будут запрошены все отложенные сообщения или посты, — вплоть до последнего опубликованного.
    /// </summary>
    [JsonConverter(typeof(UnixDateTimeConverter))]
    [JsonPropertyName("after")]
    public DateTime? After { get; set; }    
    
    /// <summary>
    /// По умолчанию: 50
    /// Максимальное количество отложенных сообщений или постов в ответе. Параметр актуален, если передан chat_id
    /// </summary>
    [JsonPropertyName("count")] public int? Count { get; set; }

    public GetScheduledMessagesRequest(long chat_id) : base(string.Empty)
    {
        HttpMethod = HttpMethod.Get;
        StringBuilder sb = new();
        sb.Append(string.Format(base1, chat_id));
        if (From != null)
        {
            long unixTime = ((DateTimeOffset)From.Value).ToUnixTimeSeconds();
            sb.Append(string.Format("&from={0}", unixTime));
        }

        if (To != null)
        {
            long unixTime = ((DateTimeOffset)To.Value).ToUnixTimeSeconds();
            sb.Append(string.Format("&to={0}", unixTime));
        }

        if (Before != null)
        {
            long unixTime = ((DateTimeOffset)Before.Value).ToUnixTimeSeconds();
            sb.Append(string.Format("&from={0}", unixTime));
        }

        if (After != null)
        {
            long unixTime = ((DateTimeOffset)After.Value).ToUnixTimeSeconds();
            sb.Append(string.Format("&to={0}", unixTime));
        }
        
        if (Count != null)
            sb.Append(string.Format("&count={0}", Count));
        MethodName = sb.ToString();
    }


    public GetScheduledMessagesRequest(IEnumerable<string> messages_ids) : base(string.Empty)
    {
        HttpMethod = HttpMethod.Get;
        StringBuilder sb = new();
        sb.Append(string.Format(base2, string.Join(",", messages_ids)));
        if (From != null)
        {
            long unixTime = ((DateTimeOffset)From.Value).ToUnixTimeSeconds();
            sb.Append(string.Format("&from={0}", unixTime));
        }

        if (To != null)
        {
            long unixTime = ((DateTimeOffset)To.Value).ToUnixTimeSeconds();
            sb.Append(string.Format("&to={0}", unixTime));
        }
        
        if (Before != null)
        {
            long unixTime = ((DateTimeOffset)Before.Value).ToUnixTimeSeconds();
            sb.Append(string.Format("&from={0}", unixTime));
        }

        if (After != null)
        {
            long unixTime = ((DateTimeOffset)After.Value).ToUnixTimeSeconds();
            sb.Append(string.Format("&to={0}", unixTime));
        }
        
        if (Count != null)
            sb.Append(string.Format("&count={0}", Count));
        MethodName = sb.ToString();
    }

}