using System;
using System.Collections.Generic;

namespace StudentManagementSystem
{
    public enum Faculty
    {
        IT,
        Business,
        Law,
        Medicine,
        Arts
    }

    public class Course
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Credits { get; set; }
        public Course() { }

        public Course(int id, string name, int credits)
        {
            Id = id;
            Name = name;
            Credits = credits;
        }
    }

    public class Student
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
        public Faculty Faculty { get; set; }
        public double AverageScore { get; set; }
        public List<Course> Courses { get; set; } = new List<Course>();

        public Student() { }

        public Student(int id, string firstName, string lastName, int age, Faculty faculty, double averageScore)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            Age = age;
            Faculty = faculty;
            AverageScore = averageScore;
        }
    }
}
//აღწერები აქ მაქვს,თითქმის ყოველთვის ვაკეთებ რო მერე დროის გასვლის მერე ადვილად და მარტივად აღვიდგინო კოდი.
//აქ მაქვს Student, Course კლასები და Faculty enum.
//Student კლასში მაქვს Id, FirstName, LastName, Age, Faculty, AverageScore და Courses თვისებები. 
//Course კლასში მაქვს Id, Name და Credits თვისებები. Faculty არის enum რომელიც შეიცავს სხვადასხვა ფაკულტეტებს.