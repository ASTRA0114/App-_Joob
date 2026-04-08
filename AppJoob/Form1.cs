using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace joob
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void CentrarPanel()
        {
            panel1.Left = (this.ClientSize.Width - panel1.Width) / 2;
            panel1.Top = (this.ClientSize.Height - panel1.Height) / 2;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CentrarPanel();
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            CentrarPanel();
            this.Text = "Joob";
        }

        
        private void button1_Click_1(object sender, EventArgs e)
        {

              
            int longitudUsuario = txtUsuario.Text.Length;

            
            
            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                MessageBox.Show("Ingresa un nombre de Usuario.");
                return;

            }

            if (longitudUsuario > 0)
                {
                      if (txtUsuario.Text.Contains(" "))
                    {
                        MessageBox.Show("El usuario no debe tener espacios en blanco.");
                        return;
                    }
                }

            




            string correoo = txtCorreo.Text;
            int contador = 0;
            int contp = 0;

            if (string.IsNullOrWhiteSpace(txtCorreo.Text))
            {
                MessageBox.Show("Ingresa un correo electronico");
                return;
            }

            if (txtCorreo.Text.Contains(" "))
            {
                MessageBox.Show("El correo no debe tener espacios en blanco.");
                return;
            }


            for (int i = 0; i < correoo.Length; i++)
            {
                if (correoo[i] == '@')
                {
                    contador++;
                }
                if (correoo[i] == '.')
                {
                    contp++;
                }
            }
            if(contador > 1){
                MessageBox.Show("Ese no es un correo electronico valido.");
                return;
            }
            if (contp > 1)
            {
                MessageBox.Show("Ese no es un correo electronico valido.");
                return;
            }
            if (contador == 0)
            {
                MessageBox.Show("Ese no es un correo electronico valido.");
                return;
            }
            if (contp == 0)
            {
                MessageBox.Show("Ese no es un correo electronico valido.");
                return;
            }



            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Ingresa una contraseña.");
                return;
            }
            
            string contra = txtPassword.Text;
            if(contra.Length < 8)
            {
                MessageBox.Show("La contraseña Debe tener por lo menos 8 caracteres");
                return;
            }

            if (txtPassword.Text.Contains(" "))
                {
                    MessageBox.Show("La contraseña no debe tener espacios");
                    return;

                }

            string nombre = txtUsuario.Text;
            string correo = txtCorreo.Text;
            string contraa = txtPassword.Text;

            conexion bd = new conexion();

           


            int ex = bd.ExisteUsuario(correo);

            if (ex == 0)
            {
                MessageBox.Show("Este usuario aún no tiene una cuenta");
                return;
            }
            else if (ex >= 2)
            {

                MessageBox.Show("Este correo ya tiene una cuenta.");
                return;
            }
            else
            {



                int resultado = bd.RegistrarUsuario(nombre, correo, contraa);
                MessageBox.Show("¡Registrado con exito!");
            }


        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {
            Crea_Tu_Cuenta cu = new Crea_Tu_Cuenta();
            cu.Show();
            this.Hide();
        }
    }
}
