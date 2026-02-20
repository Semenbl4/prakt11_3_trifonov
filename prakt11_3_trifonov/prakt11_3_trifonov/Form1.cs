using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace prakt11_3_trifonov
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            robot[] robots = new robot[3];
            for (int i = 0; i < robots.Length; i++)
            {
                robots[i] = new robot();
            }
            
            if (Convert.ToInt32(textBox1.Text) <= 0)
            {
                label1.Text = "Кол-во жизней не может равно нулю или меньше нуля";
                label2.Text = "Нельзя посчитать";
            }
            else
            {
                int a = Convert.ToInt32(textBox1.Text);
                label1.Text = "Кол-во жизней первого робота в начале игры " + Convert.ToInt32(textBox1.Text);
                label2.Text = "Кол-во жизней робота после игры " + Convert.ToInt32(robots[0].Min(a));
            }
            if (Convert.ToInt32(textBox2.Text) <= 0)
            {
                label3.Text = "Кол-во жизней не может равно нулю или меньше нуля";
                label5.Text = "Нельзя посчитать";
            }
            else
            {
                int a = Convert.ToInt32(textBox2.Text);
                label3.Text = "Кол-во жизней второго робота в начале игры " + Convert.ToInt32(textBox2.Text);
                label5.Text = "Кол-во жизней робота после игры " + Convert.ToString(robots[1].Min(a));
            }
            if (Convert.ToInt32(textBox1.Text) <= 0)
            {
                label4.Text = "Кол-во жизней не может равно нулю или меньше нуля";
                label6.Text = "Нельзя посчитать";
            }
            else
            {
                int a = Convert.ToInt32(textBox3.Text);
                label4.Text = "Кол-во жизней третьего робота в начале игры " + Convert.ToInt32(textBox3.Text);
                label6.Text = "Кол-во жизней робота после игры " + Convert.ToInt32(robots[2].Min(a));
            }
            
        }
        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
