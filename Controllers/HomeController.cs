using Microsoft.AspNetCore.Mvc;
using PRELIM_A2_BSIT31A1_JohnAndrei_Guillena.Models;
using System;
using System.Collections.Generic;

namespace PRELIM_A2_BSIT31A1_JohnAndrei_Guillena.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            // Task 1: Variables & Data Types
            string studentName = "John Andrei Guillena";
            int score = 87;
            bool isPassed = (score >= 75);
            DateTime examDate = DateTime.Now;
            decimal tuitionFee = 15500.75m;

            ViewBag.StudentName = studentName;
            ViewBag.Score = score;
            ViewBag.IsPassed = isPassed;
            ViewBag.ExamDate = examDate;
            ViewBag.TuitionFee = tuitionFee;

            // Task 2: Operators & Control Structures
            string grade;
            if (score >= 90)
                grade = "A";
            else if (score >= 80)
                grade = "B";
            else if (score >= 75)
                grade = "C";
            else
                grade = "F";

            ViewBag.Grade = grade;
            ViewBag.Message = isPassed ? "Congratulations, you passed!" : "Better luck next time.";

            // Task 3: Loops & Collections
            string[] courses = { "Web Systems", "OOP", "DBMS", "UI/UX", "Networking" };
            string allCourses = string.Join(", ", courses);
            int courseCount = courses.Length;

            ViewBag.AllCourses = allCourses;
            ViewBag.CourseCount = courseCount;

            // Task 4: Methods
            ViewBag.NetFee = ComputeNetFee(tuitionFee, 10);

            // Task 5 & 6: Objects and Lists
            Student student = new Student { Name = "John Andrei Guillena", Age = 21, Course = "BSIT" };
            ViewBag.Student = student;

            List<Student> studentList = new List<Student>
            {
                new Student { Name = "Anna Reyes", Age = 20, Course = "BSIT" },
                new Student { Name = "Mark Santos", Age = 22, Course = "BSCS" },
                new Student { Name = "Liza Cruz", Age = 19, Course = "BSIS" }
            };
            ViewBag.Students = studentList;

            return View();
        }

        private decimal ComputeNetFee(decimal tuition, decimal discountPercent)
        {
            return tuition - (tuition * discountPercent / 100);
        }

        public IActionResult AboutMe()
        {
            return View();
        }
    }
}
