namespace Student_Registration_System.Models;

public class Student
{
    public int StudentID { get; }
    public string FullName { get; }
    public string DOB { get; }     // DOB: Date Of Birth
    public string Email { get; }
    public long Phone { get; }
    public DateTime RegistrationDate { get; } // format: Day Month Year (i.e. 10 January 2026)
    
    public static int lastID =0;

    public Student(int StudentID, string FullName, string DOB, string Email, long Phone, DateTime RegistrationDate)
    {
        this.StudentID = StudentID;
        this.FullName = FullName;
        this.DOB = DOB;
        this.Email = Email;
        this.Phone = Phone;
        this.RegistrationDate = RegistrationDate;

        lastID++;

    }
    
    
}