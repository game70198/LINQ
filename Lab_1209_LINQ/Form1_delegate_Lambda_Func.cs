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
    
    public partial class Form1_delegate_Lambda_Func : Form
    {
        public Form1_delegate_Lambda_Func()
        {
            InitializeComponent();
        }
        private string 去外交部辦護照(string 照片, string 表格, string 舊護照)
        {
            return "獲得! 新護照!";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Text = 去外交部辦護照("大頭照", "個人信息", "舊");
        }
        delegate string 旅行社(string 照片, string 表格, string 舊護照);
        private void button2_Click(object sender, EventArgs e)
        {
            旅行社 雄獅 = 去外交部辦護照;
            textBox2.Text = 雄獅("你的大頭照", "你的個人信息", "你的舊護照");
        }

        private void button3_Click(object sender, EventArgs e)
        {   // C# Lambda () =>{}
            旅行社 可樂 = (string 照片, string 表格, string 舊護照) 
                => { return "獲得! 新護照!!bb!"; };
            textBox3.Text = 可樂("你的大頭照", "你的個人信息", "你的舊護照");
        }

        private void button4_Click(object sender, EventArgs e)
        {   //簡化可樂版本
            旅行社 太平洋 = (照片, 表格, 舊護照)=> "獲得! 新版護照!!cc!"; 

            textBox4.Text = 太平洋("你的大頭照", "你的個人信息", "你的舊護照");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Func<string, string, string, string> 太平洋= (照片, 表格, 舊護照) => "台灣護照dd";

            textBox5.Text = 太平洋 ("你的大頭照", "你的個人信息", "你的舊護照");
        }
    }
}
