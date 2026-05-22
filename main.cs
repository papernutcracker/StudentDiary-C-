using System;
using System.Collections.Generic;
using System.Linq;

namespace InteractiveDiarySystem
{
    public class Student : IEquatable<Student>
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string GroupName { get; set; }

        public Student(int id, string fullName, string groupName)
        {
            Id = id;
            FullName = fullName;
            GroupName = groupName;
        }

        public bool Equals(Student? other)
        {
            if (other == null) return false;
            return Id == other.Id;
        }

        public override bool Equals(object? obj) => Equals(obj as Student);
        public override int GetHashCode() => Id.GetHashCode();
    }

    public class CourseProgress
    {
        public string CourseName { get; set; }
        public double CurrentScore { get; set; }
        public string CurrentTopic { get; set; }

        public CourseProgress(string courseName, double currentScore, string currentTopic)
        {
            CourseName = courseName;
            CurrentScore = currentScore;
            CurrentTopic = currentTopic;
        }
    }

    public class DiarySystem
    {
        private Dictionary<Student, List<CourseProgress>> _studentRecords;

        public DiarySystem()
        {
            _studentRecords = new Dictionary<Student, List<CourseProgress>>();
        }

        private void ShowMessage(string message, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        private int ReadValidInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int result))
                    return result;

                ShowMessage("[Error] Invalid format. Please enter a valid whole number.", ConsoleColor.Red);
            }
        }

        private double ReadValidDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (double.TryParse(Console.ReadLine(), out double result))
                    return result;

                ShowMessage("[Error] Invalid format. Please enter a valid number.", ConsoleColor.Red);
            }
        }

        private string ReadValidString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                    return input;

                ShowMessage("[Error] Input cannot be empty. Please try again.", ConsoleColor.Red);
            }
        }

        public void AddStudentInteractive()
        {
            int id = ReadValidInt("Enter Student ID: ");
            string name = ReadValidString("Enter Full Name: ");
            string group = ReadValidString("Enter Group Name: ");

            Student newStudent = new Student(id, name, group);

            if (!_studentRecords.ContainsKey(newStudent))
            {
                _studentRecords[newStudent] = new List<CourseProgress>();
                ShowMessage($"\n[Success] Student '{name}' added to the system.", ConsoleColor.Green);
            }
            else
            {
                var existingStudent = _studentRecords.Keys.First(s => s.Id == id);
                existingStudent.FullName = name;
                existingStudent.GroupName = group;
                ShowMessage($"\n[Success] Student ID {id} updated.", ConsoleColor.Green);
            }
        }

        public void UpdateProgressInteractive()
        {
            int id = ReadValidInt("Enter Student ID: ");

            var student = _studentRecords.Keys.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                ShowMessage($"[Error] Student with ID {id} not found.", ConsoleColor.Red);
                return;
            }

            string courseName = ReadValidString("Enter Course Name: ");
            double score = ReadValidDouble("Enter Current Score: ");
            string topic = ReadValidString("Enter Current Topic: ");

            var courses = _studentRecords[student];
            var existingCourse = courses.FirstOrDefault(c => c.CourseName.Equals(courseName, StringComparison.OrdinalIgnoreCase));

            if (existingCourse != null)
            {
                existingCourse.CurrentScore = score;
                existingCourse.CurrentTopic = topic;
                ShowMessage($"\n[Success] Course '{courseName}' updated for '{student.FullName}'.", ConsoleColor.Green);
            }
            else
            {
                courses.Add(new CourseProgress(courseName, score, topic));
                ShowMessage($"\n[Success] Course '{courseName}' added to '{student.FullName}' diary.", ConsoleColor.Green);
            }
        }

        // --- ОНОВЛЕНИЙ МЕТОД ДЛЯ ПЕРЕГЛЯДУ ВСІХ ЩОДЕННИКІВ ---
        public void ViewAllDiaries()
        {
            if (_studentRecords.Count == 0)
            {
                ShowMessage("No students in the system yet.", ConsoleColor.Yellow);
                return;
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n================ ALL DIARIES ================");
            Console.ResetColor();

            // Проходимося циклом по всіх записах у словнику
            foreach (var record in _studentRecords)
            {
                Student student = record.Key;
                List<CourseProgress> courses = record.Value;

                Console.WriteLine($"\nStudent: {student.FullName} [ID: {student.Id}] | Group: {student.GroupName}");
                Console.WriteLine("---------------------------------------");

                if (courses.Count == 0)
                {
                    Console.WriteLine("  > No courses or grades recorded yet.");
                }
                else
                {
                    foreach (var course in courses)
                    {
                        Console.WriteLine($"  > Course: {course.CourseName,-20} | Score: {course.CurrentScore,5} | Topic: {course.CurrentTopic}");
                    }
                }
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n=============================================\n");
            Console.ResetColor();
        }

        public void ShowRankingReport()
        {
            if (_studentRecords.Count == 0)
            {
                ShowMessage("No students in the system yet.", ConsoleColor.Yellow);
                return;
            }

            var sortedStudents = _studentRecords
                .Select(kvp => new KeyValuePair<Student, double>(
                    kvp.Key,
                    kvp.Value.Count > 0 ? kvp.Value.Average(c => c.CurrentScore) : 0))
                .OrderByDescending(x => x.Value)
                .ToList();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n=== OVERALL PERFORMANCE RANKING ===");
            Console.ResetColor();

            int rank = 1;
            foreach (var entry in sortedStudents)
            {
                Console.WriteLine($"{rank}. {entry.Key.FullName,-20} | Group: {entry.Key.GroupName,-10} | Avg Score: {entry.Value:F2}");
                rank++;
            }

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("===================================\n");
            Console.ResetColor();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            DiarySystem system = new DiarySystem();

            // Оновлено назву 3-го пункту меню
            string[] menuOptions = {
                "Add / Update Student",
                "Add / Update Course Grade",
                "View All Diaries",
                "View Performance Rankings",
                "Exit"
            };

            int selectedIndex = 0;
            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("--- INTERACTIVE STUDENT DIARY ---\n");
                Console.ResetColor();
                Console.WriteLine("Use Up/Down arrows to navigate and Enter to select:\n");

                for (int i = 0; i < menuOptions.Length; i++)
                {
                    if (i == selectedIndex)
                    {
                        Console.BackgroundColor = ConsoleColor.DarkCyan;
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($" > {menuOptions[i]} ");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"   {menuOptions[i]} ");
                    }
                }

                ConsoleKeyInfo keyInfo = Console.ReadKey(true);

                if (keyInfo.Key == ConsoleKey.UpArrow)
                {
                    selectedIndex--;
                    if (selectedIndex < 0) selectedIndex = menuOptions.Length - 1;
                }
                else if (keyInfo.Key == ConsoleKey.DownArrow)
                {
                    selectedIndex++;
                    if (selectedIndex >= menuOptions.Length) selectedIndex = 0;
                }
                else if (keyInfo.Key == ConsoleKey.Enter)
                {
                    Console.Clear();

                    switch (selectedIndex)
                    {
                        case 0:
                            Console.WriteLine("--- ADD / UPDATE STUDENT ---\n");
                            system.AddStudentInteractive();
                            break;
                        case 1:
                            Console.WriteLine("--- ADD / UPDATE COURSE GRADE ---\n");
                            system.UpdateProgressInteractive();
                            break;
                        case 2:
                            // Виклик нового методу
                            system.ViewAllDiaries();
                            break;
                        case 3:
                            system.ShowRankingReport();
                            break;
                        case 4:
                            isRunning = false;
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("Exiting program. Goodbye!");
                            Console.ResetColor();
                            return;
                    }

                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine("\nPress any key to return to the menu...");
                    Console.ResetColor();
                    Console.ReadKey(true);
                }
            }
        }
    }
}
