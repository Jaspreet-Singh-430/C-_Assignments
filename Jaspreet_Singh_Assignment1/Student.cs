using System;
using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

    public class Student
    {
        private int rollNo;
        private string name;
        private int marks1;
        private int marks2;
        private int marks3;
        public Student(int rollNo,string name,int marks1,int marks2,int marks3)
        {
            this.rollNo = rollNo;
            this.name = name;
            this.marks1 = marks1;
            this.marks2 = marks2;
            this.marks3 = marks3;
        }
        public int totalMarks()
        {
            return marks1 + marks2 + marks3;
        }
        public float AverageMarks()
        {
            return (float)(marks1 + marks2 + marks3)/3;
        }
        public void displayStudentDetail()
        {
            Console.WriteLine($"Name: {name}");
            Console.WriteLine($"RollNo: {rollNo}");
            Console.WriteLine($"Total Marks: {totalMarks()}");
            Console.WriteLine($"Average: {AverageMarks()}");
        }
    }

