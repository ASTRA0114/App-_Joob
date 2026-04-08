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
    public partial class vista : Form
    {
        public vista()
        {
            InitializeComponent();
        }

        private void vista_Load(object sender, EventArgs e)
        {
            pictureBox1.Image = Image.FromFile(@"C:\Users\walke\source\repos\joob\logoem.gif");
            pictureBox1.Dock = DockStyle.Fill;
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.Black;
            button1.FlatStyle = FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 0;
            button1.BackColor = Color.Black;   // o el color de tu fondo
            button1.ForeColor = Color.White;   // color del texto


        }

        private void vista_Resize(object sender, EventArgs e)
        {
            button1.Left = (this.ClientSize.Width - button1.Width) / 2;
            button1.Top = this.ClientSize.Height - button1.Height - 20; // 20 = margen abajo
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Crea_Tu_Cuenta cr = new Crea_Tu_Cuenta();
            cr.Show();
            this.Hide();
        }

        private void vista_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
