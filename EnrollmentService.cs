using System;
using System.Collections.Generic;
using System.Linq;

namespace CourseEnrollmentApp;

public class EnrollmentService
{
 private readonly int capacity;

 private readonly List<Student> enrolledStudents = new();

 private readonly Queue<Student> waitlist = new();

 public EnrollmentService(int capacity)
 {
 if (capacity <= 0)
 throw new ArgumentException("Capacity must be greater than zero.");

 this.capacity = capacity;
 }

 public IReadOnlyList<Student> EnrolledStudents =>
 enrolledStudents.AsReadOnly();

 public IReadOnlyList<Student> Waitlist =>
 waitlist.ToArray();

 public int AvailableSeats => capacity - enrolledStudents.Count;

 public string Enroll(Student? student)
 {
 if (student == null ||
 string.IsNullOrWhiteSpace(student.Name))
 return "Invalid student request.";

 if (FindStudent(student.Name))
 return "Duplicate request. Student already exists.";

 if (!student.HasPrerequisite)
 return "Enrollment rejected. Prerequisite not completed.";

 if (AvailableSeats > 0)
 {
 enrolledStudents.Add(student);
 return student.Name + " enrolled successfully.";
 }

 waitlist.Enqueue(student);

 return student.Name + " added to waitlist.";
 }

 public string Drop(string? name)
 {
 if (string.IsNullOrWhiteSpace(name))
 return "Invalid student name.";

 Student? student = enrolledStudents.FirstOrDefault(s =>
 s.Name.Equals(name.Trim(),
 StringComparison.OrdinalIgnoreCase));

 if (student == null)
 return "Drop failed. Student is not enrolled.";

 enrolledStudents.Remove(student);

 string result = student.Name + " dropped successfully.";

 Student? promoted = PromoteNextEligible();

 if (promoted != null)
 result += "\n" + promoted.Name + " promoted from waitlist.";
 else
 result += "\nNo eligible student available for promotion.";

 return result;
 }

 private Student? PromoteNextEligible()
 {
 int count = waitlist.Count;

 Student? promoted = null;

 Queue<Student> remaining = new();

 for (int i = 0; i < count; i++)
 {
 Student current = waitlist.Dequeue();

 if (promoted == null && current.HasPrerequisite)
 {
 promoted = current;
 }
 else
 {
 remaining.Enqueue(current);
 }
 }

 while (remaining.Count > 0)
 waitlist.Enqueue(remaining.Dequeue());

 if (promoted != null)
 enrolledStudents.Add(promoted);

 return promoted;
 }

 private bool FindStudent(string name)
 {
 return enrolledStudents.Any(s =>
 s.Name.Equals(name,
 StringComparison.OrdinalIgnoreCase))
 ||
 waitlist.Any(s =>
 s.Name.Equals(name,
 StringComparison.OrdinalIgnoreCase));
 }
}