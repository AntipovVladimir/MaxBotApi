using MaxBotApi.Models;

namespace MaxBotApi.Requests;

public class DeleteScheduledMessageRequest : RequestBase<ApiResponse>
{
    public DeleteScheduledMessageRequest(string message_id) : base(string.Format("scheduled-messages?message_id={0}", message_id))
    {
        HttpMethod = HttpMethod.Delete;
    }
}