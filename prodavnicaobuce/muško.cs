using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace prodavnicaobuce
{
    public partial class musko : Form
    {
        public static string btn1;
        public static string btn2;
        public static string btn3;
        public static string btn4;
        public static string btn5;
        public static string btn6;
        public musko()
        {
            InitializeComponent();
        }

        private void muško_Load(object sender, EventArgs e)
        {
            Image i = Image.FromFile(@"D:\slike\shirt.png");
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.Image = i;

            Image w = Image.FromFile(@"D:\slike\redshirt.png");
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.Image = w;

            Image g = Image.FromFile(@"D:\slike\yellowshirt.png");
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.Image = g;

            Image r = Image.FromFile(@"D:\slike\pants.png");
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.Image = r;

            Image s = Image.FromFile(@"D:\slike\sweat.png");
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.Image = s;

            Image t = Image.FromFile(@"D:\slike\shoes.png");
            pictureBox6.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox6.Image = t;

            Image f = Image.FromFile(@"D:\slike\mmm.png");
            pictureBox7.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox7.Image = f;

            Image a = Image.FromFile(@"D:\slike\kolica.png");
            pictureBox8.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox8.Image = a;
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            korpa kp = new korpa();
            kp.ShowDialog();
            kp.Dispose();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            
        }
        public static string m1 = "";
        public static string m2 = "";
        public static string m3 = "";
        public static string m4 = "";
        public static string m5 = "";
        public static string m6 = "";
        public static int mbr1=0;
        public static int mbr2 = 0;
        public static int mbr3 = 0;
        public static int mbr4 = 0;
        public static int mbr5 = 0;
        public static int mbr6 = 0;
        public static int umbr = 0;
        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Uspešno ste dodali u korpu");
            korpa kp = new korpa();
            m1 = "Muška Bela majica, 10,000 din";
            mbr1=10000;
            umbr += mbr1;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Uspešno ste dodali u korpu");
            korpa kp = new korpa();
            m2 = "Muška Crvena majica, 250 din";
            mbr2=250;
            umbr += mbr2;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Uspešno ste dodali u korpu");
            korpa kp = new korpa();
            m3 = "Muška Žuta majica, 500 din";
            mbr3=500;
            umbr += mbr3;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Uspešno ste dodali u korpu");
            korpa kp = new korpa();
            m4 = " Muške Pantalone, 99,999 din";
            mbr4=99999;
            umbr += mbr4;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Uspešno ste dodali u korpu");
            korpa kp = new korpa();
            m5 = "Muška Trenerka, 69,420 din";
            mbr5=69420;
            umbr += mbr5;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Uspešno ste dodali u korpu");
            korpa kp = new korpa();
            m6 = "Muške Patike, 1 din";
            mbr6=1;
            umbr += mbr6;
        }
        
    }
}
