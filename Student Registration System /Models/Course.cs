namespace Student_Registration_System.Models;

public class Course(string Title, string Description, int Credits, int MaxCapacity)
{
    public static int lastID = 0;
    
    public int CourseID { get; } = ++lastID;
    public string Title { get; } = Title;
    public string Description { get; } = Description;
    public int Credits { get; } = Credits;
    public int MaxCapacity { get; } = MaxCapacity;
    

}