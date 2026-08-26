using System;

class Program
{
    static void Main()
    {
        Console.Write("Nhập a: ");
        double a = double.Parse(Console.ReadLine());

        Console.Write("Nhập b: ");
        double b = double.Parse(Console.ReadLine());

        Console.Write("Nhập phép toán (+, -, *, /, %): ");
        char op = char.Parse(Console.ReadLine());

        try
        {
            double ketQua = op switch
            {
                '+' => a + b,
                '-' => a - b,
                '*' => a * b,

                '/' when b != 0 => a / b,
                '%' when b != 0 => a % b,

                '/' or '%' when b == 0
                    => throw new DivideByZeroException(),

                _ => throw new Exception("Phép toán không hợp lệ!")
            };

            Console.WriteLine($"Kết quả: {ketQua:F2}");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Lỗi: Không thể chia cho 0!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Lỗi: {ex.Message}");
        }
    }
}