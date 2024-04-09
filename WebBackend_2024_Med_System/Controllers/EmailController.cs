using Microsoft.AspNetCore.Mvc;
using WebBackend_2024_Med_System.Services;

namespace WebBackend_2024_Med_System.Controllers
{
    [ApiController]
    public class EmailController : ControllerBase
    {
        private readonly INotificationService _notificationService;

        public EmailController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        //Тестовый эндпоинт для проверки отправки сообщения
        [HttpGet]
        [Route("/api/email")]
        public void SendEmail()
        {
            _notificationService.SendTestEmail("Egoshin Artem", "aregoshin9v@mail.ru");
        }
    }
}