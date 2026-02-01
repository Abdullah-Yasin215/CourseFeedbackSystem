using Abp.Zero.EntityFrameworkCore;
using CourseFeedbackSystem.Authorization.Roles;
using CourseFeedbackSystem.Authorization.Users;
using CourseFeedbackSystem.MultiTenancy;
using Microsoft.EntityFrameworkCore;

namespace CourseFeedbackSystem.EntityFrameworkCore;

public class CourseFeedbackSystemDbContext : AbpZeroDbContext<Tenant, Role, User, CourseFeedbackSystemDbContext>
{
    /* Define a DbSet for each entity of the application */
    public DbSet<CourseFeedbackSystem.Entities.Course> Courses { get; set; }
    public DbSet<CourseFeedbackSystem.Entities.Feedback> Feedbacks { get; set; }

    public CourseFeedbackSystemDbContext(DbContextOptions<CourseFeedbackSystemDbContext> options)
        : base(options)
    {
    }
}

