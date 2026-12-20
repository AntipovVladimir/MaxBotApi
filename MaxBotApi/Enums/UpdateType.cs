using System.Text.Json.Serialization;

namespace MaxBotApi.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum UpdateType
{
    /// <summary>
    /// Новое сообщение
    /// </summary>
    [JsonStringEnumMemberName("message_created")]
    MessageCreated,

    /// <summary>
    /// Событие callback (нажата кнопка)
    /// </summary>
    [JsonStringEnumMemberName("message_callback")]
    MessageCallback,

    /// <summary>
    /// Сообщение отредактировано
    /// </summary>
    [JsonStringEnumMemberName("message_edited")]
    MessageEdited,

    /// <summary>
    /// Сообщение удалено
    /// </summary>
    [JsonStringEnumMemberName("message_removed")]
    MessageRemoved,

    /// <summary>
    /// Бот добавлен в группу
    /// </summary>
    [JsonStringEnumMemberName("bot_added")]
    BotAdded,

    /// <summary>
    /// Бот исключен из группы
    /// </summary>
    [JsonStringEnumMemberName("bot_removed")]
    BotRemoved,

    /// <summary>
    /// Уведомления в диалоге отключены
    /// </summary>
    [JsonStringEnumMemberName("dialog_muted")]
    DialogMuted,

    /// <summary>
    /// Уведомления в диалоге включены
    /// </summary>
    [JsonStringEnumMemberName("dialog_unmuted")]
    DialogUnmuted,

    /// <summary>
    /// Диалог очищен (все сообщения удалены)
    /// </summary>
    [JsonStringEnumMemberName("dialog_cleared")]
    DialogCleared,

    /// <summary>
    /// Диалог удален
    /// </summary>
    [JsonStringEnumMemberName("dialog_removed")]
    DialogRemoved,

    /// <summary>
    /// Пользователь добавлен в группу 
    /// </summary>
    [JsonStringEnumMemberName("user_added")]
    UserAdded,

    /// <summary>
    /// Пользователь удален из группы
    /// </summary>
    [JsonStringEnumMemberName("user_removed")]
    UserRemoved,

    /// <summary>
    /// Начат диалог с ботом
    /// </summary>
    [JsonStringEnumMemberName("bot_started")]
    BotStarted,

    /// <summary>
    /// Прекращен диалог с ботом
    /// </summary>
    [JsonStringEnumMemberName("bot_stopped")]
    BotStopped,

    /// <summary>
    /// Произошла смена названия группы
    /// </summary>
    [JsonStringEnumMemberName("chat_title_changed")]
    ChatTitleChanged,

    /// <summary>
    /// Пользователь или бот опубликовал новый комментарий. Для бота на свои действия события не приходят
    /// </summary>
    [JsonStringEnumMemberName("comment_created")]
    CommentCreated,

    /// <summary>
    /// Пользователь или бот изменил комментарий в канале. Обратите внимание, боты могут изменять только свои комментарии. Для бота на свои действия события не приходят
    /// </summary>
    [JsonStringEnumMemberName("comment_edited")]
    CommentEdited,

    /// <summary>
    /// Пользователь или бот удалил комментарий. Для бота на свои действия события не приходят
    /// </summary>
    [JsonStringEnumMemberName("comment_removed")]
    CommentRemoved,

    [JsonStringEnumMemberName("message_chat_created")]
    MessageChatCreated,

    /// <summary>
    /// изменены права бота-администратора в канале или групповом чате. Событие возвращается пока только через Webhook – для Long Polling недоступно
    /// </summary>
    [JsonStringEnumMemberName("bot_admin_permissions_changed")]
    BotAdminPermissionsChanged,

    [JsonStringEnumMemberName("message_delivered")]
    MessageDelivered,

    [JsonStringEnumMemberName("message_read")]
    MessageRead,

    /// <summary>
    /// создано отложенное сообщение в чате или пост в канале с указанием запланированного времени отправки. Пока событие работает только в каналах для отложенных постов. Возникает при отправке POST-запроса /scheduled-messages
    /// </summary>
    [JsonStringEnumMemberName("scheduled_message_created")]
    ScheduledMessageCreated,

    /// <summary>
    /// отредактировано отложенное сообщение или пост. Пока событие работает только в каналах для отложенных постов. Событие возникает при отправке PUT-запроса /scheduled-messages
    /// </summary>
    [JsonStringEnumMemberName("scheduled_message_edited")]
    ScheduledMessageEdited,

    /// <summary>
    /// удалено отложенное сообщение или пост. Пока событие работает только в каналах для отложенных постов. Событие возникает при отправке DELETE-запроса /scheduled-messages
    /// </summary>
    [JsonStringEnumMemberName("scheduled_message_removed")]
    ScheduledMessageRemoved,

    /// <summary>
    /// ошибка отправки отложенного сообщения или поста. Пока событие работает только в каналах для отложенных постов. Событие возникает после того, как исчерпан лимит попыток отправки. В этом случае отложенные сообщения или посты помечаются как ошибочные. Например, если канал, в который отправлен отложенный пост, был удалён до запланированного времени отправки поста, бэкенд не отправляет сообщение, а удаляет его с указанием причины
    /// </summary>
    [JsonStringEnumMemberName("scheduled_message_failed")]
    ScheduledMessageFailed,
}