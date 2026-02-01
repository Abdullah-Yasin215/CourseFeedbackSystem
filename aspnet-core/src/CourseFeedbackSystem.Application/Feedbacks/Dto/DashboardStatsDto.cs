using System.Collections.Generic;

namespace CourseFeedbackSystem.Feedbacks.Dto
{
    public class DashboardStatsDto
    {
        public int TotalFeedbacks { get; set; }
        public double AverageRating { get; set; }
        public List<TopCourseDto> TopCourses { get; set; }
    }

    public class TopCourseDto
    {
        public string CourseName { get; set; }
        public double AverageRating { get; set; }
    }
}
