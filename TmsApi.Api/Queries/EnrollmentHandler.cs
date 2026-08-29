using MediatR;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TmsApi.Application.Dtos;
using TmsApi.Infrastructure.Persistence;
using TmsApi.Application.Interfaces;
namespace TmsApi.Application.Enrollments.Queries
{
    public class GetAllEnrollmentsHandler 
        : IRequestHandler<GetAllEnrollmentsQuery, IEnumerable<EnrollmentDto>>
    {
        private readonly IEnrollmentService _service;

        public GetAllEnrollmentsHandler(IEnrollmentService service)
        {
            _service = service;
        }

        public async Task<IEnumerable<EnrollmentDto>> Handle(
            GetAllEnrollmentsQuery request, 
            CancellationToken cancellationToken)
        {
            return await _service.GetAllEnrollmentsAsync(cancellationToken);
        }
    }
}
