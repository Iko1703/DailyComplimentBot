using Telegram.Bot;
using Telegram.Bot.Types;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using static Telegram.Bot.TelegramBotClient;

namespace DailyComplimentBot
{
    public class TelegramService
    {
        private readonly string _botToken;
        private readonly long _chatId;
        private readonly TelegramBotClient _botClient;
        private readonly ILogger<TelegramService> _logger;
        private bool isDay = true;

        public TelegramService(ILogger<TelegramService> logger)
        {
            _logger = logger;

            _botToken = "";
            _chatId = 815794245;

            _botClient = new TelegramBotClient(_botToken);
        }

        
        public async Task SendMessage(string message)
        {
            if (isDay) 
            {
                message += " Доброе утро 🌅 ! С любовью, твой нефоренок💖";
            }
            else
            {
                message += " Сладких снов 🌌 ! Целую тебя, твой Ванька💕";
            }
            isDay = !isDay;
            try
            {
                await _botClient.SendMessage(
                    chatId: _chatId,
                    text: message,
                    disableNotification: false
                );
                await _botClient.SendMessage(
                    chatId: 472969661,
                    text: message,
                    disableNotification: false
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending Telegram message");
                throw;
            }
        }
    }
}