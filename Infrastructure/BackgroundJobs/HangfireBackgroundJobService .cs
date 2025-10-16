using FoodApplication.Common.Interfaces;
using Hangfire;
using System.Linq.Expressions;
namespace Infrastructure.BackgroundJobs
{
    internal class HangfireBackgroundJobService : IBackgroundJobService
    {
        public void Enqueue(Expression<Action> methodCall)
        {
            BackgroundJob.Enqueue(methodCall);

        }

        public void Schedule(Expression<Action> methodCall, TimeSpan delay)
        {
            BackgroundJob.Schedule(methodCall, delay);
        }
    }
}
