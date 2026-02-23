using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

class Student
{
    public int studentID;
    public string name;
    public string course;
    public double grade;

   
    public Student(int studentID, string name, string course, double grade)
    {
        this.studentID = studentID;
        this.name = name;
        this.course = course;
        this.grade = grade;
    }
}

class Program
{
    static void Main(string[] args)
    {
        string filePath = "students.txt";


        List<Student> students = new List<Student>()
        {
            new Student(101, "Daphnie", "BSIT", 89),
            new Student(102, "Lily", "BSCS", 92),
            new Student(103, "Jane", "BSIT", 75),
            new Student(104, "David", "BSCS", 85),
            new Student(105, "Yuna", "BSIT", 90)
        };

        
        using (StreamWriter writer = new StreamWriter(filePath))
        {
            foreach (var student in students)
            {
                writer.WriteLine($"{student.studentID},{student.name},{student.course},{student.grade}");
            }
        }

        Console.WriteLine("students.txt file created successfully!\n");

      
        var lines = File.ReadAllLines(filePath);

        List<Student> studentList = lines
            .Select(line =>
            {
                var data = line.Split(',');
                return new Student(
                    int.Parse(data[0]),
                    data[1],
                    data[2],
                    double.Parse(data[3])
                );
            }).ToList();

        
        Console.WriteLine("Students with Grade > 85");
        var highGrades = studentList
            .Where(s => s.grade > 85);

        foreach (var s in highGrades)
        {
            Console.WriteLine($"{s.name} - {s.grade}");
        }

        
        Console.WriteLine("\nSorted by Grade (Descending)");
        var sortedGrades = studentList
            .OrderByDescending(s => s.grade);

        foreach (var s in sortedGrades)
        {
            Console.WriteLine($"{s.name} - {s.grade}");
        }

        
        Console.WriteLine("\nStudent Names:");
        var namesOnly = studentList
            .Select(s => s.name);

        foreach (var name in namesOnly)
        {
            Console.WriteLine(name);
        }

       
        var average = studentList
            .Average(s => s.grade);

        Console.WriteLine($"\nAverage Grade: {average:F2}");
    }
}

