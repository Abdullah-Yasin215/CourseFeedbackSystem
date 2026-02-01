using Abp.Dependency;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Threading.BackgroundWorkers;
using Abp.Threading.Timers;
using Abp.Timing;
using CourseFeedbackSystem.Entities;
using System;
using System.Linq;

namespace CourseFeedbackSystem.Jobs
{
    public class FeedbackReminderWorker : PeriodicBackgroundWorkerBase, ISingletonDependency
    {
        private readonly IRepository<Course, Guid> _courseRepository;
        private readonly IRepository<Feedback, Guid> _feedbackRepository;

        public FeedbackReminderWorker(
            AbpTimer timer,
            IRepository<Course, Guid> courseRepository,
            IRepository<Feedback, Guid> feedbackRepository)
            : base(timer)
        {
            _courseRepository = courseRepository;
            _feedbackRepository = feedbackRepository;
            Timer.Period = 24 * 60 * 60 * 1000; // 1 day
        }

        [UnitOfWork]
        protected override void DoWork()
        {
            var tenDaysAgo = Clock.Now.AddDays(-10);

            var activeCourses = _courseRepository.GetAllList(c => c.IsActive);

            foreach (var course in activeCourses)
            {
                var hasRecentFeedback = _feedbackRepository.Count(f => f.CourseId == course.Id && f.CreationTime >= tenDaysAgo) > 0;

                if (!hasRecentFeedback)
                {
                    Logger.Warn($"No feedback received for Course {course.CourseName} in last 10 days.");
                }
            }
        }
    }
}
