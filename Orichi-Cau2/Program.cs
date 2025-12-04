using Orichi_Cau2;

public class Program
{
    private static void BubbleSort(List<Student> students)
    {
        bool swapped;
        for (int i = 0; i < students.Count - 1; i++)
        {
            swapped = false;
            for (int j = 0; j < students.Count - 1 - i; j++)
            {
                var averageJ = students[j].Score.Average;
                var averageJNext = students[j + 1].Score.Average;

                if (averageJ < averageJNext || (averageJ == averageJNext && string.Compare(students[j].Name, students[j + 1].Name) > 0))
                {
                    var temp = students[j];
                    students[j] = students[j + 1];
                    students[j + 1] = temp;
                    swapped = true;
                }
            }

            if (!swapped) break;
        }
    }
    private static Student FindStudentWithScore(List<Student> students, double score)
    {
        foreach (var student in students)
        {
            if (student.Score.Average == score)
            {
                return student;
            }

            // Vì mảng đã được sắp xếp theo điểm trung bình giảm dần, nên nếu điểm trung bình đã nhỏ hơn 8 thì dừng tìm kiếm
            if (student.Score.Average < score)
            {
                break;
            }
        }

        return null;
    }
    public static void Main()
    {
        // a. Tạo mảng student ngẫu nhiên
        Random rand = new Random();
        string[] names = new string[] { "Nguyen Van A", "Tran Thi B", "Le Thi C", "Pham Minh D", "Hoang Bao E" };
        var students = new List<Student>();
        for (int i = 0; i < names.Length; i++)
        {
            // Random score
            var score = new Score
            {
                Math = rand.Next(1, 11),  
                Physic = rand.Next(1, 11), 
                Chemistry = rand.Next(1, 11)  
            };

            students.Add(new Student(names[i], score));
        }

        // b. Sắp xếp theo điểm trung bình giảm dần, nếu điểm trung bình giống nhau thì sắp xếp theo tên
        BubbleSort(students);
        Console.WriteLine("Danh sach hoc sinh da sap xep theo diem trung binh:");
        foreach (var student in students)
        {
            Console.WriteLine($"Tên: {student.Name}, Diem trung binh: {student.Score.Average}");
        }

        // c. Với mảng đã sắp xếp, hãy tìm ra nhanh nhất có thể object có điểm trung bình bằng 8
        var studentWithScore8 = FindStudentWithScore(students, 8);
        if (studentWithScore8 != null)
        {
            Console.WriteLine("\nHoc sinh co diem trung binh bang 8:");
            Console.WriteLine($"Tên: {studentWithScore8.Name}, Diem trung binh: {studentWithScore8.Score.Average}");
        }
        else
        {
            Console.WriteLine("\nKhong co hoc sinh nao co diem trung binh bang 8.");
        }
    }
}