namespace Student_Registration_System.Database;
using Student_Registration_System.Models;

public static class InMemoryDatabase        //gia tora kati aplo (tha to allakso sto mellon)
{
    public static List<Student> Students { get; set; } = new List<Student>();
    public static List<Course> Courses { get; set; } = new List<Course>();
    public static List<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}