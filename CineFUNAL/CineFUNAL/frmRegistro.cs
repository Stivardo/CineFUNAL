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
    public partial class frmRegistro : Form
    {
        public frmRegistro()
        {
            InitializeComponent();
        }
        public frmRegistro(string Usuario)
        {
            InitializeComponent();
            User = Usuario;
        }
        string User;
        int IdUser;
        private void frmRegistro_Load(object sender, EventArgs e)
        {
            if (User != string.Empty)
            {
                btnGuardar.Visible = false;
                txtNombre.Text = User;
                Usuario usuario = new Usuario();
                Conexion conexion = new Conexion();
                conexion.BuscarUsuario(usuario,txtNombre.Text);
                IdUser = usuario.IdUser;
                txtNombre.Text = usuario.User;
                txtContraseña.Text = usuario.Password;
                txtTelefono.Text = usuario.Telefono;
                txtDNI.Text = usuario.DNI;
                txtCorreo.Text = usuario.Correo;
                if (usuario.Genero == "F")
                {
                    rdFemenino.Checked = true;
                }
                else if(usuario.Genero == "M")
                {
                    rdMasculino.Checked = true;
                }
                else if (usuario.Genero == "Otro")
                {
                    rdOtro.Checked = true;
                }
            }
            if(txtNombre.Text == string.Empty)
            {
                btnGuardar.Visible = true;
                btnModificar.Visible = false;
                btnActualizar.Visible = false;
                txtNombre.Enabled = true;
                txtContraseña.Enabled = true;
                txtCorreo.Enabled = true;
                txtDNI.Enabled = true;
                txtTelefono.Enabled = true;
                gboxGenero.Enabled = true;
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Usuario usuario = new Usuario();
            Conexion conexion = new Conexion();
            conexion.BuscarUsuario(usuario, txtNombre.Text);
            if (usuario.User == txtNombre.Text) // if
            {
                MessageBox.Show("El usuario ya esta registrado", "Aviso del sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else // else
            {
                if (txtContraseña.Text == string.Empty)
                {
                    MessageBox.Show("Llenar contraseña", "Aviso del sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    usuario.User = txtNombre.Text;
                    usuario.Password = txtContraseña.Text;
                    usuario.Telefono = txtTelefono.Text;
                    usuario.DNI = txtDNI.Text;
                    usuario.Correo = txtCorreo.Text;
                    if (rdFemenino.Checked == true)
                    {
                        usuario.Genero = "F";
                    }
                    else if (rdMasculino.Checked == true) // else if
                    {
                        usuario.Genero = "M";
                    }
                    else if (rdOtro.Checked == true)
                    {
                        usuario.Genero = "Otro";
                    }
                    conexion.GuardarUsuario(usuario);
                    MessageBox.Show("Usuario guardado", "Aviso del sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtNombre.Clear();
                    txtContraseña.Clear();
                    this.Close();
                }
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("¡Deseas modificar la información?.", "Aviso del sistema", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (result == DialogResult.Yes)
            {
                txtContraseña.Enabled = true;
                txtCorreo.Enabled = true;
                txtDNI.Enabled = true;
                txtTelefono.Enabled = true;
                gboxGenero.Enabled = true;
                btnModificar.Enabled = false;
                btnActualizar.Enabled = true;
                txtContraseña.Focus();
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            Usuario usuario = new Usuario();
            Conexion conexion = new Conexion();
            usuario.User = txtNombre.Text;
            usuario.Password = txtContraseña.Text;
            usuario.Telefono = txtTelefono.Text;
            usuario.DNI = txtDNI.Text;
            usuario.Correo = txtCorreo.Text;
            if (rdFemenino.Checked == true)
            {
                usuario.Genero = "F";
            }
            else if (rdMasculino.Checked == true) // else if
            {
                usuario.Genero = "M";
            }
            else if (rdOtro.Checked == true)
            {
                usuario.Genero = "Otro";
            }
            conexion.Actualizar(usuario,IdUser);
            this.Close();
        }
    }
}
