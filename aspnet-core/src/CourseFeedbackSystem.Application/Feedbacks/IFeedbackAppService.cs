using Abp.Application.Services;
using Abp.Application.Services.Dto;
using CourseFeedbackSystem.Feedbacks.Dto;
using System;
using System.Threading.Tasks;

namespace CourseFeedbackSystem.Feedbacks
{
    public interface IFeedbackAppService : IAsyncCrudAppService<FeedbackDto, Guid, PagedFeedbackResultRequestDto, CreateFeedbackDto, FeedbackDto>
    {
        Task<DashboardStatsDto> GetDashboardStats();
    }
}
