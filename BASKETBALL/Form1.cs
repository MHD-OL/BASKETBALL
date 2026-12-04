using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Top_Basket
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.A)
            {
                bucket.Left -= 20;
            }

            if (e.KeyCode == Keys.D)
            {
                bucket.Left += 20;
            }


        }

        byte puan;

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Random rnd = new Random();
            top.Left = rnd.Next(1, 650);
            top.Top = rnd.Next(1, 150);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (bucket.Bounds.IntersectsWith(top.Bounds))
            {
                Random rnd = new Random();


                top.Top = 0;
                top.Left = rnd.Next(1, 650);

                puan = byte.Parse(skor.Text);

                puan += 1;

                skor.Text = puan.ToString();


            }
        }

        private void topdusurucu_Tick(object sender, EventArgs e)
        {
            Random rnd = new Random();
            if (top.Top >= 450)
            {
                top.Top = 0;
                top.Left = rnd.Next(1, 650);
            }
            else
            {
                top.Top += 6;
            }
        }

        private void sure_Tick(object sender, EventArgs e)
        {
            int sure = int.Parse(zaman.Text);
            sure += 1;
            zaman.Text = sure.ToString();
        }
    }
}
