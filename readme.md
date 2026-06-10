# C# Exercise Project: Student Registration System

## Objective
Create a console application in C# to manage students, courses, and enrollments using object-oriented programming.

---

## Requirements

###  Student Management
Create a Student class with:
- StudentId (int, unique)
- FullName (string)
- DateOfBirth (DateTime)
- Email (string)
- Phone (string)
- RegistrationDate (DateTime)

You must implement:
- Add a student
- Display all students
- Search student by ID
- Delete student

---

### Course Management
Create a Course class with:
- CourseId (int, unique)
- Title (string)
- Description (string)
- Credits (int)
- MaxCapacity (int)

You must implement:
- Add course
- Display all courses
- Search course by ID
- Delete course

---

### Enrollment Management
Create an Enrollment class with:
- StudentId (int)
- CourseId (int)
- Status (Active,Completed,Dropped)
- Grade (0-10)

You must implement:
- Enroll a student in a course
- Remove an enrollment
- Display all enrollments
- Display all courses for a specific student
- Display all students in a specific course

---

## Business Rules
You must enforce:
- A student cannot enroll in the same course twice
- A course cannot exceed its maximum capacity
- StudentId and CourseId must exist before enrollment
- Do not allow duplicate emails for students

---

Username: admin

Password: password


