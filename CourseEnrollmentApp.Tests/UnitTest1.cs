using Xunit;
using CourseEnrollmentApp;
using System.Linq;

namespace CourseEnrollmentApp.Tests;

public class EnrollmentServiceTests
{
// Test 1: Enrollment succeeds when capacity is available
[Fact]
public void Enroll_WhenSeatAvailable_ShouldEnrollStudent()
{
var service = new EnrollmentService(2);

var student = new Student("John", true);

var result = service.Enroll(student);

Assert.Contains("enrolled successfully", result);
Assert.Single(service.EnrolledStudents);
Assert.Equal(1, service.AvailableSeats);
}

// Test 2: Eligible student joins waitlist when course is full
[Fact]
public void Enroll_WhenCourseFull_ShouldAddToWaitlist()
{
var service = new EnrollmentService(1);

service.Enroll(new Student("John", true));

var result = service.Enroll(new Student("David", true));

Assert.Contains("waitlist", result);
Assert.Single(service.EnrolledStudents);
Assert.Single(service.Waitlist);
}

// Test 3: Duplicate enrollment should be rejected
[Fact]
public void Enroll_DuplicateStudent_ShouldNotCreateDuplicate()
{
var service = new EnrollmentService(2);

service.Enroll(new Student("John", true));

var result = service.Enroll(new Student("john", true));

Assert.Contains("Duplicate", result);
Assert.Single(service.EnrolledStudents);
}

// Test 4: Earliest eligible student should be promoted
[Fact]
public void Drop_ShouldPromoteEarliestEligibleStudent()
{
var service = new EnrollmentService(1);

service.Enroll(new Student("John", true));
service.Enroll(new Student("David", true));
service.Enroll(new Student("Sarah", true));

service.Drop("John");

Assert.Contains(
service.EnrolledStudents,
s => s.Name == "David");

Assert.Contains(
service.Waitlist,
s => s.Name == "Sarah");
}

// Test 5: Ineligible learner should not be enrolled
[Fact]
public void Enroll_WithoutPrerequisite_ShouldRejectStudent()
{
var service = new EnrollmentService(2);

var result = service.Enroll(
new Student("Sarah", false));

Assert.Contains("Prerequisite", result);
Assert.Empty(service.EnrolledStudents);
Assert.Empty(service.Waitlist);
}

// Test 6: Ineligible learner cannot enter waitlist
// even when course is full
[Fact]
public void Enroll_IneligibleStudent_WhenCourseFull_ShouldNotAddtoWaitList()
{
var service = new EnrollmentService(1);

service.Enroll(new Student("John", true));
var result = service.Enroll(new Student("Sarah", false));


Assert.Contains("Prerequisite", result);
Assert.Single(service.EnrolledStudents);
Assert.Empty(service.Waitlist);
Assert.Equal(0, service.AvailableSeats);


}

// Test 7: Dropping a non-existent student
[Fact]
public void Drop_NonExistingStudent_ShouldNotChangeState()
{
var service = new EnrollmentService(2);

service.Enroll(new Student("John", true));

var result = service.Drop("David");

Assert.Contains("not enrolled", result);
Assert.Single(service.EnrolledStudents);
Assert.Equal(1, service.AvailableSeats);
}

// Test 8: Repeated drop should be rejected
[Fact]
public void Drop_SameStudentTwice_ShouldRejectSecondDrop()
{
var service = new EnrollmentService(2);

service.Enroll(new Student("John", true));

service.Drop("John");

var result = service.Drop("John");

Assert.Contains("not enrolled", result);
Assert.Empty(service.EnrolledStudents);
Assert.Equal(2, service.AvailableSeats);
}

// Test 9: Empty student name should be rejected
[Fact]
public void Enroll_EmptyName_ShouldRejectRequest()
{
var service = new EnrollmentService(2);

var result = service.Enroll(
new Student(" ", true));

Assert.Contains("Invalid", result);
Assert.Empty(service.EnrolledStudents);
}

// Test 10: Null student should be rejected
[Fact]
public void Enroll_NullStudent_ShouldRejectRequest()
{
var service = new EnrollmentService(2);

var result = service.Enroll(null);

Assert.Contains("Invalid", result);
Assert.Empty(service.EnrolledStudents);
}

// Test 11: Invalid capacity should be rejected
[Fact]
public void Constructor_InvalidCapacity_ShouldThrowException()
{
Assert.Throws<ArgumentException>(
() => new EnrollmentService(0));
}
}
