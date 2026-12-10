using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ_LAB_1208
{ 
    enum MyDigimon { Agumon=004, Patamon=011, Gabumon=007 }
    internal class Lab_Enum
    {
        //項目應該要用英文
        //public enum MyDigimon { Agumon, Patamon, Gabumon } //顯示隔壁的Agumon

        //LINQ DAY1 12/08
        //1. 結構:沒有指定數字的話從0開始; 如果有些沒寫 會依前一個項目數字+1
        //               enum 列舉名稱{ 項目名稱A, 項目名稱B..}
        //    存取修飾詞  enum 列舉名稱{ 項目名稱A = 指定數字A , 項目名稱B=指定數字B}
        //    存取修飾詞 enum 列舉名稱 { 項目名稱A = 指定數字A, 項目名稱B }

        //2. 位置: 哪裡都可以?!

        //3. 使用:
        //      寫在class 裡面-> 類別名稱.列舉名稱.項目
        //   不是寫在class裡面-> 列舉名稱.項目
    }
}
