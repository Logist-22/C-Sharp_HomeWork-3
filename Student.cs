using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork_3
{
    internal class Student
    {
        private string name;
        private ushort grade;
        private string course;
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public ushort Grade
        {
            get { return grade; }
            set { grade = value; }
        }
        public string Course
        {
            get { return course; }
            set { course = value; }
        }
        public Student()
        {
            name = "Нет данных";
            grade = 0;
            course = "Нет данных";
        }
        public Student(string Name) : this(Name, 0, "Нет данных")
        {
            name = Name;
        }
        public Student(string Name, ushort Grade) : this(Name, Grade, "Нет данных")
        {
            name = Name;
            grade = Grade;
        }
        public Student(string Name, ushort Grade, string Course)
        {
            name = Name;
            grade = Grade;
            course = Course;
        }
        public void PrintStudent()
        {
            Console.WriteLine($"Студент: {name}\nКурс: {grade}\nСпециальность: {course} ");
        }
    }
}
