using OnlineCourseEnrollmentSystem.Enums;
using OnlineCourseEnrollmentSystem.Models;

namespace OnlineCourseEnrollmentSystem
{
    public sealed class VideoCourse : Course
    {
        private double _durationHours;

        public double DurationHours
        {
            get => _durationHours;
            set
            {
            }
        }

        public VideoCourse(string name, string instructor, Level level, double durationHours)
            : base(name, instructor, level)
        {
        }

        public override string Describe()
        {
            return "";
        }
    }
}