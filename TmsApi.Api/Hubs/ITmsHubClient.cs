using System.Threading.Tasks;

namespace TmsApi.Application.Hubs;
public interface ITmsHubClient
{
        Task ReceiveEnrollmentStatusUpdated(string id, string status);
Task ReceiveTranscriptReady(string reportId, string downloadUrl);
Task ReceiveCourseUpdate(string courseId, string message);
Task ReceiveGradePosted(string courseId, int studentId, decimal grade);

}
