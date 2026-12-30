using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

var token = Environment.GetEnvironmentVariable("TELEGRAM_BOT_TOKEN");

if (string.IsNullOrWhiteSpace(token))
{
Console.WriteLine("Ошибка: токен не найден!");
return;
}

var bot = new TelegramBotClient(token);

using var cts = new CancellationTokenSource();

Console.WriteLine("Запуск бота...");

var me = await bot.GetMe();

Console.WriteLine($"Бот @{me.Username} запущен!");

var receiverOptions = new ReceiverOptions
{
AllowedUpdates = new[]
{
UpdateType.Message,
UpdateType.CallbackQuery
}
};

bot.StartReceiving(
HandleUpdateAsync,
HandleErrorAsync,
receiverOptions,
cts.Token
);

Console.WriteLine("Ожидание сообщений...");
await Task.Delay(Timeout.Infinite, cts.Token);

async Task HandleUpdateAsync(
ITelegramBotClient client,
Update update,
CancellationToken cancellationToken)
{
if (update.Message?.Text is "/start")
{
var keyboard = new InlineKeyboardMarkup(
new[]
{
new[]
{
InlineKeyboardButton.WithCallbackData(
"Открыть открытку ❤️",
"open_card")
}
});

    await client.SendMessage(
        update.Message.Chat.Id,
        "Привет! 💌\n\nДля тебя приготовлен маленький сюрприз...",
        replyMarkup: keyboard,
        cancellationToken: cancellationToken);
}

if (update.CallbackQuery is { } callback &&
    callback.Data == "open_card" &&
    callback.Message is { } message)
{
    await client.AnswerCallbackQuery(
        callback.Id,
        cancellationToken: cancellationToken);

    var imagePath = Path.Combine(
        AppContext.BaseDirectory,
        "Images",
        "love.png");

    if (!File.Exists(imagePath))
    {
        await client.SendMessage(
            message.Chat.Id,
            "Открытка пока не найдена 💌",
            cancellationToken: cancellationToken);
        return;
    }

    await using var photo = File.OpenRead(imagePath);

    await client.SendPhoto(
        message.Chat.Id,
        InputFile.FromStream(photo, "love.png"),
        caption: "Для тебя ❤️",
        cancellationToken: cancellationToken);
}
}

Task HandleErrorAsync(
ITelegramBotClient client,
Exception exception,
HandleErrorSource source,
CancellationToken cancellationToken)
{
Console.WriteLine($"Ошибка: {exception.Message}");
return Task.CompletedTask;
}