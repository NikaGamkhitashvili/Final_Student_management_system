using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace StudentManagementSystem
{
    
    public delegate void StudentAddedHandler(string message);

    public class StudentRepository
    {
        private readonly List<Student> _studentList = new List<Student>();
        private readonly Dictionary<int, Student> _studentDict = new Dictionary<int, Student>();
        private const string FilePath = "students.json";

        
        public event StudentAddedHandler OnStudentAdded;

        public StudentRepository()
        {
            //ანონიმური დელეგატი მწვანედ.
            OnStudentAdded += delegate (string msg)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"[NOTIFICATION]: {msg}");
                Console.ResetColor();
            };
        }

        public void AddStudent(Student student)
        {
            if (_studentDict.ContainsKey(student.Id))
            {
                throw new ArgumentException($"Student with ID {student.Id} already exists.");
            }

            _studentList.Add(student);
            _studentDict.Add(student.Id, student);

            
            OnStudentAdded?.Invoke("Student Added Successfully!");//აგზავნის შეტყობინება სტუდენტის დამატების
        }

        public void UpdateStudent(Student updatedStudent)
        {
            if (!_studentDict.ContainsKey(updatedStudent.Id))
            {
                throw new StudentNotFoundException($"Cannot update. Student ID {updatedStudent.Id} was not found.");
            }

            var index = _studentList.FindIndex(s => s.Id == updatedStudent.Id);
            if (index != -1)
            {
                _studentList[index] = updatedStudent;
                _studentDict[updatedStudent.Id] = updatedStudent;
            }
        }

        public void DeleteStudent(int id)
        {
            if (!_studentDict.ContainsKey(id))
            {
                throw new StudentNotFoundException($"Cannot delete. Student with ID {id} was not found.");
            }

            var student = _studentDict[id];
            _studentList.Remove(student);
            _studentDict.Remove(id);
        }

        public Student GetStudent(int id)
        {
            if (!_studentDict.TryGetValue(id, out var student))
            {
                throw new StudentNotFoundException($"Student with ID {id} was not found.");
            }
            return student;
        }

        public List<Student> GetAllStudents() => _studentList;

        public List<Student> Search(string query)
        {
            return _studentList.Where(s =>
                s.FirstName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                s.LastName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                s.GetFullName().Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        
        public void Save()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                using (FileStream fs = new FileStream(FilePath, FileMode.Create, FileAccess.Write))
                {
                    JsonSerializer.Serialize(fs, _studentList, options);
                }
                Console.WriteLine("Data successfully saved to students.json.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving data: {ex.Message}");
            }
        }

        
        public void Load()
        {
            if (!File.Exists(FilePath)) return;

            try
            {
                using (FileStream fs = new FileStream(FilePath, FileMode.Open, FileAccess.Read))
                {
                    var loadedStudents = JsonSerializer.Deserialize<List<Student>>(fs);
                    if (loadedStudents != null)
                    {
                        _studentList.Clear();
                        _studentDict.Clear();

                        foreach (var s in loadedStudents)
                        {
                            _studentList.Add(s);
                            _studentDict[s.Id] = s;
                        }
                    }
                }
                Console.WriteLine("Data successfully loaded from students.json.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading data: {ex.Message}");
            }
        }

        #region LINQ Queries

        public IEnumerable<Student> SortByAge() => _studentList.OrderBy(s => s.Age);

        public IEnumerable<Student> SortByScoreDescending() => _studentList.OrderByDescending(s => s.AverageScore);

        public IEnumerable<Student> FilterByFaculty(Faculty faculty) => _studentList.Where(s => s.Faculty == faculty);

        public IEnumerable<Student> FilterHighPerformers() => _studentList.Where(s => s.AverageScore > 90);

        public IEnumerable<Student> FilterAdults() => _studentList.Where(s => s.Age >= 18);

        public double GetAverageScore() => _studentList.Any() ? _studentList.Average(s => s.AverageScore) : 0;

        public Student GetTopStudent() => _studentList.OrderByDescending(s => s.AverageScore).FirstOrDefault();

        public IEnumerable<IGrouping<Faculty, Student>> GroupByFaculty() => _studentList.GroupBy(s => s.Faculty);

        #endregion
    }
}
