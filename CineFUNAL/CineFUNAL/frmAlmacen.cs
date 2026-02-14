using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace CineFUNAL
{
    public partial class frmAlmacen : Form
    {
        public frmAlmacen()
        {
            InitializeComponent();
        }
        int posicion;

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (txtCostoPublic.Text != string.Empty)
            {
                dataGridView1.Rows.Add(cboxCodigo.Text, cboxProducto.Text, txtPrecioNeto.Text, txtCostoUnit.Text, txtCostoAgregado.Text, txtCostoPublic.Text);
                cboxCodigo.Text = string.Empty;
                cboxProducto.Text = string.Empty;
                txtCantidad.Clear();
                txtPrecioNeto.Clear();
                txtPrecioNeto.Enabled = false;
                txtIGV.Clear();
                txtTotal.Clear();
                txtCostoUnit.Clear();
                txtCostoAgregado.Clear();
                cboxPromocion.Text = string.Empty;
                txtCostoPublic.Clear();
                btnEditar.Enabled = false;
                btnEliminar.Enabled = false;
            }
            else
            {
                MessageBox.Show("Llenar datos.", "Aviso del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        public void Limpiar()
        {
            cboxCodigo.Text = string.Empty;
            cboxProducto.Text = string.Empty;
            txtCantidad.Clear();
            txtPrecioNeto.Clear();
            txtPrecioNeto.Enabled = false;
            txtIGV.Clear();
            txtTotal.Clear();
            txtCostoUnit.Clear();
            txtCostoAgregado.Clear();
            cboxPromocion.Text = string.Empty;
            txtCostoPublic.Clear();
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboxCodigo.Text == "01 - GASEOSAS")
            {
                cboxProducto.Items.Clear();
                cboxProducto.Items.Add("COCA COLA");
                cboxProducto.Items.Add("COCA COLA (SIN AZUCAR)");
                cboxProducto.Items.Add("FANTA");
                cboxProducto.Items.Add("FANTA (SIN AZUCAR)");
                cboxProducto.Items.Add("INKA COLA");
                cboxProducto.Items.Add("INKA COLA (SIN AZUCAR)");
            }
            else if (cboxCodigo.Text == "02 - CANCHITAS")
            {
                cboxProducto.Items.Clear();
                cboxProducto.Items.Add("CANCHITA DULCE");
                cboxProducto.Items.Add("CANCHITA SALADA");
                cboxProducto.Items.Add("CANCHITA MIXTA");
            }
            else if (cboxCodigo.Text == "03 - DULCES")
            {
                cboxProducto.Items.Clear();
                cboxProducto.Items.Add("NACHOS");
                cboxProducto.Items.Add("HOT DOG");
                cboxProducto.Items.Add("DULCES");
            }
        }

        private void comboBox3_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (comboBox3.Text == "AREQUIPA")
            {
                string[] opcionesArequipa = { "Aventura Plaza Arequipa", "Arequipa Center", "Arequipa Mall Plaza" };
                comboBox4.Items.Clear();
                comboBox4.Items.AddRange(opcionesArequipa);
                comboBox4.Enabled = true;
                comboBox4.Text = string.Empty;
                cboxCodigo.Enabled = false;
                cboxProducto.Enabled = false;
                txtCantidad.Enabled = false;

            }
            else if (comboBox3.Text == "LIMA")
            {
                string[] opcionesLima = { "Angamos", "Gamarra", "Jockey Plaza" };
                comboBox4.Items.Clear();
                comboBox4.Items.AddRange(opcionesLima);
                comboBox4.Enabled = true;
                comboBox4.Text = string.Empty;
                cboxCodigo.Enabled = false;
                cboxProducto.Enabled = false;
                txtCantidad.Enabled = false;
            }
            else if (comboBox3.Text == "TRUJILLO")
            {
                string[] opcionesTrujillo = { "MallPlaza Trujillo", "Real Plaza", "Trujillo Centro" };

                comboBox4.Items.Clear();
                comboBox4.Items.AddRange(opcionesTrujillo);
                comboBox4.Enabled = true;
                comboBox4.Text = string.Empty;
                cboxCodigo.Enabled = false;
                cboxProducto.Enabled = false;
                txtCantidad.Enabled = false;
            }
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 32 & e.KeyChar <= 47) || (e.KeyChar >= 58 & e.KeyChar <= 255))
            {
                e.Handled = true;
                return;
            }
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {
                if (txtCantidad.Text != string.Empty)
                {
                    if (txtPrecioNeto.Text != string.Empty)
                    {
                        double cantidad = 0, precioNeto = 0, total = 0, igv = 0, precioUnit = 0; ;
                        cantidad = Convert.ToDouble(txtCantidad.Text);
                        precioNeto = Convert.ToDouble(txtPrecioNeto.Text);
                        igv = precioNeto * (Convert.ToDouble(txtIGV.Text) / 100);
                        total = precioNeto + igv;
                        precioUnit = (precioNeto + igv) / cantidad;
                        precioUnit = Math.Round((precioNeto + igv) / cantidad, 2);
                        txtTotal.Text = total.ToString();
                        txtCostoUnit.Text = precioUnit.ToString();
                        txtCostoAgregado.Text = (precioUnit * 2).ToString();
                        txtCostoPublic.Text = txtCostoAgregado.Text;
                    }
                }
            }
        }

        private void btnSalirGeneral_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSalirLogin_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboxProducto.Text == "COCA COLA")
            {
                txtIGV.Text = "1";
                txtCantidad.Focus();
            }
            else if (cboxProducto.Text == "COCA COLA (SIN AZUCAR)")
            {
                txtIGV.Text = "1";
                txtCantidad.Focus();
            }
            else if (cboxProducto.Text == "FANTA")
            {
                txtIGV.Text = "0.2";
                txtCantidad.Focus();
            }
            else if (cboxProducto.Text == "FANTA (SIN AZUCAR)")
            {
                txtIGV.Text = "0.2";
                txtCantidad.Focus();
            }
            else if (cboxProducto.Text == "INKA COLA")
            {
                txtIGV.Text = "0.3";
                txtCantidad.Focus();
            }
            else if (cboxProducto.Text == "INKA COLA (SIN AZUCAR)")
            {
                txtIGV.Text = "0.3";
                txtCantidad.Focus();
            }
            else if (cboxProducto.Text == "CANCHITA DULCE")
            {
                txtIGV.Text = "0.03";
                txtCantidad.Focus();
            }
            else if (cboxProducto.Text == "CANCHITA SALADA")
            {
                txtIGV.Text = "0.03";
                txtCantidad.Focus();
            }
            else if (cboxProducto.Text == "CANCHITA MIXTA")
            {
                txtIGV.Text = "0.03";
                txtCantidad.Focus();
            }
            else if (cboxProducto.Text == "NACHOS")
            {
                txtIGV.Text = "0.05";
                txtCantidad.Focus();
            }
            else if (cboxProducto.Text == "HOT DOG")
            {
                txtIGV.Text = "0.05";
                txtCantidad.Focus();
            }
            else if (cboxProducto.Text == "DULCES")
            {
                txtIGV.Text = "0.05";
                txtCantidad.Focus();
            }
        }

        private void txtCantidad_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 32 & e.KeyChar <= 47) || (e.KeyChar >= 58 & e.KeyChar <= 255))
            {
                e.Handled = true;
                return;
            }
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {
                if (txtCantidad.Text != string.Empty)
                {
                    txtPrecioNeto.Enabled = true;
                    txtPrecioNeto.Focus();
                }
            }
        }

        private void cboPromocion_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboxPromocion.Text == "Habilitado")
            {
                double precio = 0, desc = 0;
                precio = Convert.ToDouble(txtCostoAgregado.Text);
                desc = precio * 0.75;
                txtCostoPublic.Text = (desc).ToString();
            }
            else if (cboxPromocion.Text == "No-Habilitado")
            {
                txtCostoPublic.Text = txtCostoAgregado.Text;
            }
        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox4.Text != string.Empty)
            {
                cboxCodigo.Enabled = true;
                cboxProducto.Enabled = true;
                txtCantidad.Enabled = true;
                Limpiar();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("¿Desea Eliminar?", "Aviso del Sistema", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            if (result == DialogResult.OK)
            {
                dataGridView1.Rows.RemoveAt(posicion);
                btnEditar.Enabled = false;
                btnEliminar.Enabled = false;
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            posicion = dataGridView1.CurrentRow.Index;
            btnEliminar.Enabled = true;
            btnEditar.Enabled = true;
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (txtCostoPublic.Text != string.Empty)
            {
                dataGridView1[0, posicion].Value = cboxCodigo.Text;
                dataGridView1[1, posicion].Value = cboxProducto.Text;
                dataGridView1[2, posicion].Value = txtPrecioNeto.Text;
                dataGridView1[3, posicion].Value = txtCostoUnit.Text;
                dataGridView1[4, posicion].Value = txtCostoAgregado.Text;
                dataGridView1[5, posicion].Value = txtCostoPublic.Text;
                btnEditar.Enabled = false;
                btnEliminar.Enabled = false;
                Limpiar();
            }
            else
            {
                MessageBox.Show("Llenar datos.", "Aviso del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
    
