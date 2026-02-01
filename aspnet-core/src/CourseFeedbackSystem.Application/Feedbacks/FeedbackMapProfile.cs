using AutoMapper;
using CourseFeedbackSystem.Entities;
using CourseFeedbackSystem.Feedbacks.Dto;

namespace CourseFeedbackSystem.Feedbacks
{
    public class FeedbackMapProfile : Profile
    {
        public FeedbackMapProfile()
        {
            CreateMap<Feedback, FeedbackDto>()
                .ForMember(x => x.CourseName, opt => opt.MapFrom(x => x.Course.CourseName));

            CreateMap<FeedbackDto, Feedback>()
                .ForMember(x => x.Course, opt => opt.Ignore());

            CreateMap<CreateFeedbackDto, Feedback>();
        }
    }
}
