using Abp.AutoMapper;
using CourseFeedbackSystem.Entities;
using System.ComponentModel.DataAnnotations;

namespace CourseFeedbackSystem.Courses.Dto
{
    [AutoMapTo(typeof(Course))]
    public class CreateCourseDto
    {
        [Required]
        [StringLength(Course.MaxNameLength)]
        public string CourseName { get; set; }

        [Required]
        public string InstructorName { get; set; }
        
        public string Description { get; set; }
        public bool IsActive { get; set; }
    }
}
