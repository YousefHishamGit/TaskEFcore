using TaskEFcore.AppDbContext;
using TaskEFcore.Models;

namespace TaskEFcore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MyDbcontext context = new MyDbcontext();
            #region Q1
            //Student student = new Student() {
            // FName = "Ahmed",
            // LName = "Ali",
            //    Age = 22,
            //    Address = "Cairo",
            //    deptId = 1


            //};
            //context.Students.Add(student);
            //context.SaveChanges();
            //Console.WriteLine("Student added successfully");
            #endregion
            #region Q2
            //Department d = new Department()
            //{
            //    Name = "HR",

            //    HiringDate = DateTime.Now
            //};
            //context.Departments.Add(d);
            //context.SaveChanges();
            #endregion
            #region Q3
            Instructor ins = new Instructor()
            {
                Name = "TestIns",
                Salary = 5000,
                hourRate = 200,
                

            };
            context.Instructors.Add(ins);
            context.SaveChanges();
            #endregion
            #region Q4
            //Topic topic = new Topic()
            //{
            //    Name = "testTopic"
            //};
            //context.Topics.Add(topic);
            //context.SaveChanges();

            #endregion
            #region Q5 
            //Course cr = new Course()
            //{
            //    Name = "TestCourse",
            //    TopicId = 1,
            //    Duration = 6,
            //    Description = "TestDescription",

            //};
            #endregion
            #region Q6
            //var data = context.Students.Select(s => new
            //{
            //    name = s.FName + s.LName,
            //    Age = s.Age
            //});
            //foreach (var item in data)
            //{
            //    Console.WriteLine($"Name: {item.name} - Age: {item.Age}");
            //}
            #endregion
            #region Q7

            //var data = context.Courses.Select(c => new
            //{
            //    courseName = c.Name,
            //    topicName = c.Topic.Name
            //});
            #endregion
            #region Q8
            Student s = new Student()
            {

                FName = "TestStd",
                LName = "TestStd",
                Age = 20,
                Address = "TestAddress",
                deptId = 1
            };
            Course c = new Course()
            {
                Name = "TestCourse01",


            };
            stdTakeCourse sc= new stdTakeCourse() {
                StudentId = s.Id,
                CourseId = c.Id,

            };
            context.stdTakeCourses.Add(sc);
            context.SaveChanges();


            #endregion
            #region Q9
            
            var data = context.stdTakeCourses.Average(s => s.grade);
            Console.WriteLine($"Average Grade: {data}");

            #endregion
            #region Q10
            //assign  instructor to course
          crTeachIns crTeachIns = new crTeachIns()
          {
              CourseId = 1,
              InstructorId = 1
          };
            context.crTeachIns.Add(crTeachIns);
            context.SaveChanges();


            #endregion
            #region  Q11
            var data02= context.crTeachIns.FirstOrDefault(c => c.CourseId == 1);
            data02.Evaluation = 70;
            context.SaveChanges();

            #endregion


        }
    }
}
