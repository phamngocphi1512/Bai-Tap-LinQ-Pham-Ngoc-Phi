using System;
using System.Linq;
using System.Collections.Generic;
using System.Text;

class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public double Score { get; set; }
}
public class Program
{
    public static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        // Dữ liệu dùng cho Phần 3
        List<int> numbers = new List<int> { 1, 2, 2, 3, 4, 4, 5 };
        List<Student> students = new List<Student>()
        {
            new Student{Id=1, Name="An", Score=8},
            new Student{Id=2, Name="Binh", Score=6},
            new Student{Id=3, Name="Chi", Score=9},
            new Student{Id=4, Name="Dung", Score=7}
        };
        Console.WriteLine("--- PHẦN 3: LINQ NÂNG CAO ---\n");
        // Bài 15. Loại bỏ phần tử trùng
        var distinctNumbers = numbers.Distinct().ToList();
        Console.WriteLine("Bài 15. Dãy số sau khi bỏ trùng: " + string.Join(", ", distinctNumbers));
        // Bài 16. Tính tổng các số
        int sum = numbers.Sum();
        Console.WriteLine($"\nBài 16. Tổng các số trong danh sách: {sum}");
        // Bài 17. Tính trung bình điểm sinh viên
        double averageScore = students.Average(s => s.Score);
        Console.WriteLine($"\nBài 17. Điểm trung bình của sinh viên: {averageScore}");
        // Bài 18. Nhóm sinh viên theo xếp loại
        Console.WriteLine("\nBài 18. Nhóm sinh viên theo xếp loại:");
        var groupedStudents = students.GroupBy(s =>
            s.Score >= 8 ? "Giỏi" :
            s.Score >= 6 ? "Khá" :
            "Trung bình"
        ).ToList();
        foreach (var group in groupedStudents)
        {
            Console.WriteLine($"- Nhóm {group.Key}:");
            foreach (var s in group)
            {
                Console.WriteLine($"   + {s.Name} ({s.Score} điểm)");
            }
        }
        // Bài 19. Tìm số xuất hiện nhiều nhất
        var mostFrequentNumber = numbers
            .GroupBy(n => n)                     
            .OrderByDescending(g => g.Count())   
            .Select(g => g.Key)                  // Lấy ra giá trị thực của số đó
            .FirstOrDefault();                   // Lấy số đầu tiên (xuất hiện nhiều nhất)
        Console.WriteLine($"\nBài 19. Số xuất hiện nhiều nhất trong dãy: {mostFrequentNumber}");
        // Bài 20. Top 3 sinh viên điểm cao nhất
        var top3Students = students
            .OrderByDescending(s => s.Score)
            .Take(3)
            .ToList();
        Console.WriteLine("\nBài 20. Top 3 sinh viên có điểm cao nhất:");
        foreach (var s in top3Students)
        {
            Console.WriteLine($"- {s.Name} ({s.Score} điểm)");
        }
        Console.WriteLine("\n--------------------------------------------------");
        Console.ReadLine(); 
        // Phạm Ngọc Phi- 2415053122229- 225LTC#01
    }
}