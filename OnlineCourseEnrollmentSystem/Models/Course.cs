using OnlineCourseEnrollmentSystem.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineCourseEnrollmentSystem.Models
{
    public abstract class Course
    {
        private string _name;
        private string _instructor;

        public string Name
        {
            get => _name;
            protected set
            {
            }
        }

        public string Instructor
        {
            get => _instructor;
            protected set
            {
            }
        }

        public Level Level { get; protected set; }

        protected Course(string name, string instructor, Level level)
        {
        }

        public virtual string Describe()
        {
            return "";
        }

        public override string ToString() => Describe();
    }
}