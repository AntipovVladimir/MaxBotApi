using MaxBotApi.Models;

namespace MaxBotApi.Requests;

public class GetScheduledMessageRequest : RequestBase<ScheduledMessage>
{
    public GetScheduledMessageRequest(string message_id) : base(string.Format("scheduled-messages/{0}", message_id))
    {
        HttpMethod = HttpMethod.Get;
    }
}