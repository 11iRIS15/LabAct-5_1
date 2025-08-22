using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    public string Name { get; private set; }
    private List<double> quizScores;
    private List<double> examScores;
    private List<double> projectScores;

    public Student(string name, List<double> quizList, List<double> examList, List<double> projectList)
    {
        Name = name;
        quizScores = quizList;
        examScores = examList;
        projectScores = projectList;
    }

    public double FinalGrade()
    {
        double quizWeight = 0.3;
        double examWeight = 0.5;
        double projectWeight = 0.2;

        double quizAverage = quizScores.Average();
        double examAverage = examScores.Average();
        double projectAverage = projectScores.Average();

        return (quizAverage * quizWeight) + (examAverage * examWeight) + (projectAverage * projectWeight);
    }

    public string GetLetterGrade()
    {
        double finalGrade = FinalGrade();
        if (finalGrade >= 90) return "A";
        else if (finalGrade >= 80) return "B";
        else if (finalGrade >= 70) return "C";
        else if (finalGrade >= 60) return "D";
        else return "F";
    }
}

class Program
{
    static void Main(string[] args)
    {
        List<Student> students = new List<Student>();
        Console.Write("Enter the number of students: ");
        int numberOfStudents = int.Parse(Console.ReadLine());

        for (int i = 0; i < numberOfStudents; i++)
        {
            Console.Write($"Enter name for student {i + 1}: ");
            string name = Console.ReadLine();

            List<double> quizScores = GetScores("quizzes");
            List<double> examScores = GetScores("exams");
            List<double> projectScores = GetScores("projects");

            students.Add(new Student(name, quizScores, examScores, projectScores));
        }

        DisplayTopStudents(students);
        DisplayFailingStudents(students);
    }

    static List<double> GetScores(string type)
    {
        List<double> scores = new List<double>();
        Console.Write($"Enter the number of {type}: ");
        int count = int.Parse(Console.ReadLine());

        for (int i = 0; i < count; i++)
        {
            double score;
            while (true)
            {
                Console.Write($"Enter score {i + 1} for {type}: ");
                string input = Console.ReadLine();
                if (double.TryParse(input, out score) && score >= 0 && score <= 100)
                {
                    scores.Add(score);
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid score. Please enter a number between 0 and 100.");
                }
            }
        }
        return scores;
    }

    static void DisplayTopStudents(List<Student> students)
    {
        var topStudents = students.OrderByDescending(s => s.FinalGrade()).Take(3);
        Console.WriteLine("\nTop 3 Students:");
        foreach (var student in topStudents)
        {
            Console.WriteLine($"{student.Name}: {student.FinalGrade():F2} - {student.GetLetterGrade()}");
        }
    }

    static void DisplayFailingStudents(List<Student> students)
    {
        var failingStudents = students.Where(s => s.FinalGrade() < 60);
        Console.WriteLine("\nStudents Below Passing Threshold:");
        foreach (var student in failingStudents)
        {
            Console.WriteLine($"{student.Name}: {student.FinalGrade():F2} - {student.GetLetterGrade()}");
        }
    }
}
