using System;
using System.Collections.Generic;
using System.Text;

namespace Orichi_Cau2
{
    public class Score
    {
        public int Math { get; set; }
        public int Physic { get; set; }
        public int Chemistry { get; set; }

        // Tính điểm trung bình
        public double Average => (Math + Physic + Chemistry) / 3.0;
    }
}
