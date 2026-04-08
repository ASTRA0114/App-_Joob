using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace joob
{
    public partial class Crea_Tu_Cuenta : Form
    {
        public Crea_Tu_Cuenta()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Crea_Tu_Cuenta_Load(object sender, EventArgs e)
        {
            this.Text = "Joob";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 iniciosesion = new Form1();
            iniciosesion.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Cuenta cu = new Cuenta();
            cu.Show();
            this.Hide();
        }
    }
}
