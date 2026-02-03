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
    public partial class decije : Form
    {
        public decije()
        {
            InitializeComponent();
        }

        private void dečije_Load(object sender, EventArgs e)
        {
            Image i = Image.FromFile(@"D:\slike\shirtK.png");
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.Image = i;

            Image w = Image.FromFile(@"D:\slike\redshirtK.png");
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.Image = w;

            Image g = Image.FromFile(@"D:\slike\yellowshirtK.png");
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.Image = g;

            Image r = Image.FromFile(@"D:\slike\pantsK.png");
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.Image = r;

            Image s = Image.FromFile(@"D:\slike\sweatK.png");
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.Image = s;

            Image t = Image.FromFile(@"D:\slike\shoesK.png");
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
        public static string d1 = "";
        public static string d2 = "";
        public static string d3 = "";
        public static string d4 = "";
        public static string d5 = "";
        public static string d6 = "";

        public static int dbr1 = 0;
        public static int dbr2 = 0;
        public static int dbr3 = 0;
        public static int dbr4 = 0;
        public static int dbr5 = 0;
        public static int dbr6 = 0;
        public static int udbr = 0;
        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Uspešno ste dodali u korpu");
            korpa kp = new korpa();
            d1 = "Dečija Bela majica, 1 din";
            dbr1 = 1;
            udbr += dbr1;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Uspešno ste dodali u korpu");
            korpa kp = new korpa();
            d2 = "Dečija crvena majica, 2 din";

            dbr2 = 2;
            udbr += dbr2;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Uspešno ste dodali u korpu");
            korpa kp = new korpa();
            d3 = "Dečija žuta majica, 3 din";

            dbr3 = 3;
            udbr += dbr3;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Uspešno ste dodali u korpu");
            korpa kp = new korpa();
            d4 = "Dečije pantalone, 4 din";

            dbr4 = 4;
            udbr += dbr4;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Uspešno ste dodali u korpu");
            korpa kp = new korpa();
            d5 = "Dečija trenerka, 5 din";

            dbr5 = 5;
            udbr += dbr5;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Uspešno ste dodali u korpu");
            korpa kp = new korpa();
            d6 = "Dečije patike, 6 din";

            dbr6 = 6;
            udbr += dbr6;
        }
    }
}
