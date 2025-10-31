using OnlineCourseEnrollmentSystem.Enums;
using OnlineCourseEnrollmentSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OnlineCourseEnrollmentSystem
{
    public sealed class CourseCatalog
    {
        private readonly List<Course> _courses = new();

        public void Add(Course c)
        {
            if (c is null) throw new ArgumentNullException(nameof(c));
            _courses.Add(c);
        }

        public IEnumerable<Course> this[Level level]
        {
            get
            {
                return Enumerable.Empty<Course>();
            }
        }

        public void PrintByLevel(Level level)
        {
            Console.WriteLine($"=== {level} Courses ===");
            foreach (var c in this[level])
                Console.WriteLine(" - " + c.Describe());
        }
    }
}