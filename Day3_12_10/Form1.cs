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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //以前
            string apple1 = "蘋果1";
            List<int> bee1 = new List<int>();
            //現在
            var apple2 = "蘋果2";
            var apple3 = 5566;
            var bee2 = new List<int>();

            textBox1.Text = apple3.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //LINQ 查詢語法 結構
            //*背* from 變數(英文單字) in 集合(資料)            select 變數 =>基本型
            //*背* from 變數(英文單字) in 集合(資料) where 條件 select 變數

            int[] cat = { 55, 99, 66, 88, };
            IEnumerable<int> dog = from apple in cat select apple;
            //確認 dog 55,99,66,88 ->一個一個拿出來看
            foreach (var item in dog)
            {
                textBox2.Text += item.ToString() + "\r\n";
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            int[] cat = { 55, 99, 66, 88, };

            var dog = from apple in cat select apple;

            foreach (var item in dog)
             {
                textBox3.Text += item.ToString() + "\r\n";
            }
        }
    }
}
