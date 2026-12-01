namespace CourseEnrollmentApp;

public class Student
{
 public string Name { get; set; }
 public bool HasPrerequisite { get; set; }

 public Student(string name, bool hasPrerequisite)
 {
 Name = name;
 HasPrerequisite = hasPrerequisite;
 }
}

