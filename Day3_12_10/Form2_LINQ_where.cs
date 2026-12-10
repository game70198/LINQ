using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Day3_12_10
{
    public partial class Form2_LINQ_where : Form
    {
        public Form2_LINQ_where()
        {
            InitializeComponent();
        }
        //*背* from 變數(英文單字) in 集合(資料) where 條件 select 變數
        //1.完全相等
        //2.兩個條件 且 或
        //3.大於小於
        //4.包含

        private void button1_Click(object sender, EventArgs e)
        {
            int[] demo = { 11, 22, 33, 44, 55, 66, 77, 88, 99 };
            IEnumerable<int> apple =
                from x in demo
                where true
                select x;
            textBox1.Text = string.Join("\r\n", apple);
        }

        private void button2_Click(object sender, EventArgs e)
        {   
            //1.或: 挑選 數字  為22  **或者** 數字 為 77
            //
            //2.且: 挑選 數字 大於22  **且**  數字 小於66

            // SQL -> WHERE ProductID = 22or ProductID = 77
            // C#  -> WHERE ProductID == 8 || ProdUCTID == 77
            int[] demo = { 11, 22, 33, 44, 55, 66, 77, 88, 99 };
            var apple =
                from x in demo
                where x > 22 && x < 77
                select x;
            textBox2.Text = string.Join("\r\n", apple);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // C# LINQ 查詢語法 where 出現兩次 ->OK
            int[] demo = { 11, 22, 33, 44, 55, 66, 77, 88, 99 };
            var apple =
                from x in demo
                where x > 22 
                where x < 77
                select x;
            textBox3.Text = string.Join("\r\n", apple);
        }
        //函式 :修飾詞 回傳型態 名稱{參數}{要做的事情}
        private bool cat(int num)
        {
            return num < 33;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            // 需求: 在 where後面呼叫函式 -> 挑選 小於數字 33的資料出來
            int[] demo = { 11, 22, 33, 44, 55, 66, 77, 88, 99 };
            var apple =
                from x in demo
                where true
                select x;
            textBox4.Text = string.Join("\r\n");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            // LINQ 查詢語法 where 後方 不接受 Lambda
            // 需求: 在 where後面呼叫函式 -> 挑選 小於數字 33的資料出來
        //    int[] demo = { 11, 22, 33, 44, 55, 66, 77, 88, 99 };
        //    var apple =
        //        from x in demo
        //        where num  => num < 33
        //        select x;
        //    textBox4.Text = string.Join("\r\n");
        //}
    }
    }
}
