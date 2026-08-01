using System;
using System.Collections.Generic;
using System.Text;

namespace StudentManagementSystem
{
    public class StudentNotFoundException : Exception
    {
        public StudentNotFoundException(string message) : base(message) { }
    }

    public class InvalidFacultyException : Exception
    {
        public InvalidFacultyException(string message) : base(message) { }
    }

    
    public static class StudentExtensions
    {
        public static string GetFullName(this Student student)
        {
            return $"{student.FirstName} {student.LastName}";
        }
    }

    
    public static class StudentValidator
    {
        public static bool Validate(Student student, out string errorMessage)
        {
            if (student.Id <= 0)
            {
                errorMessage = "ID must be greater than 0.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(student.FirstName) || string.IsNullOrWhiteSpace(student.LastName))
            {
                errorMessage = "First and Last names cannot be empty.";
                return false;
            }
            if (student.Age < 16 || student.Age > 100)
            {
                errorMessage = "Age must be between 16 and 100.";
                return false;
            }
            if (student.AverageScore < 0 || student.AverageScore > 100)
            {
                errorMessage = "Average score must be between 0 and 100.";
                return false;
            }

            

            errorMessage = string.Empty;
            return true;
        }
    }
}
//აქ მაქვს StudentNotFoundException, InvalidFacultyException კლასები რომლებიც მემკვიდრეობით იღებენ Exception კლასს.
//ამ კლასში მაქვს StudentExtensions კლასიც სადაც მაქვს GetFullName მეთოდი რომელიც აბრუნებს სტუდენტის სრულ სახელს.
//გარდა ამისა , მაქვს StudentValidator კლასიც სადაც Validate მეთოდი ამოწმებს სტუდენტის მონაცემებს და აბრუნებს შეცდომის შეტყობინებას თუ მონაცემები არასწორია.
