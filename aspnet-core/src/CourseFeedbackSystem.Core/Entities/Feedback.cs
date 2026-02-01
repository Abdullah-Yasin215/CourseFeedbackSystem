using Abp.Domain.Entities.Auditing;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CourseFeedbackSystem.Entities
{
    [Table("Feedbacks")]
    public class Feedback : CreationAuditedEntity<Guid>
    {
        public Guid CourseId { get; set; }
        
        [ForeignKey("CourseId")]
        public virtual Course Course { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        [Required]
        public string StudentName { get; set; }

        [Required]
        public string Comment { get; set; }
        
        public string AttachmentPath { get; set; }
    }
}
