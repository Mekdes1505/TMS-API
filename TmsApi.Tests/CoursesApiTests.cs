using System.Net;
using System.Net.Http.Json;
using TmsApi.Tests;

namespace Tms.Tests;

public class CoursesApiTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public CoursesApiTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
public async Task GetCourses_ReturnsOkAndPagedJson()
{
    var response = await _client.GetAsync("/api/v2/courses?page=1&pageSize=10");
    response.EnsureSuccessStatusCode();

    var courses = await response.Content.ReadFromJsonAsync<List<CourseRowJson>>();

    Assert.NotNull(courses);
    Assert.True(courses.Count > 0);
}

private sealed class CourseRowJson
{
    public int id { get; set; }
    public string code { get; set; } = "";
    public string title { get; set; } = "";
    public int maxCapacity { get; set; }
    public int enrollmentCount { get; set; }
}
}