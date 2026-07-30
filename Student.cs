using System;

namespace Assignments_4._2
{
    public class Student
    {
        public string StudentId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public double GPA { get; set; }

        public override string ToString()
        {
            return $"{StudentId} - {Name} - {GPA:F2}";
        }
    }
}
