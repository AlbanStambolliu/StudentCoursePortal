namespace StudentCoursePortal.Models;

public class Course
{
    public int Id { get; set; }
    public string Code { get; set; }
    public string Title { get; set; }
    public int Credits { get; set; }
    public string Description { get; set; }

    public Course(int id, string code, string title,
        int credits, string description = "")
    {
        Id = id;
        Code = code;
        Title = title;
        Credits = credits;
        Description = description;
    }

    public string Describe()
    {
        return $"{Code}: {Title} ({Credits} credits)";
    }
}
