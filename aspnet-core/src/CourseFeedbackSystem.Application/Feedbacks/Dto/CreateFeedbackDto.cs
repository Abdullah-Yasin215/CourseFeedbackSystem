using Abp.AutoMapper;
using CourseFeedbackSystem.Entities;
using System;
using System.ComponentModel.DataAnnotations;

namespace CourseFeedbackSystem.Feedbacks.Dto
{
    public class CreateFeedbackDto
    {
        [Required]
        public Guid CourseId { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        [Required]
        public string StudentName { get; set; }

        [Required]
        public string Comment { get; set; }

        public string AttachmentPath { get; set; }
    }
}
