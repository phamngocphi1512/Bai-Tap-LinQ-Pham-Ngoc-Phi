using System;
using System.Linq;
using System.Collections.Generic;
using System.Text;

public class Program
{
    public static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };
        Console.WriteLine("Danh sách gốc: " + string.Join(", ", numbers));
        Console.WriteLine("--------------------------------------------------");
        // Bài 1. Lọc số chẵn
        var evenNumbers = numbers.Where(n => n % 2 == 0).ToList();
        Console.WriteLine("Bài 1. Lọc số chẵn: " + string.Join(", ", evenNumbers));
        // Bài 2. Lọc số lớn hơn 5
        var greaterThanFive = numbers.Where(n => n > 5).ToList();
        Console.WriteLine("Bài 2. Lọc số lớn hơn 5: " + string.Join(", ", greaterThanFive));
        // Bài 3. Sắp xếp tăng dần
        var ascendingNumbers = numbers.OrderBy(n => n).ToList();
        Console.WriteLine("Bài 3. Sắp xếp tăng dần: " + string.Join(", ", ascendingNumbers));
        // Bài 4. Sắp xếp giảm dần
        var descendingNumbers = numbers.OrderByDescending(n => n).ToList();
        Console.WriteLine("Bài 4. Sắp xếp giảm dần: " + string.Join(", ", descendingNumbers));
        // Bài 5. Bình phương các số
        var squaredNumbers = numbers.Select(n => n * n).ToList();
        Console.WriteLine("Bài 5. Bình phương các số: " + string.Join(", ", squaredNumbers));
        // Bài 6. Đếm số chẵn
        int countEven = numbers.Count(n => n % 2 == 0);
        Console.WriteLine("Bài 6. Đếm số phần tử chẵn: " + countEven);
        // Bài 7. Kiểm tra có số lớn hơn 10 không
        bool hasGreaterThanTen = numbers.Any(n => n > 10);
        Console.WriteLine("Bài 7. Có số nào lớn hơn 10 không?: " + hasGreaterThanTen);
        Console.WriteLine("--------------------------------------------------");
        Console.ReadLine();
        // Phạm Ngọc Phi- 2415053122229- 225LTC#01
    }
}