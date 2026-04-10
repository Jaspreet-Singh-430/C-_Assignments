// See https://aka.ms/new-console-template for more information

using System.Xml;

Console.WriteLine("Output of Question 1");
Student st = new Student(1,"Ramesh",5,5,6);
st.displayStudentDetail();
Console.WriteLine();
Console.WriteLine("Output of Question 2");
ATMSystem atm = new ATMSystem();
atm.ATMSystemDetail();