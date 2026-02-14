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
    public partial class frmGeneral : Form
    {
        public frmGeneral()
        {
            InitializeComponent();
        }
        public frmGeneral(string user)
        {
            InitializeComponent();
            User = user;
        }
        string User;

        private void frmGeneral_Load(object sender, EventArgs e)
        {
            if(User == "ADMIN")
            {
                btnAlmacen.Enabled = true;
                btnAlmacen.Visible = true;
                btnCartelera.Enabled = true;
                btnCartelera.Visible = true;
            }
            btnEditarCartelera.Visible = false;
            gboxCartelera.Enabled = false;
            gboxButacas.Enabled = false;
            gboxProductos.Enabled = false;
            gboxMoneda.Enabled = false;
            gboxNumButaca.Enabled = false;
            dtpFecha.MinDate = DateTime.Today;
            btnMas.Visible = false;
            txtPrecioComestibles.Enabled = false;
            cboxComestible.Enabled = false;
            txtPrecioPeli.Enabled = false;
            txtPrecioPro.Enabled = false;
            txtTotalTotal.Enabled = false;
            txtCantidad.Enabled = false;
            cboxTamañoBebidayComestible.Enabled = false;
        }

        private void btnSalirGeneral_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnUser_Click(object sender, EventArgs e)
        {
            frmRegistro frmRegistro = new frmRegistro(User);
            frmRegistro.ShowDialog();
        }

        private void cboxCiudad_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboxCiudad.Text == "AREQUIPA")
            {
                SelectedCity();
                cboxCine.Items.Add("Aventura Plaza Arequipa");
                cboxCine.Items.Add("Arequipa Center");
                cboxCine.Items.Add("Arequipa Mall Plaza");
            }
            else if (cboxCiudad.Text == "LIMA")
            {
                SelectedCity();
                cboxCine.Items.Add("Angamos");
                cboxCine.Items.Add("Gamarra");
                cboxCine.Items.Add("Jockey Plaza");
            }
            else if (cboxCiudad.Text == "TRUJILLO")
            {
                SelectedCity();
                cboxCine.Items.Add("MallPlaza Trujillo");
                cboxCine.Items.Add("Real Plaza");
                cboxCine.Items.Add("Trujillo Centro");
            }
        }
        public void SelectedCity()
        {
            cboxPelicula.Text = string.Empty;
            cboxHora.Text = string.Empty;
            gboxCartelera.Enabled = false;
            gboxButacas.Enabled = false;
            gboxProductos.Enabled = false;
            gboxMoneda.Enabled = false;
            cboxCine.Text = string.Empty;
            cboxCine.Items.Clear();
        }

        private void cboxCine_SelectedIndexChanged(object sender, EventArgs e)
        {
            gboxCartelera.Enabled = true;
        }

        private void btnRegistrarCartelera_Click(object sender, EventArgs e)
        {
            if (cboxPelicula.Text != string.Empty && cboxHora.Text != string.Empty)
            {
                btnEditarCartelera.Visible = true;
                btnRegistrarCartelera.Visible = false;
                cboxPelicula.Enabled = false;
                cboxHora.Enabled = false;
                dtpFecha.Enabled = false;
                cboxCiudad.Enabled = false;
                cboxCine.Enabled = false;
                gboxButacas.Enabled = true;
            }
        }

        private void btnEditarCartelera_Click(object sender, EventArgs e)
        {
            btnEditarCartelera.Visible = false;
            btnRegistrarCartelera.Visible = true;
            cboxPelicula.Enabled = true;
            cboxHora.Enabled = true;
            dtpFecha.Enabled = true;
            cboxCiudad.Enabled = true;
            cboxCine.Enabled = true;
            gboxButacas.Enabled = false;
        }

        private void cboxPelicula_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboxPelicula.Text == "ANABELL")
            {
                txtSala.Text = "1";
                txtPrecio.Text = "15.00";
                txtDuracion.Text = " 1:45 Hrs. ";
            }
            else if (cboxPelicula.Text == "EL CONJURO")
            {
                txtSala.Text = "2";
                txtPrecio.Text = "10.99";
                txtDuracion.Text = " 2:15 Hrs. ";
            }
            else if (cboxPelicula.Text == "EL ARO")
            {
                txtSala.Text = "3";
                txtPrecio.Text = "27.00";
                txtDuracion.Text = " 1:55 Hrs. ";
            }
            else if (cboxPelicula.Text == "TRANSFORMERS 6")
            {
                txtSala.Text = "4";
                txtPrecio.Text = "24.00";
                txtDuracion.Text = " 2:15 Hrs. ";
            }
            else if (cboxPelicula.Text == "HARRY POTHER 4")
            {
                txtSala.Text = "5";
                txtPrecio.Text = "5.99";
                txtDuracion.Text = " 1:48 Hrs. ";
            }
            else if (cboxPelicula.Text == "SOLTERA , CASADA , VIUDA, DIVORCIADA")
            {
                txtSala.Text = "6";
                txtPrecio.Text = "17.60";
                txtDuracion.Text = " 1:34 Hrs. ";
            }
            else if (cboxPelicula.Text == "RAPIDOS Y FURIOSOS X")
            {
                txtSala.Text = "7";
                txtPrecio.Text = "18.99";
                txtDuracion.Text = " 1:45 Hrs. ";
            }
            else if (cboxPelicula.Text == "MARIO BROSS")
            {
                txtSala.Text = "8";
                txtPrecio.Text = "15.20";
                txtDuracion.Text = " 1:32 Hrs. ";
            }
        }

        private void cboxFormato_SelectedIndexChanged(object sender, EventArgs e)
        {
            gboxNumButaca.Enabled = true;
            cboxFormato.Enabled = false;
        }

        private void btnA1_Click(object sender, EventArgs e)
        {
            btn(btnA1);
        }

        private void btnA2_Click(object sender, EventArgs e)
        {
            btn(btnA2);
        }

        private void btnB1_Click(object sender, EventArgs e)
        {
            btn(btnB1);
        }

        private void btnB2_Click(object sender, EventArgs e)
        {
            btn(btnB2);
        }

        private void btnB3_Click(object sender, EventArgs e)
        {
            btn(btnB3);
        }

        private void btnB4_Click(object sender, EventArgs e)
        {
            btn(btnB4);
        }

        private void btnC1_Click(object sender, EventArgs e)
        {
            btn(btnC1);
        }

        private void btnC2_Click(object sender, EventArgs e)
        {
            btn(btnC2);
        }

        private void btnC3_Click(object sender, EventArgs e)
        {
            btn(btnC3);
        }

        private void btnC4_Click(object sender, EventArgs e)
        {
            btn(btnC4);
        }

        private void btnD1_Click(object sender, EventArgs e)
        {
            btn(btnD1);
        }

        private void btnD2_Click(object sender, EventArgs e)
        {
            btn(btnD2);
        }

        private void btnD3_Click(object sender, EventArgs e)
        {
            btn(btnD3);
        }

        private void btnD4_Click(object sender, EventArgs e)
        {
            btn(btnD4);
        }

        private void btnE1_Click(object sender, EventArgs e)
        {
            btn(btnE1);
        }

        private void btnE2_Click(object sender, EventArgs e)
        {
            btn(btnE2);
        }

        private void btnE3_Click(object sender, EventArgs e)
        {
            btn(btnE3);
        }

        private void btnE4_Click(object sender, EventArgs e)
        {
            btn(btnE4);
        }

        private void btnF1_Click(object sender, EventArgs e)
        {
            btn(btnF1);
        }

        private void btnF2_Click(object sender, EventArgs e)
        {
            btn(btnF2);
        }

        private void btnF3_Click(object sender, EventArgs e)
        {
            btn(btnF3);
        }

        private void btnF4_Click(object sender, EventArgs e)
        {
            btn(btnF4);
        }

        private void btnG1_Click(object sender, EventArgs e)
        {
            btn(btnG1);
        }

        private void btnG2_Click(object sender, EventArgs e)
        {
            btn(btnG2);
        }

        private void btnG3_Click(object sender, EventArgs e)
        {
            btn(btnG3);
        }

        private void btnG4_Click(object sender, EventArgs e)
        {
            btn(btnG4);
        }
        public void btn(Button btn)
        {
            gboxNumButaca.Enabled = false;
            btnEditarCartelera.Visible = false;
            txtButacas.Text = btn.Text;
            if (dataGridView1.Rows.Count <= 4)
            {
                if (dataGridView1.Rows.Count <= 3)
                {
                    btnMas.Visible = true;
                }
                else
                {
                    btnMas.Visible = false;
                }
                gboxProductos.Enabled = true;
                gboxMoneda.Enabled = true;
                btn.Enabled = false;
                MessageBox.Show(""+dataGridView1.Rows.Count);
                dataGridView1.Rows.Add(txtNumTicked.Text, txtSala.Text, cboxPelicula.Text, dtpFecha.Text, cboxHora.Text, txtButacas.Text);
                suma();
            }

        }
        public void suma()
        {
            double pelis = 0,precio = 0;
            pelis = dataGridView1.Rows.Count;
            if (cboxPelicula.Text == "ANABELL")
            {
                precio = 15*pelis;
            }
            else if (cboxPelicula.Text == "EL CONJURO")
            {
                precio = 10.99*pelis;
            }
            else if (cboxPelicula.Text == "EL ARO")
            {
                precio = 27 * pelis;
            }
            else if (cboxPelicula.Text == "TRANSFORMERS 6")
            {
                precio = 24 * pelis;
            }
            else if (cboxPelicula.Text == "HARRY POTHER 4")
            {
                precio = 5.99 * pelis;
            }
            else if (cboxPelicula.Text == "SOLTERA , CASADA , VIUDA, DIVORCIADA")
            {
                precio = 17.60 * pelis;
            }
            else if (cboxPelicula.Text == "RAPIDOS Y FURIOSOS X")
            {
                precio = 18.99 * pelis;
            }
            else if (cboxPelicula.Text == "MARIO BROSS")
            {
                precio = 15.20 * pelis;
            }
            txtPrecioPeli.Text = "S/." + precio.ToString();
        }

        private void btnMas_Click(object sender, EventArgs e)
        {
            gboxNumButaca.Enabled = true;
        }
        public void cboxBebida_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboxTamañoBebidayComestible.Items.Clear();
            TextoBebida();
            cboxBebida.Enabled = false;
            cboxComestible.Enabled = true;
            txtCantidad.Enabled = true;
            cboxTamañoBebidayComestible.Enabled = true;
        }

        private void cboxComestible_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboxTamañoBebidayComestible.Items.Clear();
            TextoComestible();
            cboxTamañoBebidayComestible.Enabled = true;
            txtCantidad.Enabled = true;
            cboxComestible.Enabled = false;
            cboxTamañoBebidayComestible.Text = "";
            txtCantidad.Text = "0";
            txtPrecioComestibles.Text = "";
        }

        public void TextoBebida()
        {
            cboxTamañoBebidayComestible.Items.Add("GRANDE (1.6 L)");
            cboxTamañoBebidayComestible.Items.Add("MEDIANO(1 L)");
            cboxTamañoBebidayComestible.Items.Add("PERSONAL(0.5 L)");
            cboxTamañoBebidayComestible.Items.Add("PERSONAL(0.25 L)");
        }
        public void TextoComestible()
        {
            cboxTamañoBebidayComestible.Items.Add("GRANDE");
            cboxTamañoBebidayComestible.Items.Add("MEDIANO");
            cboxTamañoBebidayComestible.Items.Add("PERSONAL");
        }

        private void cboxTamañoBebidayComestible_SelectedIndexChanged(object sender, EventArgs e)
        {
            double b = 0, c = 0, t = 0, tol = 0, pp;
            int cat = 0;
            switch (cboxBebida.SelectedIndex)
            {
                case 0:
                    b = 4.0;
                    break;
                case 1:
                    b = 5.0;
                    break;
                case 2:
                    b = 6.0;
                    break;
                case 3:
                    b = 7.0;
                    break;
                case 4:
                    b = 8.0;
                    break;
                case 5:
                    b = 9.0;
                    break;
            }
            switch (cboxComestible.SelectedIndex)
            {
                case 0:
                    c = 8.0;
                    break;
                case 1:
                    c = 9.0;
                    break;
                case 2:
                    c = 10.0;
                    break;
                case 3:
                    c = 6.0;
                    break;
                case 4:
                    c = 4.0;
                    break;

            }
            switch (cboxTamañoBebidayComestible.SelectedIndex)
            {
                case 0:
                    t = 2.0;
                    break;
                case 1:
                    t = 1.5;
                    break;
                case 2:
                    t = 1.0;
                    break;
                case 3:
                    t = 0.5;
                    break;
            }

            if (b != 0 && t != 0 && c == 0)
            {
                txtPrecioComestibles.Text = "S/." + Convert.ToString(b * t);
            }
            else
            {
                txtPrecioComestibles.Text = "S/." + Convert.ToString(c * t);
            }
            
            cat = int.Parse(txtCantidad.Text);
            Funciones fu = new Funciones();
            tol = fu.Operacion1(b, c, t, cat);
            
            txtPrecioPro.Text = "S/." + Convert.ToString(tol);
           
            pp = double.Parse(txtPrecio.Text);
            double toto = fu.Operacion2(tol, pp);
            txtTotalTotal.Text = "S/." + Convert.ToString(toto);

            txtCantidad.Enabled = false;
            
        }

        private void txtPrecioPeli_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCartelera_Click(object sender, EventArgs e)
        {
            FrmCartelera frm = new FrmCartelera(cboxPelicula);
            frm.ShowDialog();
        }

        private void btnAlmacen_Click(object sender, EventArgs e)
        {
            frmAlmacen frm = new frmAlmacen();
            frm.ShowDialog();
        }
        
    }

}


