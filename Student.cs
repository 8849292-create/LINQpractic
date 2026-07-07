using System;
using System.Collections.Generic;
using System.Linq;

namespace LINQpractic
{
    public class Student
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
        public string Universytet { get; set; }

        public Student(string firstname, string lastname,int age, string universytet) 
        {
            FirstName = firstname;
            LastName = lastname;
            Age = age;
            Universytet = universytet;
        }
        public override string ToString()
        {
            return$"\n - {FirstName} {LastName} {Universytet}, {Age} лет";
        }
        public static void PrintStudent(IEnumerable<Student> students)
        {
            if(!students.Any())
            {
                return;
            }
            foreach(var st in students)
            {
                Console.WriteLine(st);
            }
        }
       
    }
}
