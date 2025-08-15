using System;
using System.Collections.Generic;
using System.Linq;

public class Student
{
    public string Name { get; set; }
    public List<double> Quizzes { get; set; }
    public List<double> Exams { get; set; }
    public List<double> Projects { get; set; }
    private double quizWeight;
    private double examWeight;
    private double projectWeight;

    public Student(string name, List<double> quizzes, List<double> exams, List<double> projects, double quizWeight, double examWeight, double projectWeight)
    {
        Name = name;
        Quizzes = quizzes;
        Exams = exams;
        Projects = projects;
        this.quizWeight = quizWeight;
        this.examWeight = examWeight;
        this.projectWeight = projectWeight;
    }

    public double FinalGrade()
    {
        double quizAverage = Quizzes.Count > 0 ? Quizzes.Average() : 0;
        double examAverage = Exams.Count > 0 ? Exams.Average() : 0;
        double projectAverage = Projects.Count > 0 ? Projects.Average() : 0;

        return (quizAverage * quizWeight / 100) + (examAverage * examWeight / 100) + (projectAverage * projectWeight / 100);
    }

    public string LetterGrade()
    {
        double finalGrade = FinalGrade();
        if (finalGrade >= 90) return "A";
        if (finalGrade >= 80) return "B";
        if (finalGrade >= 70) return "C";
        if (finalGrade >= 60) return "D";
        return "F";
    }

    public string GetRemark()
    {
        switch (LetterGrade())
        {
            case "A": return "Excellent!";
            case "B": return "Good job!";
            case "C": return "Needs improvement.";
            case "D": return "Barely passing.";
            case "F": return "Failing.";
            default: return "No remark.";
        }
    }
}

public class GradeLedger
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Welcome to the Student Grade Ledger!");

        Console.Write("Enter the number of students: ");
        int numStudents = int.Parse(Console.ReadLine());

        Console.Write("Enter the weight for Quizzes (%): ");
        double quizWeight = double.Parse(Console.ReadLine());

        Console.Write("Enter the weight for Exams (%): ");
        double examWeight = double.Parse(Console.ReadLine());

        Console.Write("Enter the weight for Projects (%): ");
        double projectWeight = double.Parse(Console.ReadLine());

        List<Student> students = new List<Student>();

        for (int i = 0; i < numStudents; i++)
        {
            Console.WriteLine($"\nStudent #{i + 1}:");
            Console.Write("Enter student name: ");
            string name = Console.ReadLine();

            Console.Write("Enter quiz scores (comma-separated): ");
            List<double> quizScores = GetValidScores(Console.ReadLine());

            Console.Write("Enter exam scores (comma-separated): ");
            List<double> examScores = GetValidScores(Console.ReadLine());

            Console.Write("Enter project scores (comma-separated): ");
            List<double> projectScores = GetValidScores(Console.ReadLine());

            Student student = new Student(name, quizScores, examScores, projectScores, quizWeight, examWeight, projectWeight);
            students.Add(student);
        }

        // Calculate final grades and sort
        var sortedStudents = students.OrderByDescending(s => s.FinalGrade()).ToList();

        Console.WriteLine("\n--- Top 3 Students ---");
        for (int i = 0; i < Math.Min(3, sortedStudents.Count); i++)
        {
            Console.WriteLine($"{i + 1}. {sortedStudents[i].Name} - Final Grade: {sortedStudents[i].FinalGrade():F2} - Letter Grade: {sortedStudents[i].LetterGrade()} - Remark: {sortedStudents[i].GetRemark()}");
        }

        Console.WriteLine("\n--- Students Below Passing Threshold (60) ---");
        var failingStudents = students.Where(s => s.FinalGrade() < 60).ToList();
        if (failingStudents.Count == 0)
        {
            Console.WriteLine("No students are failing.");
        }
        else
        {
            foreach (var student in failingStudents)
            {
                Console.WriteLine($"{student.Name} - Final Grade: {student.FinalGrade():F2} - Letter Grade: {student.LetterGrade()} - Remark: {student.GetRemark()}");
            }
        }
    }

    static List<double> GetValidScores(string input)
    {
        List<double> scores = new List<double>();
        string[] scoreStrings = input.Split(',');

        foreach (string scoreString in scoreStrings)
        {
            double score;
            if (double.TryParse(scoreString.Trim(), out score))
            {
                if (score >= 0 && score <= 100)
                {
                    scores.Add(score);
                }
                else
                {
                    Console.WriteLine("Invalid score. Please enter a score between 0 and 100.");
                }
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a valid number.");
            }
        }
        return scores;
    }
}
