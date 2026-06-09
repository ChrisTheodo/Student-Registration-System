using Student_Registration_System.Database;

namespace Student_Registration_System.Services;
using Student_Registration_System.Models;

public class StudentService
{
    enum Months   //using tolower
    {
        january = 1,
        february = 2,
        march = 3,
        april = 4,
        may = 5,
        june = 6,
        july = 7,
        august = 8,
        september = 9,
        october = 10,
        november = 11,
        december = 12
    }
    
    
    public void addStudent(string FullName, string DOB, string Email, long Phone)
    {
        if (FullName == "" || DOB == "" || Email == "" || Phone == 0)
        {
            throw new ArgumentException("Please enter all fields");
        }

        if (!Email.Contains('@') || !Email.Contains('.'))
        {
            throw new ArgumentException("Please enter a valid email address");
        }

        if (Phone < 1000000 || Phone > 999999999999999)
        {
            throw new ArgumentException("Please enter a valid phone number");
        }
        
        
        
        string[] parts = DOB.Split(' ');
        
        
        if (parts.Length != 3)  throw new ArgumentException("DOB must be in format: day month year");
        
        int day = int.Parse(parts[0]);
        Months month = Enum.Parse<Months>(parts[1].ToLower());
        int year = int.Parse(parts[2]);

        DOB = $"{day}/{(int)month}/{year}";
        
        
        Student student = new Student(Models.Student.lastID, FullName, DOB, Email, Phone, DateTime.Now); 
        InMemoryDatabase.Students.Add(student);
    }

    public void removeStudent(int ID)
    {
        var student = from s in InMemoryDatabase.Students
            where s.StudentID == ID 
            select s;
        
        var studentfound = student.SingleOrDefault();
        
        if (studentfound == null) throw new InvalidOperationException("Student not found");
        
        InMemoryDatabase.Students.Remove(studentfound);
    }

    public Student find(int ID)
    {
        var student = from s in InMemoryDatabase.Students
            where s.StudentID == ID 
            select s;
        
        var studentfound = student.SingleOrDefault();
        
        if (studentfound == null) throw new InvalidOperationException("Student not found");
        
        return studentfound;
    }
}