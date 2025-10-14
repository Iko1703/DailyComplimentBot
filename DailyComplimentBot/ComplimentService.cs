using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Threading;
using System.Threading.Tasks;

namespace DailyComplimentBot
{
    public class ComplimentService : BackgroundService
    {
        private readonly ILogger<ComplimentService> _logger;
        private readonly DeepSeekService _deepSeekService;
        private readonly TelegramService _telegramService;

        public ComplimentService(
            ILogger<ComplimentService> logger,
            DeepSeekService deepSeekService,
            TelegramService telegramService)
        {
            _logger = logger;
            _deepSeekService = deepSeekService;
            _telegramService = telegramService;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Compliment Service started");
            await SendDailyCompliment();
            // Тестируем API подключение
            _logger.LogInformation("Testing API connection...");
            // var apiTestResult = await _deepSeekService.TestApiConnection();
            // _logger.LogInformation($"API test result: {apiTestResult}");


            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var now = DateTime.Now;

                    var morningTime = new DateTime(now.Year, now.Month, now.Day, 9, 0, 0);

                    var eveningTime = new DateTime(now.Year, now.Month, now.Day, 21, 0, 0);

                    DateTime nextTargetTime;

                    if (now < morningTime)
                    {
                        nextTargetTime = morningTime;
                        _logger.LogInformation($"Next compliment (morning) at: {nextTargetTime}");
                    }
                    else if (now < eveningTime)
                    {
                        nextTargetTime = eveningTime;
                        _logger.LogInformation($"Next compliment (evening) at: {nextTargetTime}");
                    }
                    else
                    {
                        nextTargetTime = morningTime.AddDays(1);
                        _logger.LogInformation($"Next compliment (next morning) at: {nextTargetTime}");
                    }

                    var delay = nextTargetTime - now;
                    await Task.Delay(delay, stoppingToken);

                    await SendDailyCompliment();
                }
                catch (TaskCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in compliment service");
                    await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
                }
            }
        }

        private async Task SendDailyCompliment()
        {
            try
            {
                var prompt = "Ты — генератор уникальных комплиментов. Для каждой новой генерации случайным образом выбери ОДНУ из следующих категорий: [внутренние качества], [внешность детально], [влияние на мир], [сравнение с явлением природы], [описание ее как идеала]. На основе выбранной категории придумай один максимально неожиданный и нежный комплимент для Саши. Только готовый комплимент, без пояснений и рассуждений.";
                var compliment = await _deepSeekService.GenerateCompliment(prompt);

               // if (!string.IsNullOrEmpty(compliment))
               // {
                    await _telegramService.SendMessage(compliment);
               // }
               // else
               // {
               //     await _telegramService.SendMessage("Ты прекрасна! 💖");
               // }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending daily compliment");
            }
        }
    }
}