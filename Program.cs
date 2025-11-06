using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;

namespace Delegat_4_laba
{
    internal class Program
    {

        public interface IDisplayInfo
        {
            void ShowInfo();

        }
        public interface IStudents
        {
            int GetStudentCount();

        }
        public delegate void Handler(string className,string methodName);
            
        public class Student :IDisplayInfo
        {
            public string Name { get; set; }
            public bool Deleted { get; set; }
            public static Handler MethodHandlers;
            public void ShowInfo()
            {
                if (MethodHandlers != null)
                    MethodHandlers("Student", "ShowInfo"); 

                string status = Deleted==true ? "Отчислен" : "Учится";
                Console.WriteLine($"{Name}-{status}");
            }
        }

        public class Group:IDisplayInfo, IStudents
        {
            public string Name { get; set; }
            public List<Student> Students { get; set; } = new List<Student>();
            public static Handler MethodHandlers;
            public void ShowInfo()
            {
                MethodHandlers?.Invoke("Group", "ShowInfo");
                Console.WriteLine($"Группа: {Name}, Студентов: {Students.Count}");
            }
            public int GetStudentCount()

            {
                MethodHandlers?.Invoke("Group", "GetStudentCount");
                return Students.Count;
            }
        }
        public class Course :IDisplayInfo,IStudents
        {
            public int number { get; set; }
            public List<Group> Groups { get; set; } = new List<Group>();
            public static Handler MethodHandlers;
            public void ShowInfo()
            {
                MethodHandlers?.Invoke("Course", "ShowInfo");
                Console.WriteLine($"Курс {number}, Групп:{Groups.Count}");     
            }
            public int GetStudentCount()
            {
                MethodHandlers?.Invoke("Course", "GetStudentCount");
                return Groups.Sum(g => g.Students.Count);
            
            }
        }

        class Institute:IDisplayInfo, IStudents
        {
            public string Name { get; set; }
            public List<Course> Courses { get; set; } = new List<Course>();
            public static Handler MethodHandlers;

            public void ShowInfo()
            {
                MethodHandlers?.Invoke("Institute", "ShowInfo");
                Console.WriteLine($"Институт: {Name}, Курсов: {Courses.Count}");
            }
            public int GetStudentCount()
            {
                MethodHandlers?.Invoke("Institute", "GetStudentCount");
                return Courses.Sum(c => c.GetStudentCount());
            }
        }
        public class MethodLogger
        {
            public void LogMethodCall(string className, string methodName)
            { 
            
            Console.WriteLine($"Вызов {className}.{methodName}()");
            }

            public void CountMethodCall(string className, string methodName)
            { 
            
            Console.WriteLine($"Вызван метод {methodName} в классе {className}");
            }
        }

        static void Main(string[] args)
        {
            var logger= new MethodLogger();
            Student.MethodHandlers += logger.LogMethodCall;
            Student.MethodHandlers += logger.CountMethodCall;

            Group.MethodHandlers += logger.LogMethodCall;
            Group.MethodHandlers += logger.CountMethodCall;

            Course.MethodHandlers += logger.LogMethodCall;
            Course.MethodHandlers += logger.CountMethodCall;

            Institute.MethodHandlers += logger.LogMethodCall;
            Institute.MethodHandlers += logger.CountMethodCall;
            var student = new Student { Name = "Иван Иванов", Deleted = false };
            var group = new Group { Name = "П-101" };
            var course = new Course { number = 1 };
            var institute = new Institute { Name = "ИТ" };


            group.Students.Add(student);
            group.Students.Add(new Student { Name = "Петр Петров", Deleted = true });

            course.Groups.Add(group);

            institute.Courses.Add(course);
            Console.WriteLine("1. Тестируем Student:");
            student.ShowInfo();
            Console.WriteLine();

        
            Console.WriteLine("2. Тестируем Group:");
            group.ShowInfo();
            int groupCount = group.GetStudentCount();
            Console.WriteLine($"Результат GetStudentCount: {groupCount}");
            Console.WriteLine();

            Console.WriteLine("3. Тестируем Course:");
            course.ShowInfo();
            int courseCount = course.GetStudentCount();
            Console.WriteLine($"Результат GetStudentCount: {courseCount}");
            Console.WriteLine();

            
            Console.WriteLine("4. Тестируем Institute:");
            institute.ShowInfo();
            int instituteCount = institute.GetStudentCount();
            Console.WriteLine($"Результат GetStudentCount: {instituteCount}");

        
        }



    }
}
