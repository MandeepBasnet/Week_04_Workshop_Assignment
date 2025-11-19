using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week_04_Workshop;

//Task 1: Create a Student class with instance fields name, age, and course.
internal class Student
{
    // Instance fields
    public string name;
    public int age;
    public string course;

    // Static field
    public static string collegeName = "Itahari International College";
    public void DisplayInfo()
    {
        Console.WriteLine("Student Details:");
        Console.WriteLine("Name   : " + name);
        Console.WriteLine("Age    : " + age);
        Console.WriteLine("Course : " + course);
    }
};

