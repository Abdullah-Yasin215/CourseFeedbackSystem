using Abp.Application.Services.Dto;
using System;

namespace CourseFeedbackSystem.Feedbacks.Dto
{
    public class PagedFeedbackResultRequestDto : PagedAndSortedResultRequestDto
    {
        public string Keyword { get; set; }
        public Guid? CourseId { get; set; }
        public int? MinRating { get; set; }
        public int? MaxRating { get; set; }
    }
}
