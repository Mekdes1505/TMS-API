using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TmsApi.Domain.Entities;
using TmsApi.Application.Interfaces; // for IEnrollmentService

namespace TmsApi.Infrastructure.Workers
{
    public class EnrollmentWorker
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public EnrollmentWorker(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        public async Task ProcessBatchAsync(CancellationToken ct = default)
        {
            using var scope = _scopeFactory.CreateScope();

            var svc = scope.ServiceProvider.GetRequiredService<IEnrollmentService>();

            var all = await svc.GetAllAsync(ct);

            Console.WriteLine($"Processed {all.Count()} enrollments");
        }
    }
}
