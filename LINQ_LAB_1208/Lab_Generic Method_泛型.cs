using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ_LAB_1208
{
    internal class Lab_Generic_Method_泛型
    {
        //目標:請幫我設計一個方法,幫我傳入兩個數字,交換兩個數字
        // x為100, y為200,某個函式(x,y) --->得到 x為200 y為100
        public void 方法A(ref int apple,ref int bee)
        {
            int dog = apple;
            apple = bee;
            bee = dog;
        }
        public void 方法A(ref bool apple, ref bool bee)
        {
            bool dog = apple;
            apple = bee;
            bee = dog;
        }
        public void 方法B<T>(ref T apple, ref T bee)
        {
            T dog = apple;
            apple = bee;
            bee = dog;
        }
        public void 方法C<egg, duck>(egg apple, duck bee)
        {

        }
    }
}
