using System;
using System.Collections.Generic;
using System.IO;

namespace GradingSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            string inputFilePath = "students.txt";      // Input file
            string outputFilePath = "report.txt";       // Output file

            var processor = new StudentResultProcessor();

            try
            {
                List<Student> students = processor.ReadStudentsFromFile(inputFilePath);
                processor.WriteReportToFile(students, outputFilePath);

                Console.WriteLine("Report generated successfully:");
                Console.WriteLine(File.ReadAllText(outputFilePath));
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine($"Error: The file '{inputFilePath}' was not found.");
            }
            catch (InvalidScoreFormatException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            catch (MissingFieldException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }
        }
    }
}
