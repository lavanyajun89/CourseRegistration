using CourseEnrollmentApp;

class Program
{
static void Main()
{
EnrollmentService service = new EnrollmentService(2);

while (true)
{
Console.WriteLine("\n===== COURSE ENROLLMENT SYSTEM =====");
Console.WriteLine("1. Enroll Student");
Console.WriteLine("2. Drop Student");
Console.WriteLine("3. Display Students");
Console.WriteLine("4. Exit");

Console.Write("Enter choice: ");

string? choice = Console.ReadLine();

switch (choice)
{
case "1":
Console.Write("Student name: ");
string? name = Console.ReadLine();

Console.Write("Prerequisite completed? (Y/N): ");
string? answer = Console.ReadLine();

if (answer == null ||
(!answer.Equals("Y", StringComparison.OrdinalIgnoreCase) &&
!answer.Equals("N", StringComparison.OrdinalIgnoreCase)))
{
Console.WriteLine("Invalid prerequisite input.");
break;
}

bool eligible =
answer.Equals("Y", StringComparison.OrdinalIgnoreCase);

Console.WriteLine(service.Enroll(
new Student(name ?? "", eligible)));

break;

case "2":
Console.Write("Student name to drop: ");
Console.WriteLine(service.Drop(Console.ReadLine()));
break;

case "3":
Console.WriteLine("\nEnrolled:");

foreach (var student in service.EnrolledStudents)
Console.WriteLine(student.Name);

Console.WriteLine("\nWaitlist:");

foreach (var student in service.Waitlist)
Console.WriteLine(student.Name);

Console.WriteLine(
$"\nAvailable seats: {service.AvailableSeats}");
break;

case "4":
return;

default:
Console.WriteLine("Invalid choice.");
break;
}
}
}
}