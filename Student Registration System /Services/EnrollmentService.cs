using Student_Registration_System.Database;
using Student_Registration_System.Models;

namespace Student_Registration_System.Services;

public class EnrollmentService
{
    public void CreateEnrollment(int studentId, int courseId, string status, int grade)
    {
        if (!InMemoryDatabase.Students.Any(student => student.StudentID == studentId))
        {
            throw new InvalidOperationException("Student not found");
        }
        if (!InMemoryDatabase.Courses.Any(course => course.CourseID == courseId))
        {
            throw new InvalidOperationException("Course not found");
        }
        
        
    }
}