using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Course
{
    public string Code { get; }
    public string Name { get; }
    public List<string> Prerequisites { get; }
    public string TimeSlot { get; }  

    public Course(string code, string name, string timeSlot, List<string> prerequisites = null)
    {
        Code = code.ToUpper();
        Name = name;
        TimeSlot = timeSlot.ToUpper();
        Prerequisites = prerequisites ?? new List<string>();
    }

    public (bool canEnroll, List<string> reasons) CanEnroll(HashSet<string> completedCourses)
    {
        var reasons = new List<string>();

        foreach (var prereq in Prerequisites)
        {
            if (!completedCourses.Contains(prereq.ToUpper()))
            {
                reasons.Add($"Missing prerequisite: {prereq}");
            }
        }

        return (reasons.Count == 0, reasons);
    }

    public bool HasTimeConflictWith(Course other)
    {
        return TimeSlot == other.TimeSlot;
    }

    public override string ToString()
    {
        return $"{Code}: {Name} ({TimeSlot})";
    }
}
public class EnrollmentSystem
{
    private Dictionary<string, Course> catalog = new Dictionary<string, Course>();
    private List<Course> enrolledCourses = new List<Course>();

    public void AddCourseToCatalog(Course course)
    {
        catalog[course.Code] = course;
    }

    public (bool approved, List<string> messages) TryEnroll(string courseCode, HashSet<string> completedCourses)
    {
        courseCode = courseCode.ToUpper();

        if (!catalog.ContainsKey(courseCode))
        {
            return (false, new List<string> { $"Course {courseCode} not found in catalog" });
        }

        var requestedCourse = catalog[courseCode];

        var (prereqOk, prereqReasons) = requestedCourse.CanEnroll(completedCourses);

        var conflictReasons = new List<string>();
        foreach (var enrolledCourse in enrolledCourses)
        {
            if (requestedCourse.HasTimeConflictWith(enrolledCourse))
            {
                conflictReasons.Add($"Time conflict with {enrolledCourse}");
            }
        }

        var allReasons = prereqReasons.Concat(conflictReasons).ToList();

        if (allReasons.Count == 0)
        {
            enrolledCourses.Add(requestedCourse);
            return (true, new List<string> { $"Successfully enrolled in {requestedCourse}" });
        }
        else
        {
            return (false, allReasons);
        }
    }

    public void DisplayEnrollmentAttempt(string courseCode, HashSet<string> completedCourses)
    {
        var (approved, messages) = TryEnroll(courseCode, completedCourses);

        Console.WriteLine($"\nEnrollment attempt for {courseCode.ToUpper()}:");
        foreach (var message in messages)
        {
            Console.WriteLine($"- {message}");
        }

        if (approved)
        {
            Console.WriteLine("APPROVED");
        }
        else
        {
            Console.WriteLine("REJECTED");
        }
    }
}

namespace Course_Planner_with_Prerequisites
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                var system = new EnrollmentSystem();
                var completedCourses = new HashSet<string> { "MATH101", "ENG101", "CS101" };

                system.AddCourseToCatalog(new Course("CS101", "Intro to Programming", "MWF10"));
                system.AddCourseToCatalog(new Course("CS201", "Data Structures", "MWF11", new List<string> { "CS101" }));
                system.AddCourseToCatalog(new Course("CS202", "Algorithms", "MWF11", new List<string> { "CS201" }));
                system.AddCourseToCatalog(new Course("MATH101", "College Algebra", "TTH9"));
                system.AddCourseToCatalog(new Course("MATH201", "Calculus I", "MWF10", new List<string> { "MATH101" }));

                system.DisplayEnrollmentAttempt("CS201", completedCourses);
                system.DisplayEnrollmentAttempt("CS202", completedCourses);
                system.DisplayEnrollmentAttempt("MATH201", completedCourses);
                system.DisplayEnrollmentAttempt("ART101", completedCourses);

                system.DisplayEnrollmentAttempt("CS202", completedCourses);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
