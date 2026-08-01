using System;
using System.Linq;

namespace StudentManagementSystem
{
    class Program
    {
        // პროგრამის მუშაობის განმავლობაში ვიყენებთ ერთ repository ობიექტს.
        private static readonly StudentRepository repo = new StudentRepository();

        static void Main(string[] args)
        {
            
            // მენიუს გამოჩენამდე ვტვირთავთ ადრე შენახულ მონაცემებს.
            repo.Load();

            bool running = true;
            while (running)
            {
                DisplayMenu();
                Console.Write("Select an option: ");
                string choice = Console.ReadLine();

                Console.Clear();
                // შეცდომის შემთხვევაში პროგრამა არ უნდა დაიხუროს.
                try
                {
                    switch (choice)
                    {
                        case "1": AddStudentUI(); break;
                        case "2": UpdateStudentUI(); break;
                        case "3": DeleteStudentUI(); break;
                        case "4": SearchStudentUI(); break;
                        case "5": ShowAllStudentsUI(); break;
                        case "6": FilterStudentsUI(); break;
                        case "7": SortStudentsUI(); break;
                        case "8": repo.Save(); break;
                        case "9": repo.Load(); break;
                        case "0":
                            repo.Save();
                            running = false;
                            Console.WriteLine("Exiting program. Goodbye!");
                            break;
                        default:
                            Console.WriteLine("Invalid menu option.");
                            break;
                    }
                }
                catch (StudentNotFoundException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"[Error]: {ex.Message}");
                    Console.ResetColor();
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"[Unexpected Error]: {ex.Message}");
                    Console.ResetColor();
                }
                finally
                {
                    if (running)
                    {
                        Console.WriteLine("\nPress Enter to return to the menu...");
                        Console.ReadLine();
                        Console.Clear();
                    }
                }
            }
        }

        private static void DisplayMenu()
        {
            Console.WriteLine("=================================");
            Console.WriteLine("    STUDENT MANAGEMENT SYSTEM    ");
            Console.WriteLine("=================================");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. Update Student");
            Console.WriteLine("3. Delete Student");
            Console.WriteLine("4. Search Student");
            Console.WriteLine("5. Show All Students");
            Console.WriteLine("6. Filter & Analyze Students");
            Console.WriteLine("7. Sort Students");
            Console.WriteLine("8. Save");
            Console.WriteLine("9. Load");
            Console.WriteLine("0. Exit");

        }

        private static void AddStudentUI()
        {
            var student = ReadStudentInput();
            if (student != null)
            {
                repo.AddStudent(student);
            }
        }

        private static void UpdateStudentUI()
        {
            Console.Write("Enter ID of Student to Update: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                
                // ჯერ ვამოწმებთ, არსებობს თუ არა სტუდენტი.
                repo.GetStudent(id);

                Console.WriteLine("Enter updated details:");
                var student = ReadStudentInput(id);
                if (student != null)
                {
                    repo.UpdateStudent(student);
                    Console.WriteLine("Student updated successfully.");
                }
            }
        }

        private static void DeleteStudentUI()
        {
            Console.Write("Enter ID of Student to Delete: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                repo.DeleteStudent(id);
                Console.WriteLine("Student deleted successfully.");
            }
        }

        private static void SearchStudentUI()
        {
            Console.Write("Enter search term (First name or Last name): ");
            string query = Console.ReadLine();
            var results = repo.Search(query);

            PrintStudentList(results);
        }

        private static void ShowAllStudentsUI()
        {
            PrintStudentList(repo.GetAllStudents());
        }


        private static void FilterStudentsUI()
        {
            Console.WriteLine("Filter Options:");
            Console.WriteLine("1. IT Faculty Only");
            Console.WriteLine("2. Average Score > 90");
            Console.WriteLine("3. Adult Students (Age >= 18)");
            Console.WriteLine("4. Overall Average Score");
            Console.WriteLine("5. Highest Score Student");
            Console.WriteLine("6. Group By Faculty");
            Console.Write("Choice: ");

            switch (Console.ReadLine())
            {
                case "1":
                    PrintStudentList(repo.FilterByFaculty(Faculty.IT));
                    break;
                case "2":
                    PrintStudentList(repo.FilterHighPerformers());
                    break;
                case "3":
                    PrintStudentList(repo.FilterAdults());
                    break;
                case "4":
                    Console.WriteLine($"System Average Score: {repo.GetAverageScore():F2}");
                    break;
                case "5":
                    var top = repo.GetTopStudent();
                    if (top != null) PrintStudentDetails(top);
                    else Console.WriteLine("No students found.");
                    break;
                case "6":
                    foreach (var group in repo.GroupByFaculty())
                    {
                        Console.WriteLine($"\n--- Faculty: {group.Key} ---");
                        PrintStudentList(group);
                    }
                    break;
            }
        }

        private static void SortStudentsUI()
        {
            Console.WriteLine("1. Sort by Age (Ascending)");
            Console.WriteLine("2. Sort by Average Score (Descending)");
            Console.Write("Choice: ");

            switch (Console.ReadLine())
            {
                case "1":
                    PrintStudentList(repo.SortByAge());
                    break;
                case "2":
                    PrintStudentList(repo.SortByScoreDescending());
                    break;
            }
        }


        // განახლების დროს fixedId გადმოდის გარედან, რათა სტუდენტის ID არ შეიცვალოს.
        private static Student ReadStudentInput(int? fixedId = null)
        {
            int id = fixedId ?? 0;
            if (!fixedId.HasValue)
            {
                Console.Write("ID: ");
                int.TryParse(Console.ReadLine(), out id);
            }

            Console.Write("First Name: ");
            string firstName = Console.ReadLine();

            Console.Write("Last Name: ");
            string lastName = Console.ReadLine();

            Console.Write("Age: ");
            int.TryParse(Console.ReadLine(), out int age);

            
            Faculty faculty = Faculty.IT;
            bool validFaculty = false;

            // ვკითხულობთ თავიდან, სანამ ფაკულტეტის სწორ მნიშვნელობას არ შეიყვანს.
            while (!validFaculty)
            {
                try
                {
                    Console.WriteLine("\nFaculties: 0: IT, 1: Business, 2: Law, 3: Medicine, 4: Arts");
                    Console.Write("Select Faculty (0-4): ");
                    string input = Console.ReadLine();

                    
                    if (!int.TryParse(input, out int facultyIndex))
                    {
                        throw new InvalidFacultyException("Input must be a valid number!");
                    }

                   
                    if (!Enum.IsDefined(typeof(Faculty), facultyIndex))
                    {
                        throw new InvalidFacultyException($"'{facultyIndex}' is out of bounds! Please choose a number between 0 and 4.");
                    }

                 
                    faculty = (Faculty)facultyIndex;
                    validFaculty = true;
                }
                catch (InvalidFacultyException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"[NOTIFICATION Error]: {ex.Message}");
                    Console.ResetColor();
                }
            }

            Console.Write("Average Score: ");
            double.TryParse(Console.ReadLine(), out double score);

            var student = new Student(id, firstName, lastName, age, faculty, score);

            
            // ვალიდაციის ყველა წესი ერთ ადგილზე, StudentValidator-ში რჩება.
            if (!StudentValidator.Validate(student, out string errorMsg))
            {
                Console.WriteLine($"\n[Validation Error]: {errorMsg}");
                return null;
            }

            return student;
        }

        // სტუდენტების ნებისმიერი სია ერთიანი ცხრილის ფორმატით იბეჭდება.
        private static void PrintStudentList(System.Collections.Generic.IEnumerable<Student> students)
        {
            if (!students.Any())
            {
                Console.WriteLine("No records found.");
                return;
            }

            Console.WriteLine($"\n{"ID",-5} | {"Full Name",-20} | {"Age",-5} | {"Faculty",-10} | {"Avg Score",-10}");
            Console.WriteLine(new string('-', 60));
            foreach (var s in students)
            {
                Console.WriteLine($"{s.Id,-5} | {s.GetFullName(),-20} | {s.Age,-5} | {s.Faculty,-10} | {s.AverageScore,-10:F2}");
            }
        }

        private static void PrintStudentDetails(Student s)
        {
            Console.WriteLine($"ID: {s.Id} | Name: {s.GetFullName()} | Age: {s.Age} | Faculty: {s.Faculty} | Score: {s.AverageScore}");
        }
    }
}
