using Microsoft.AspNetCore.SignalR;
using TmsApi.Application.Dtos;
using TmsApi.Application.Hubs;
namespace TmsApi.Api.Hubs;
public class TmsHub : Hub<ITmsHubClient>
{
public override async Task OnConnectedAsync()
{
var studentId = Context.GetHttpContext()?.Request.Query["studentId"].ToString();
if (!string.IsNullOrWhiteSpace(studentId))
{
await Groups.AddToGroupAsync(Context.ConnectionId, GroupNames.Student(studentId));
}
await base.OnConnectedAsync();
}
public async Task JoinCourseGroup(string courseId)
{
await Groups.AddToGroupAsync(Context.ConnectionId, GroupNames.Course(courseId));
}
public async Task LeaveCourseGroup(string courseId)
{
await Groups.RemoveFromGroupAsync(Context.ConnectionId, GroupNames.Course(courseId));
}
public override async Task OnDisconnectedAsync(Exception? exception)
{
await base.OnDisconnectedAsync(exception);
}
}
public static class GroupNames
{
public static string Student(string studentId) => $"student-{studentId}";
public static string Course(string courseId) => $"course-{courseId}";
}
public interface ITmsHubClient
{
    Task ReceiveEnrollmentStatusUpdated(int enrollmentId, string status);
    Task ReceiveEnrollmentStatusUpdated(string v1, string v2);
    Task ReceiveEnrollmentStatusUpdated(object value, string v);
    Task ReceiveEnrollmentUpdated(EnrollmentDto dto);
    Task ReceiveTranscriptReady(string reportId, string downloadUrl);
    Task TranscriptReady(string reportId, string downloadUrl);
}
