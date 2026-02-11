using static System.Net.Mime.MediaTypeNames;

namespace Exercise_Ch9_3_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 物件變數宣告
            Test std; //Test類別名稱
            // 建立物件實例
            std = new Test();
            // 設定open物件的屬性值
            std.MyMid = 92;
            std.MyFinal = 78;
            Console.WriteLine("期中考成績: " + std.MyMid.ToString());
            Console.WriteLine("期末考成績: " + std.MyFinal.ToString());
            Console.Read();
        }
    }
}
