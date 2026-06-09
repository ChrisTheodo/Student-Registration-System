namespace Student_Registration_System.Services;
using Models;
using Student_Registration_System.Database;

public class CourseService
{
    public void addCourse(string Title, string Description, int Credits, int MaxCapacity)
    {
        if (Title == "")
        {
            throw new ArgumentException("Title cannot be empty");
        }
        
        Course course = new Course(Title, Description, Credits, MaxCapacity);
        InMemoryDatabase.Courses.Add(course);
        
    }

    public void deleteCourse(int Id)
    {
        var course = from c in InMemoryDatabase.Courses
            where c.CourseID == Id 
            select c;
        
        var coursefound = course.SingleOrDefault();
        
        if (coursefound == null) throw new InvalidOperationException("Course not found");
        
        InMemoryDatabase.Courses.Remove(coursefound);
    }
    
    public Course find(int ID)
    {
        var course = from c in InMemoryDatabase.Courses
            where c.CourseID == ID 
            select c;
        
        var coursefound = course.SingleOrDefault();
        
        if (coursefound == null) throw new InvalidOperationException("Course not found");
        
        return coursefound;
    }
}