using Microsoft.EntityFrameworkCore;
using WebBackend_2024_Med_System.Data;
using WebBackend_2024_Med_System.Data.DBTables;
using MailKit.Net.Smtp;
using MimeKit;
using MailKit.Security;
using Quartz;
using WebBackend_2024_Med_System.Jobs;
using System.Net.Mail;
using System.Net;

namespace WebBackend_2024_Med_System.Services
{
    public interface INotificationService
    {
        void SendMissedInspectionsNotifications();
        void SendTestEmail(string patientName, string emailAddress);
    }

    public class NotificationService : INotificationService
    {
        private readonly ApplicationDBContext _dbContext;

        public NotificationService(ApplicationDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        //Логика такая:
        //если у предыдущего осмотра есть NextVisitDate,
        //который меньше текущей даты, и при этом
        //у текущего осмотра Date == null, то тогда текущий осмотр считается пропущенным
        //??? надо ли отправлять постоянно один и тот же осмотр, или как-то помечать уже отправленый
        public IEnumerable<Inspection> GetMissedInspections()
        {
            var now = DateTime.Now;

            return _dbContext.Inspections
                .Include(i => i.Patient)
                .Include(i => i.Doctor)
                .Where(i => i.PreviousInspectionId != null)
                .Where(i => _dbContext.Inspections
                .Any(p => p.Id == i.PreviousInspectionId && p.NextVisitDate.HasValue &&
                p.NextVisitDate.Value < now && (i.Date == null)))
                .ToList();
        }

        public void SendMissedInspectionsNotifications()
        {
            var missedInspections = GetMissedInspections();

            foreach (var inspection in missedInspections)
            {
                var from = new MailAddress("aregoshin@mail.ru", "Medical System Information");
                var to = new MailAddress(inspection.Doctor.Email);
                var mail = new MailMessage(from, to);

                mail.Subject = "Пропущенный осмотр";
                mail.Body = $"Пациент {inspection.Patient.Name} пропустил прием, который был запланирован на {inspection.Date}.";

                using (var smtpClient = new System.Net.Mail.SmtpClient("smtp.mail.ru"))
                {
                    smtpClient.Credentials = new NetworkCredential("aregoshin@mail.ru", "7DkF18mUZw3PLXRu0dd6");
                    smtpClient.Port = 587;
                    smtpClient.EnableSsl = true;

                    smtpClient.SendMailAsync(mail);
                }
            }
        }

        public async void SendTestEmail(string patientName, string emailAddress)
        {
/*            var email = new MimeMessage();
            email.From.Add(new MailboxAddress("Medical System Information", "aregoshin@mail.ru"));
            email.To.Add(new MailboxAddress(patientName, emailAddress));
            email.Subject = "Test Email: Appointment Notification System";
            email.Body = new TextPart("plain")
            {
                Text = $"This is a test email to confirm the functionality of the appointment notification system. You can expect to receive similar notifications for upcoming appointments. Please disregard this message."
            };

            using (var smtpClient = new MailKit.Net.Smtp.SmtpClient())
            {
                smtpClient.Connect("smtp.mail.ru", 587, SecureSocketOptions.StartTls);
                smtpClient.Authenticate("aregoshin@mail.ru", "7DkF18mUZw3PLXRu0dd6");
                smtpClient.Send(email);
            }*/

            var from = new MailAddress("aregoshin@mail.ru", "Medical System Information");
            var to = new MailAddress(emailAddress);
            var mail = new MailMessage(from, to);

            mail.Subject = "Пропущенный осмотр";
            mail.Body = $"This is a test email to confirm the functionality of the appointment notification system. You can expect to receive similar notifications for upcoming appointments. Please disregard this message.";


            using (var smtpClient = new System.Net.Mail.SmtpClient("smtp.mail.com"))
            {
                smtpClient.Credentials = new NetworkCredential("aregoshin@mail.ru", "7DkF18mUZw3PLXRu0dd6");
                smtpClient.Port = 587;
                smtpClient.EnableSsl = true;

                await smtpClient.SendMailAsync(mail);
            }
        }
    }
}
