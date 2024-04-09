using Quartz.Spi;
using Quartz;

namespace WebBackend_2024_Med_System.Jobs
{
    public interface IJobFactory
    {
        IJob NewJob(TriggerFiredBundle bundle);
    }

    public class DefaultJobFactory : IJobFactory
    {
        private readonly IServiceProvider _serviceProvider;

        public DefaultJobFactory(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public IJob NewJob(TriggerFiredBundle bundle)
        {
            var jobType = bundle.JobDetail.JobType;
            return (IJob)_serviceProvider.GetService(jobType);
        }
    }
}
