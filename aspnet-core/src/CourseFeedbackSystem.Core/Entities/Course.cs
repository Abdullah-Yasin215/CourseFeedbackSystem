using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CourseFeedbackSystem.Entities
{
    [Table("Courses")]
    public class Course : AuditedEntity<Guid>, IPassivable
    {
        public const int MaxNameLength = 256;

        [Required]
        [StringLength(MaxNameLength)]
        public string CourseName { get; set; }

        public string InstructorName { get; set; }
        
        public string Description { get; set; }
        
        public bool IsActive { get; set; }

        public Course()
        {
            IsActive = true;
        }
    }
}
