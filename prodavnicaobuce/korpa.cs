using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;
namespace prodavnicaobuce
{
    public partial class korpa : Form
    {
        private int broj;

        public korpa()
        {
            InitializeComponent();
        }
        int br = 0;
        private void button1_Click(object sender, EventArgs e)
        {
            int br = 0;
            if (String.IsNullOrEmpty(textBox1.Text))
            {
                errorProvider1.SetError(textBox1, "Unesite Ime");
                textBox1.Focus();
                textBox1.SelectAll();   
            }
            else
            {
                errorProvider1.SetError(textBox1, "");
                br += 1;
            }
            if (String.IsNullOrEmpty(textBox2.Text))
            {
                errorProvider1.SetError(textBox2, "Unesite Prezime");
                textBox2.Focus();
                textBox2.SelectAll();
                
            }
            else
            {
                errorProvider1.SetError(textBox2, "");
                br += 1;
            }
            if (String.IsNullOrEmpty(textBox3.Text))
            {
                errorProvider1.SetError(textBox3, "Unesite Adresu");
                textBox3.Focus();
                textBox3.SelectAll();
            }
            else
            {
                errorProvider1.SetError(textBox3, "");
                br += 1;
            }
            if (String.IsNullOrEmpty(textBox4.Text))
            {
                errorProvider1.SetError(textBox4, "Unesite Telefon");
                textBox4.Focus();
                textBox4.SelectAll();
            }
            else
            {
                errorProvider1.SetError(textBox4, "");
                br += 1;
            }
            if (String.IsNullOrEmpty(textBox5.Text))
            {
                errorProvider1.SetError(textBox5, "Unesite Email");
                textBox5.Focus();
                textBox5.SelectAll();
            }
            else
            {
                errorProvider1.SetError(textBox5, "");
                br += 1;
            }

            int ukupnacena = 0;
            ukupnacena = musko.umbr + zensko.uzbr + decije.udbr;
            if (ukupnacena>=1 )
            {
                if (br == 5)
                {
                    MessageBox.Show("Porudzbina je uspešna", "Obaveštenje", MessageBoxButtons.OK);
                    Close();
                }
            }
            else
            {
                MessageBox.Show("Nemate ništa u korpi", "Obaveštenje", MessageBoxButtons.OK);
                Close();
            }
            

        }
        
        private void korpa_Load(object sender, EventArgs e)
        {
            
            Image f = Image.FromFile(@"D:\slike\mmm.png");
            pictureBox7.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox7.Image = f;
            textBox6.Text =musko.m1 +" "+  musko.m2 + " " + musko.m3 + " " + musko.m4 + " " + musko.m5 + " " + musko.m6;
            textBox6.Text +="\r\n"+ zensko.z1 + " " + zensko.z2 + " " + zensko.z3 + " " + zensko.z4 + " " + zensko.z5 + " " + zensko.z6;
            textBox6.Text +="\r\n"+decije.d1 + " " + decije.d2 + " " + decije.d3 + " " + decije.d4 + " " + decije.d5 + " " + decije.d6;
            int ukupnacena = musko.umbr + zensko.uzbr + decije.udbr;
            textBox6.Text += "\r\n Ukupna cena: " +ukupnacena+" din";
        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            if (!Char.IsDigit(ch) && ch!=8 && ch!=46)
            {
                e.Handled = true;
            }
        }
    }
}
