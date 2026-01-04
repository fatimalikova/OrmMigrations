using ORM.Data;
using ORM.Models;

namespace ORM
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AppDbContext context = new AppDbContext();
            //var students = context.Students.ToList();
            //foreach (var student in students)
            //{
            //    Console.WriteLine($"Id: {student.Id}, Name: {student.Name}, Description: {student.Description}, Age: {student.Age}");
            //}

            ////insert
            //Student newStudent = new Student
            //{
            //    Name = "John Doe",
            //    Description = "A new student",
            //    Age = 20
            //};
            //context.Students.Add(newStudent);
            //context.SaveChanges();
            ////bulk insert
            //List<Student> newStudents = new List<Student>
            //{
            //    new Student { Name = "Alice", Description = "Student Alice", Age = 22 },
            //    new Student { Name = "Bob", Description = "Student Bob", Age = 23 },
            //    new Student { Name = "Charlie", Description = "Student Charlie", Age = 21 }
            //};
            //context.Students.AddRange(newStudents);
            //context.SaveChanges();

            ////remove
            //var studentToRemove = context.Students.FirstOrDefault(s => s.Name == "John Doe");
            //if (studentToRemove != null)
            //{
            //    context.Students.Remove(studentToRemove);
            //    context.SaveChanges();
            //}
            //else
            //{
            //    Console.WriteLine("Student not found for removal.");
            //}

            //update
            //var studentToUpdate = context.Students.FirstOrDefault(s => s.Name == "Alice");
            //if (studentToUpdate != null)
            //{
            //    studentToUpdate.Description = "Updated Description for Alice";
            //    context.SaveChanges();
            //}
            //else
            //{
            //    Console.WriteLine("Student not found for update.");
            //}

            //var studentToUpdate = context.Students.FirstOrDefault(s => s.Id == 5);
            //if (studentToUpdate != null)
            //{
            //    studentToUpdate.Name = "Fatima";
            //    context.SaveChanges();
            //}
            //else
            //{
            //    Console.WriteLine("Student not found for update.");
            //}

            //var query = from s in context.Students
            //            where s.Age > 21
            //            select s;

            //var students = context.Students.Find(2);
            //if (students != null)
            //{
            //    Console.WriteLine($"Id: {students.Id}, Name: {students.Name}, Description: {students.Description}, Age: {students.Age}");
            //}
            //else
            //{
            //    Console.WriteLine("Student not found.");

            //}



            var students = context.Students.ToList();
            foreach (var student in students)
            {
                Console.WriteLine($"Id: {student.Id}, Name: {student.Name}, Description: {student.Description}, Age: {student.Age}");

            }
        }
    }
}
