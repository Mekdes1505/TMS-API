using MediatR;

namespace TmsApi.Application.Features.Courses.Commands
{
    public class UpdateCourseCommand : IRequest<bool>
    {
        public string Code { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public int MaxCapacity { get; set; }
    }
}
