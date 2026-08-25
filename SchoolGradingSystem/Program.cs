using System;
using System.Collections.Generic;
using System.IO;

namespace SchoolGradingSystem
{
    public class Student {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty; // Fixed warning
        public int Score { get; set; }
        public string GetGrade() {
            if (Score >= 80) return "A";
            if (Score >= 70) return "B";
            if (Score >= 60) return "C";
            if (Score >= 50) return "D";
            return "F";
        }
    }

    public class InvalidScoreFormatException : Exception { public InvalidScoreFormatException(string msg) : base(msg) {} }
    public class MissingFieldException : Exception { public MissingFieldException(string msg) : base(msg) {} }

    public class StudentResultProcessor {
        public List<Student> ReadStudentsFromFile(string inputFilePath) {
            var students = new List<Student>();
            using (var reader = new StreamReader(inputFilePath)) {
                string? line; // Fixed warning
                while ((line = reader.ReadLine()) != null) {
                    var parts = line.Split(',');
                    if (parts.Length < 3) throw new MissingFieldException($"Incomplete data: {line}");
                    
                    if (!int.TryParse(parts[2].Trim(), out int score)) 
                        throw new InvalidScoreFormatException($"Invalid score format: {parts[2]}");

                    students.Add(new Student { 
                        Id = int.Parse(parts[0].Trim()), 
                        FullName = parts[1].Trim(), 
                        Score = score 
                    });
                }
            }
            return students;
        }

        public void WriteReportToFile(List<Student> students, string outputFilePath) {
            using (var writer = new StreamWriter(outputFilePath)) {
                foreach (var s in students) {
                    writer.WriteLine($"{s.FullName} (ID: {s.Id}): Score = {s.Score}, Grade = {s.GetGrade()}");
                }
            }
        }
    }

    class Program {
        static void Main() {
            // Using Ghanaian names for the dummy data. The 3rd line is intentionally missing the score to trigger the exception.
            File.WriteAllText("input.txt", "101, Kofi Asante, 84\n102, Esi Boateng, 45\n103, Yaw Osei"); 

            var processor = new StudentResultProcessor();
            try {
                var students = processor.ReadStudentsFromFile("input.txt");
                processor.WriteReportToFile(students, "output.txt");
                Console.WriteLine("Report generated successfully.");
            }
            catch (FileNotFoundException) { Console.WriteLine("Error: Input file not found."); }
            catch (MissingFieldException ex) { Console.WriteLine($"Error: {ex.Message}"); }
            catch (InvalidScoreFormatException ex) { Console.WriteLine($"Error: {ex.Message}"); }
            catch (Exception ex) { Console.WriteLine($"Unexpected error: {ex.Message}"); }
        }
    }
}