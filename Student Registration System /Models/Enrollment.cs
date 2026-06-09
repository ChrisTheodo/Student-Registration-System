namespace Student_Registration_System.Models;

public class Enrollment(int StudentID, int CourseID, string Status, int Grade)
{
    public int Student { get; } = StudentID;
    public int CourseID { get; } = CourseID;
    public string Status { get; set; } = Status;
    public int Grade { get; set; } = Grade;
}