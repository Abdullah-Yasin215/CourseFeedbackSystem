using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Linq.Extensions;
using Abp.Extensions;
using Abp.Authorization;
using Abp.Configuration;
using Abp.Domain.Repositories;
using Abp.UI;
using CourseFeedbackSystem.Authorization;
using CourseFeedbackSystem.Configuration;
using CourseFeedbackSystem.Entities;
using CourseFeedbackSystem.Feedbacks.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CourseFeedbackSystem.Feedbacks
{
    [AbpAuthorize(PermissionNames.Pages_Feedbacks)]
    public class FeedbackAppService : AsyncCrudAppService<Feedback, FeedbackDto, Guid, PagedFeedbackResultRequestDto, CreateFeedbackDto, FeedbackDto>, IFeedbackAppService
    {
        private readonly IRepository<Course, Guid> _courseRepository;

        public FeedbackAppService(
            IRepository<Feedback, Guid> repository,
            IRepository<Course, Guid> courseRepository)
            : base(repository)
        {
            _courseRepository = courseRepository;
        }

        protected override IQueryable<Feedback> CreateFilteredQuery(PagedFeedbackResultRequestDto input)
        {
            return Repository.GetAllIncluding(x => x.Course)
                .WhereIf(input.CourseId.HasValue, x => x.CourseId == input.CourseId.Value)
                .WhereIf(input.MinRating.HasValue, x => x.Rating >= input.MinRating.Value)
                .WhereIf(input.MaxRating.HasValue, x => x.Rating <= input.MaxRating.Value)
                .WhereIf(!input.Keyword.IsNullOrWhiteSpace(), x => x.Comment.Contains(input.Keyword) || x.Course.CourseName.Contains(input.Keyword));
        }

        public override async Task<FeedbackDto> CreateAsync(CreateFeedbackDto input)
        {
            CheckPermission(PermissionNames.Pages_Feedbacks_Create);

            var maxFeedback = await SettingManager.GetSettingValueAsync<int>(AppSettingNames.MaxFeedbackPerCourse);
            var currentCount = await Repository.CountAsync(f => f.CourseId == input.CourseId);

            if (currentCount >= maxFeedback)
            {
                throw new UserFriendlyException($"Cannot add more feedback. Max limit ({maxFeedback}) reached for this course.");
            }

            return await base.CreateAsync(input);
        }

        public override async Task<FeedbackDto> UpdateAsync(FeedbackDto input)
        {
            CheckPermission(PermissionNames.Pages_Feedbacks_Edit);

            var feedback = await Repository.GetAsync(input.Id);
            if (feedback.CreatorUserId != AbpSession.UserId && !PermissionChecker.IsGranted(PermissionNames.Pages_Tenants))
            {
                throw new UserFriendlyException("You can only edit your own feedback.");
            }

            // Manually map the properties to ensure update works
            feedback.CourseId = input.CourseId;
            feedback.StudentName = input.StudentName;
            feedback.Rating = input.Rating;
            feedback.Comment = input.Comment;
            feedback.AttachmentPath = input.AttachmentPath;

            await Repository.UpdateAsync(feedback);

            return MapToEntityDto(feedback);
        }

        public override async Task DeleteAsync(EntityDto<Guid> input)
        {
            CheckPermission(PermissionNames.Pages_Feedbacks_Delete);

            var feedback = await Repository.GetAsync(input.Id);
            if (feedback.CreatorUserId != AbpSession.UserId && !PermissionChecker.IsGranted(PermissionNames.Pages_Tenants))
            {
                throw new UserFriendlyException("You can only delete your own feedback.");
            }

            await base.DeleteAsync(input);
        }

        public async Task<DashboardStatsDto> GetDashboardStats()
        {
            var totalFeedbacks = await Repository.CountAsync();
            var feedbacks = Repository.GetAllIncluding(f => f.Course).ToList();

            var averageRating = feedbacks.Count > 0
                ? feedbacks.Average(f => f.Rating)
                : 0;

            var topCourses = feedbacks
                .Where(f => f.Course != null)
                .GroupBy(f => f.Course.CourseName)
                .Select(g => new TopCourseDto
                {
                    CourseName = g.Key,
                    AverageRating = g.Average(f => f.Rating)
                })
                .OrderByDescending(x => x.AverageRating)
                .Take(5)
                .ToList();

            return new DashboardStatsDto
            {
                TotalFeedbacks = totalFeedbacks,
                AverageRating = averageRating,
                TopCourses = topCourses
            };
        }
    }
}
