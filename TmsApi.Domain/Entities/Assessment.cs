namespace TmsApi.Domain.Entities;
public class Assessment
{
    public int Id { get; set;}
public required  string Title {get; set;}
public Decimal MaxScore {get; set;}
public Decimal Weight {get; set;}

public int CourseId{get; set;}
public Course Course {get; set;} =null!; 
}
