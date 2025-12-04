using System;
using System.Collections.Generic;
using System.Text;

namespace Orichi_Cau2
{
    public class Student
    {
        public string Name { get; set; }
        public Score Score { get; set; }

        public Student(string name, Score score)
        {
            Name = name;
            Score = score;
        }
    }
}
