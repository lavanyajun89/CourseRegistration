1. Design Specification
1.1 Purpose and scope
This application implements enrollment and dropping for one course offering. It supports prerequisite validation, capacity enforcement, duplicate-request prevention, a FIFO waitlist, and promotion when an enrolled learner drops. The solution is intentionally a small console application with an in-memory store; it does not require a frontend or external database.
1.2 Service boundary and responsibilities
Program.cs is the presentation boundary. It reads commands and learner details from the console and displays the result returned by the service. EnrollmentService.cs owns the business rules and state transitions. Student.cs represents a learner and their prerequisite status. Keeping business logic out of the CLI allows the service to be unit-tested without console interaction.
1.3 Data and API design
The service uses simple in-memory collections:
Student: contains the learner name and a Boolean prerequisite status. List<Student> enrolledStudents: stores currently enrolled learners. Queue<Student> waitlist: stores eligible learners waiting for a seat in arrival order.
The service boundary exposes the following operations and state:
Component
Responsibility
Program.cs
Console menu, input collection, and display of operation results.
EnrollmentService.cs
Enrollment/drop validation, capacity checks, duplicate detection, state updates, and waitlist promotion.
Student.cs
Learner data: name and prerequisite-completion status.
EnrollmentServiceTests.cs
Automated unit tests for service behavior using xUnit.
Member
Input / output
Purpose
Enroll(Student)
Student → result message
Validates request; enrolls if capacity is available, otherwise adds the eligible learner to the waitlist.
Drop(string)
Learner name → result message
Removes an enrolled learner and attempts to promote a waitlisted learner.
AvailableSeats
Integer, read-only
Returns capacity minus the number of enrolled learners.
EnrolledStudents
Read-only learner list
Allows the CLI and tests to inspect current enrollment.
Waitlist
Read-only learner list
Allows the CLI and tests to inspect waitlist order.
The service returns simple result messages for this bounded CLI feature. A larger application could use structured result types or domain-specific exceptions instead.
