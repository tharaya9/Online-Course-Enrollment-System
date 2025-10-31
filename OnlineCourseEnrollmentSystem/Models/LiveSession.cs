using OnlineCourseEnrollmentSystem.Enums;
using OnlineCourseEnrollmentSystem.Models;
using System;

namespace OnlineCourseEnrollmentSystem
{
    public sealed class LiveSession : Course
    {
        private DateTime _schedule;

        public DateTime Schedule
        {
            get => _schedule;
            set
            {
            }
        }

        public LiveSession(string name, string instructor, Level level, DateTime schedule)
            : base(name, instructor, level)
        {
        }

        public override string Describe()
        {
            return "";
        }
    }
}