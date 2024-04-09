using Microsoft.EntityFrameworkCore;
using Quartz;
using WebBackend_2024_Med_System.Data;
using WebBackend_2024_Med_System.Services;

namespace WebBackend_2024_Med_System.Jobs
{
    public class MissedInspectionNotificationJob : IJob
    {
        private readonly ApplicationDBContext _dbContext;

        public MissedInspectionNotificationJob(ApplicationDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            var notificationService = new NotificationService(_dbContext);

            notificationService.SendMissedInspectionsNotifications();
        }
    }
}
