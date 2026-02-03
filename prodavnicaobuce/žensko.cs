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
    public partial class zensko : Form
    {
        public zensko()
        {
            InitializeComponent();
        }

        private void žensko_Load(object sender, EventArgs e)
        {
            Image i = Image.FromFile(@"D:\slike\shirtF.png");
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.Image = i;

            Image w = Image.FromFile(@"D:\slike\redshirtF.png");
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.Image = w;

            Image g = Image.FromFile(@"D:\slike\yellowshirtF.png");
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.Image = g;

            Image r = Image.FromFile(@"D:\slike\pantsF.png");
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.Image = r;

            Image s = Image.FromFile(@"D:\slike\sweatF.png");
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.Image = s;

            Image t = Image.FromFile(@"D:\slike\shoesF.png");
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
        public static string z1 = "";
        public static string z2 = "";
        public static string z3 = "";
        public static string z4 = "";
        public static string z5 = "";
        public static string z6 = "";
       
        public static int zbr1 = 0;
        public static int zbr2 = 0;
        public static int zbr3 = 0;
        public static int zbr4 = 0;
        public static int zbr5 = 0;
        public static int zbr6 = 0;
        public static int uzbr = 0;

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Uspešno ste dodali u korpu");
            korpa kp = new korpa();
            z1 = "Ženska Bela majica, 33,333 din";
            zbr1 = 33333;
            uzbr += zbr1;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Uspešno ste dodali u korpu");
            korpa kp = new korpa();
            z2 = "Ženska Crvena majica, 750 din";
         
            zbr2 = 750;
            uzbr += zbr2;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Uspešno ste dodali u korpu");
            korpa kp = new korpa();
            z3 = "Ženska Žuta majica, 1,659 din";
        
            zbr3 = 1659;
            uzbr += zbr3;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Uspešno ste dodali u korpu");
            korpa kp = new korpa();
            z4 = "Ženske pantalone, 199,999 din";
      
            zbr4 = 199999;
            uzbr += zbr4;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Uspešno ste dodali u korpu");
            korpa kp = new korpa();
            z5 = "Ženska trenerka, 1,337 din";
        
            zbr5 = 1337;
            uzbr += zbr5;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Uspešno ste dodali u korpu");
            korpa kp = new korpa();
            z6 = "Ženske patike, 2,000 din";
       
            zbr6 = 2000;
            uzbr += zbr6;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
