using CineFUNAL.BLL;
using CineFUNAL.DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CineFUNAL
{
    public partial class frmUsuario : Form
    {
        public frmUsuario()
        {
            InitializeComponent();
        }

        private void frmUsuario_Load(object sender, EventArgs e)
        {
            txtNombre.Focus();
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            Conexion conexion = new Conexion();
            Usuario usuario = new Usuario();
            conexion.BuscarUsuario(usuario,txtNombre.Text);
            if (txtNombre.Text != string.Empty) // estructura anidada ----------------
            {
                if (usuario.User == txtNombre.Text)
                {
                    if (usuario.Password == txtContraseña.Text)
                    {
                        frmGeneral frmGeneral = new frmGeneral(txtNombre.Text);
                        frmGeneral.ShowDialog();
                        txtNombre.Clear();
                        txtContraseña.Clear();
                    }
                    else
                    {
                        if (txtContraseña.Text == string.Empty)
                        {
                            MessageBox.Show("Llenar contraseña", "Aviso del sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Contraseña incorrecta", "Aviso del sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Usuario no existente.", "Aviso del sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnRegistrar.Visible = true;
                }
            }
            else
            {
                MessageBox.Show("Llenar nombre de usuario", "Aviso del sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }// ---------------------------------------------------------
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            frmRegistro registro = new frmRegistro();
            registro.ShowDialog();
            txtNombre.Clear();
            txtContraseña.Clear();
        }

        private void btnSalirLogin_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnVer_MouseMove(object sender, MouseEventArgs e)
        {
            txtContraseña.PasswordChar = '\0';
        }

        private void btnVer_MouseLeave(object sender, EventArgs e)
        {
            txtContraseña.PasswordChar = '*';
        }

        private void txtContraseña_TextChanged(object sender, EventArgs e)
        {
            txtContraseña.PasswordChar = '*';
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmAlmacen frmAlmacen = new frmAlmacen();
            frmAlmacen.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            frmGeneral frmGeneral = new frmGeneral(txtNombre.Text);
            frmGeneral.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            PersonalPlantilla PersonalPlantilla = new PersonalPlantilla();
            PersonalPlantilla.ShowDialog();
        }
    }
}
