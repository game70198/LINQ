using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ_LAB_1208
{
    internal class Program
    {
        static void P1_討論列舉_enum()
        {
            //寫在class裡面
            //Console.WriteLine("----A----");
            //Console.WriteLine(LabEnum.MyDigimon.Agumon);
            //Console.WriteLine("----B----");

            //Console.WriteLine("----A2----");
            //Console.WriteLine(MyDigimon.Patamon);
            //Console.WriteLine((int)MyDigimon.Patamon);
            //Console.WriteLine("----B2----");
            Console.WriteLine("===我的數碼寶貝===");
            foreach (MyDigimon item in Enum.GetValues(typeof(MyDigimon)))
            {
                //同時印出名稱與對應的數值
                Console.WriteLine($"{item}：{(int)item:D3}");
            }
        }
        static void P2_討論列舉_數字()
        {
            //第一階段:變數有意義
            //第二階段:防止使用者打錯
            //第三階段:提供使用者一組資料 讓使用者從中選擇 or 讓數字有意義

            // 微軟 限制 我們 ->你 限制 使用者
            //你 如何 限制老師的操作
            //1.下拉選單--->就不用判斷
            //2.text + 判斷
            //Console.BackgroundColor = ConsoleColor.Green;

            int week = 9;
            if (week >= 0 && week <= 6)
            {
                switch (week)
                {
                    case 1:
                    case 2:
                    case 3:
                    case 4:
                    case 5:
                        Console.WriteLine("AA");
                        break;
                    case 6:
                    case 0:
                        Console.WriteLine("AA");
                        break;
                    default:
                        break;
                }
            }
            else{
            }
            // 微軟: 星期
            DateTime clock = DateTime.Now;
            Console.WriteLine(clock);
            Console.WriteLine(clock.DayOfWeek);

            switch (clock.DayOfWeek)
            {
                case DayOfWeek.Monday:
                    Console.WriteLine("平日");
                    break;
                case DayOfWeek.Tuesday:
                    Console.WriteLine("平日");
                    break;
                case DayOfWeek.Wednesday:
                    Console.WriteLine("平日");
                    break;
                case DayOfWeek.Thursday:
                    Console.WriteLine("平日");
                    break;
                case DayOfWeek.Friday:
                    Console.WriteLine("平日");
                    break;
                case DayOfWeek.Saturday:
                    Console.WriteLine("假日");
                    break;
                case DayOfWeek.Sunday:
                    Console.WriteLine("假日");
                    break;
                default:
                    break;
            }

            Console.WriteLine(DayOfWeek.Tuesday); //Tuesday
            Console.WriteLine( (int) DayOfWeek.Tuesday   ); //2
        }
        static void P3_討論泛型()
        {
            Lab_Generic_Method_泛型 cat = new Lab_Generic_Method_泛型();
            Console.WriteLine("████ 方法A ████");
            int x = 100;
            int y = 200;
            Console.WriteLine("呼叫前 x:{0}, y:{1}", x, y);// 100 200
            cat.方法A(ref x,ref y);
            Console.WriteLine("呼叫後 x:{0}, y:{1}", x, y);// 200 100

            Console.WriteLine("████ 方法A (bool) ████");
            bool a = true;
            bool b = false;
            Console.WriteLine("呼叫前 a:{0}, b:{1}", a, b);
            cat.方法A(ref a, ref b);
            Console.WriteLine("呼叫後 a:{0}, b:{1}", a, b);

            Console.WriteLine("████ 方法B ████");
            int xa = 50;
            int xb = 70;
            Console.WriteLine("呼叫前 xa:{0}, xb:{1}", xa, xb);
            cat.方法B<int>(ref xa, ref xb);
            Console.WriteLine("呼叫後 xa:{0}, xb:{1}", xa, xb);
        }
        static void Main(string[] args)
        {
            P3_討論泛型();
        }
    }
}
