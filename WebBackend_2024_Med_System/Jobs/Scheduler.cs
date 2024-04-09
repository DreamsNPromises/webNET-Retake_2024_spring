using Quartz;
using WebBackend_2024_Med_System.Services;

namespace WebBackend_2024_Med_System.Jobs
{
    public class Scheduler
    {
        private readonly IScheduler _scheduler;

        public Scheduler(IScheduler scheduler)
        {
            _scheduler = scheduler;
        }

        public void Start()
        {
            var job = JobBuilder.Create<MissedInspectionNotificationJob>()
                .WithIdentity("NotificationJob")
                .Build();

            var trigger = TriggerBuilder.Create()
                .WithIdentity("NotificationTrigger")
                .StartNow()
                .WithSimpleSchedule(x => x
                    .WithIntervalInMinutes(15)
                    .RepeatForever())
                .Build();

            _scheduler.ScheduleJob(job, trigger);
        }
    }
}
