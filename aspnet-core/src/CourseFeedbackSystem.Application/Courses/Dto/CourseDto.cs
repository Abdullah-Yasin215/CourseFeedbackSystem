using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using CourseFeedbackSystem.Entities;
using System;

namespace CourseFeedbackSystem.Courses.Dto
{
    [AutoMapFrom(typeof(Course))]
    public class CourseDto : AuditedEntityDto<Guid>
    {
        public string CourseName { get; set; }
        public string InstructorName { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
    }
}
