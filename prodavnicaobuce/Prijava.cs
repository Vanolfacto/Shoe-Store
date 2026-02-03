using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
namespace prodavnicaobuce
{
    public partial class Prijava : Form
    {
        public Prijava()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string ime = textBox1.Text;
            MySqlConnection sql = new MySqlConnection("server = localhost; user id = root; database = prijava");
            MySqlDataAdapter sda = new MySqlDataAdapter("select count (*) from prijava where ime= '" +textBox1.Text+"'", sql);
            MessageBox.Show("Nije vam tacno ime i prezime!", "greska", MessageBoxButtons.OK, MessageBoxIcon.Error);
          
        }
    }
}
