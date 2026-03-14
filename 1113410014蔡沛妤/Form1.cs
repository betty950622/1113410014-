using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _1113410014蔡沛妤
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string food = textBox1.Text.Trim();

            if (string.IsNullOrEmpty(food))
            {
                MessageBox.Show("請輸入餐點名稱！", "警告");
            }
            else if (food == "漢堡")
            {
                MessageBox.Show("漢堡賣完了，要不要試試薯條？");
            }

            else
            {
                MessageBox.Show("好的，正在為您準備 " + food + "...");
            }
        }
    }
}