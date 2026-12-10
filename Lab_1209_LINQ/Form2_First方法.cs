using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab_1209_LINQ
{
    public partial class Form2_First方法 : Form
    {
        public Form2_First方法()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //C# -> int[] 陣列 -> 陣列.Max(), 陣列.Min()
            //以前
            int[] apple = { 5, 6, 7, 8, 9, 10, 11, 12 };
            textBox1.Text = apple[0].ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int[] apple = { 5, 6, 7, 8, 9, 10, 11, 12 };
            textBox2.Text = apple.First().ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //條件:大於7的第一個 ->獲得8
            //以前:for + if  / while + if 判斷
            int[] apple = { 5, 6, 7, 8, 9, 10, 11, 12 };
            for(int k = 0; k < apple.Length; k++)
            {
                if (apple[k] > 7)
                {
                    textBox3.Text = apple[k].ToString();
                    break;
                }
            }
        }
        // 一個函式 回傳 bool 接收 int
        private bool Cat(int bee)
        {
            if(bee >11)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        private void button4_Click(object sender, EventArgs e)
        {
            //條件: 大於7的第一個 ->獲得8
            //---->看到中文 ->函式 ->在外宣告函式 ->Func<int , bool> ->回傳值和參數
            int[] apple = { 5, 6, 7, 8, 9, 10, 11, 12 };
            textBox4.Text = apple.First(     Cat     ).ToString();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            int[] apple = { 5, 6, 7, 8, 9, 10, 11, 12 };
            //1.因為bee>11 會產生bool 所以直接拿去return
            //Func<int, bool> x = (int bee) => {return bee > 11;};

            //2. int bee的 int可以不寫，因為 Func<>有寫
            //Func<int, bool> x = (bee) => { return bee > 11; };

            //3.JS 的箭頭函式 可以拿掉 ( )因為只有一個參數，C#跟他一樣
            //Func<int, bool> x = bee=> { return bee > 11; };

            //4.JS 的箭頭函式 可以拿掉 {return} 因為只做一件事C#跟他一樣
            Func<int, bool> x = bee =>bee > 11;
            textBox5.Text = apple.First(x).ToString();


        }

        private void button6_Click(object sender, EventArgs e)
        {
            int[] apple = { 5, 6, 7, 8, 9, 10, 11, 12 };
            textBox6.Text = apple.First(x => x > 11).ToString();
        }
    }
}
