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
        // Tạo danh sách sinh viên
        List<Student> students = new List<Student>()
        {
            new Student{Id=1, Name="An", Score=8},
            new Student{Id=2, Name="Binh", Score=6},
            new Student{Id=3, Name="Chi", Score=9},
            new Student{Id=4, Name="Dung", Score=7}
        };
        Console.WriteLine("--- DANH SÁCH SINH VIÊN GỐC ---");
        foreach (var s in students)
        {
            Console.WriteLine($"ID: {s.Id} | Tên: {s.Name} | Điểm: {s.Score}");
        }
        Console.WriteLine("--------------------------------------------------\n");
        // Bài 8. Lọc sinh viên điểm >= 8
        var goodStudents = students.Where(s => s.Score >= 8).ToList();
        Console.WriteLine("Bài 8. Lọc sinh viên giỏi (Điểm >= 8):");
        foreach (var s in goodStudents) Console.WriteLine($"- {s.Name} ({s.Score} điểm)");
        // Bài 9. Lấy danh sách tên sinh viên
        var studentNames = students.Select(s => s.Name).ToList();
        Console.WriteLine("\nBài 9. Danh sách tên sinh viên: " + string.Join(", ", studentNames));
        // Bài 10. Sắp xếp theo điểm giảm dần
        var sortedStudents = students.OrderByDescending(s => s.Score).ToList();
        Console.WriteLine("\nBài 10. Sắp xếp theo điểm giảm dần:");
        foreach (var s in sortedStudents) Console.WriteLine($"- {s.Name} ({s.Score} điểm)");
        // Bài 11. Lấy sinh viên điểm cao nhất
        var bestStudent = students.OrderByDescending(s => s.Score).FirstOrDefault();
        if (bestStudent != null)
        {
            Console.WriteLine($"\nBài 11. Sinh viên điểm cao nhất: {bestStudent.Name} ({bestStudent.Score} điểm)");
        }
        // Bài 12. Đếm số sinh viên đạt (Score >= 7)
        int passedCount = students.Count(s => s.Score >= 7);
        Console.WriteLine($"\nBài 12. Số sinh viên đạt (>= 7 điểm): {passedCount} sinh viên");
        // Bài 13. Lấy sinh viên đầu tiên có điểm > 7
        var firstOver7 = students.FirstOrDefault(s => s.Score > 7);
        if (firstOver7 != null)
        {
            Console.WriteLine($"\nBài 13. Sinh viên đầu tiên có điểm > 7: {firstOver7.Name} ({firstOver7.Score} điểm)");
        }
        // Bài 14. Kiểm tra có sinh viên rớt không (Score < 5)
        bool hasFailedStudent = students.Any(s => s.Score < 5);
        Console.WriteLine($"\nBài 14. Có sinh viên nào rớt (< 5 điểm) không?: {(hasFailedStudent ? "Có" : "Không")}");
        Console.WriteLine("\n--------------------------------------------------");
        Console.ReadLine(); 
        // Phạm Ngọc Phi- 2415053122229- 225LTC#01
    }
}