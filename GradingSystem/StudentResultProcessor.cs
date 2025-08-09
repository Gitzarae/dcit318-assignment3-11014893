using System;
using System.Collections.Generic;
using System.IO;

namespace GradingSystem
{
    public class StudentResultProcessor
    {
        public List<Student> ReadStudentsFromFile(string inputFilePath)
        {
            var students = new List<Student>();

            using (var reader = new StreamReader(inputFilePath))
            {
                string? line;
                int lineNumber = 0;

                while ((line = reader.ReadLine()) != null)
                {
                    lineNumber++;

                    var parts = line.Split(',');

                    if (parts.Length != 3)
                        throw new MissingFieldException($"Line {lineNumber}: Missing required fields.");

                    string idStr = parts[0].Trim();
                    string name = parts[1].Trim();
                    string scoreStr = parts[2].Trim();

                    if (string.IsNullOrWhiteSpace(idStr) || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(scoreStr))
                        throw new MissingFieldException($"Line {lineNumber}: One or more fields are empty.");

                    if (!int.TryParse(idStr, out int id))
                        throw new FormatException($"Line {lineNumber}: Invalid ID format.");

                    if (!int.TryParse(scoreStr, out int score))
                        throw new InvalidScoreFormatException($"Line {lineNumber}: Score '{scoreStr}' is not a valid integer.");

                    students.Add(new Student(id, name, score));
                }
            }

            return students;
        }

        public void WriteReportToFile(List<Student> students, string outputFilePath)
        {
            using (var writer = new StreamWriter(outputFilePath))
            {
                foreach (var student in students)
                {
                    writer.WriteLine($"{student.FullName} (ID: {student.Id}): Score = {student.Score}, Grade = {student.GetGrade()}");
                }
            }
        }
    }
}
