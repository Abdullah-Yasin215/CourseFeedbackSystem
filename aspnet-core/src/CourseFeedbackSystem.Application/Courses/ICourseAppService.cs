using Abp.Application.Services;
using Abp.Application.Services.Dto;
using CourseFeedbackSystem.Courses.Dto;
using System;

namespace CourseFeedbackSystem.Courses
{
    public interface ICourseAppService : IAsyncCrudAppService<CourseDto, Guid, PagedCourseResultRequestDto, CreateCourseDto, CourseDto>
    {
    }
}
