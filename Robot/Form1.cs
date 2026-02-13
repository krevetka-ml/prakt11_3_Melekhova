using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Robot
{
    public partial class Form1 : Form
    {
        robot[] robots = new robot[3];
        Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();

            for (int i = 0; i < 3; i++)
            {
                robots[i] = new robot();
            }

            textBox1.Text = rnd.Next(1, 101).ToString();
            textBox2.Text = rnd.Next(1, 101).ToString();
            textBox3.Text = rnd.Next(1, 101).ToString();

            lifeLabel1.Text = textBox1.Text;
            lifeLabel2.Text = textBox2.Text;
            lifeLabel3.Text = textBox3.Text;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                int s1 = GetLife(textBox1);
                int s2 = GetLife(textBox2);
                int s3 = GetLife(textBox3);

                lifeLabel1.Text = s1.ToString();
                lifeLabel2.Text = s2.ToString();
                lifeLabel3.Text = s3.ToString();

                robots[0].kollife = s1;
                robots[1].kollife = s2;
                robots[2].kollife = s3;

                int maxIndex = 0;
                int maxLife = robots[0].kollife;
                for (int i = 1; i < 3; i++)
                {
                    if (robots[i].kollife > maxLife)
                    {
                        maxLife = robots[i].kollife;
                        maxIndex = i;
                    }
                }

                int startMaxLife = maxLife;
                robots[maxIndex].min(robots[maxIndex].kollife);

                int lost = startMaxLife - robots[maxIndex].kollife;
                double percent = 0;
                if (startMaxLife > 0)
                {
                    percent = ((double)lost / startMaxLife) * 100;
                    percent = Math.Round(percent, 1);
                }

                int bonus = 0;
                if (percent >= 50)
                    bonus = 30;
                else if (percent >= 30)
                    bonus = 20;

                for (int i = 0; i < 3; i++)
                {
                    if (i != maxIndex)
                    {
                        robots[i].Kol(startMaxLife, robots[maxIndex].kollife);
                    }
                }

                label2.Text = "Робот 1 после игры: " + robots[0].kollife;
                label8.Text = "Робот 2 после игры: " + robots[1].kollife;
                label9.Text = "Робот 3 после игры: " + robots[2].kollife;

                if (maxIndex == 0)
                    label2.Text += " (потеря " + percent + "%)";
                else if (maxIndex == 1)
                    label8.Text += " (потеря " + percent + "%)";
                else
                    label9.Text += " (потеря " + percent + "%)";

                if (maxIndex != 0 && bonus > 0)
                    label2.Text += " (+" + bonus + " бонус)";
                if (maxIndex != 1 && bonus > 0)
                    label8.Text += " (+" + bonus + " бонус)";
                if (maxIndex != 2 && bonus > 0)
                    label9.Text += " (+" + bonus + " бонус)";

                textBox1.Text = robots[0].kollife.ToString();
                textBox2.Text = robots[1].kollife.ToString();
                textBox3.Text = robots[2].kollife.ToString();
            }
            catch
            {
                MessageBox.Show("ошибка ввода");
            }
        }

        private int GetLife(TextBox tb)
        {
            if (string.IsNullOrWhiteSpace(tb.Text))
            {
                int n = rnd.Next(1, 101);
                tb.Text = n.ToString();
                return n;
            }
            else
            {
                try
                {
                    int n = Convert.ToInt32(tb.Text);
                    if (n < 1) return 1;
                    if (n > 100) return 100;
                    return n;
                }
                catch
                {
                    int n = rnd.Next(1, 101);
                    tb.Text = n.ToString();
                    return n;
                }
            }
        }
    }
}