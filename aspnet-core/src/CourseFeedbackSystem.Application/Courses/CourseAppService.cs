using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.Linq.Extensions;
using CourseFeedbackSystem.Authorization;
using CourseFeedbackSystem.Courses.Dto;
using CourseFeedbackSystem.Entities;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CourseFeedbackSystem.Courses
{
    [AbpAuthorize(PermissionNames.Pages_Courses)]
    public class CourseAppService : AsyncCrudAppService<Course, CourseDto, Guid, PagedCourseResultRequestDto, CreateCourseDto, CourseDto>, ICourseAppService
    {
        public CourseAppService(IRepository<Course, Guid> repository)
            : base(repository)
        {
        }

        public override async Task<CourseDto> CreateAsync(CreateCourseDto input)
        {
            CheckPermission(PermissionNames.Pages_Courses_Create);
            return await base.CreateAsync(input);
        }

        public override async Task<CourseDto> UpdateAsync(CourseDto input)
        {
            CheckPermission(PermissionNames.Pages_Courses_Edit);
            return await base.UpdateAsync(input);
        }

        public override async Task DeleteAsync(EntityDto<Guid> input)
        {
            CheckPermission(PermissionNames.Pages_Courses_Delete);
            await base.DeleteAsync(input);
        }

        protected override IQueryable<Course> CreateFilteredQuery(PagedCourseResultRequestDto input)
        {
            return Repository.GetAll()
                .WhereIf(!input.Keyword.IsNullOrWhiteSpace(), x => x.CourseName.Contains(input.Keyword) || x.InstructorName.Contains(input.Keyword) || x.Description.Contains(input.Keyword))
                .WhereIf(input.IsActive.HasValue, x => x.IsActive == input.IsActive.Value);
        }
    }
}
