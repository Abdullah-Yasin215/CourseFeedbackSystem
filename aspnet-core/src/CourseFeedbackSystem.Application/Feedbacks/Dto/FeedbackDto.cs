using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using CourseFeedbackSystem.Entities;
using System;

namespace CourseFeedbackSystem.Feedbacks.Dto
{
    public class FeedbackDto : CreationAuditedEntityDto<Guid>
    {
        public Guid CourseId { get; set; }
        public string CourseName { get; set; }
        public string StudentName { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }

        public string AttachmentPath { get; set; }
    }
}
