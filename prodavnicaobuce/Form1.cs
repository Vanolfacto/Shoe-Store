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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Image i = Image.FromFile(@"D:\slike\mmm.png");
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.Image = i;

            
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Image i = Image.FromFile(@"D:\slike\mmm.png");
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.Image = i;

            Image a = Image.FromFile(@"D:\slike\kolica.png");
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.Image = a;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            musko M = new musko();
            M.ShowDialog();
            M.Dispose();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            zensko F = new zensko();
            F.ShowDialog();
            F.Dispose();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            decije K = new decije();
            K.ShowDialog();
            K.Dispose();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult dijalog = MessageBox.Show("Da li ste sigurni da želite da izađete sa aplikacije?", "Obaveštenje", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dijalog == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            korpa kp = new korpa();
            kp.ShowDialog();
            kp.Dispose();
        }
    }
}
