using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CineFUNAL
{
    public partial class FrmCartelera : Form
    {
        public FrmCartelera()
        {
            InitializeComponent();
        }
        public FrmCartelera(ComboBox cbo)
        {
            InitializeComponent();
             cbox = cbo;
        }
        ComboBox cbox;
        int i = 1;
        private void LimpiarFormulario()
        {
            txtCodigo.Text = "";
            txtNuevaPeli.Text = "";
            cboxCategoria.SelectedItem = null;
            cboxFormato.SelectedItem = null;
            txtDuracion.Text = "";
            cboxHora.SelectedItem = null;
            dtpFecha.Value = DateTime.Now;
        }
        private void FrmCartelera_Load(object sender, EventArgs e)
        {
            txtNuevaPeli.Focus();
        }

        private void btnRegistrarCartelera_Click(object sender, EventArgs e)
        {
            if(txtCodigo.Text == string.Empty|| txtNuevaPeli.Text == string.Empty||cboxCategoria.Text == string.Empty||cboxFormato.Text == string.Empty||txtDuracion.Text == string.Empty||cboxHora.Text == string.Empty)
            {
                MessageBox.Show("LLenar datos","Aviso del sistema",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
            else
            {
                dataGridView1.Rows.Add(txtCodigo.Text, txtNuevaPeli.Text, cboxCategoria.Text, cboxFormato.Text, txtDuracion.Text, cboxHora.Text, dtpFecha.Text);
                cbox.Items.Add(txtNuevaPeli.Text);
                if (dataGridView1.Rows.Count >= 3)
                {
                    btncargar.Enabled = true;
                    btnguardar.Enabled = true;
                    btnordenar.Enabled = true;
                }
                LimpiarFormulario();
                txtCodigo.Text = (i+1).ToString();
            }
        }

        private void btnEditarCartelera_Click(object sender, EventArgs e)
        {
            if (txtCodigo.Text == string.Empty || txtNuevaPeli.Text == string.Empty || cboxCategoria.Text == string.Empty || cboxFormato.Text == string.Empty || txtDuracion.Text == string.Empty || cboxHora.Text == string.Empty)
            {
                MessageBox.Show("LLenar datos", "Aviso del sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                DataGridViewRow row = dataGridView1.CurrentRow;
                if (row == null)
                {
                    return;
                }
                row.Cells[0].Value = txtCodigo.Text;
                row.Cells[1].Value = txtNuevaPeli.Text;
                row.Cells[2].Value = cboxCategoria.SelectedItem.ToString();
                row.Cells[3].Value = cboxFormato.SelectedItem.ToString();
                row.Cells[4].Value = txtDuracion.Text;
                row.Cells[5].Value = cboxHora.SelectedItem.ToString();
                row.Cells[6].Value = dtpFecha.Text;

                txtCodigo.Text = "";
                txtNuevaPeli.Text = "";
                cboxCategoria.Text = "";
                cboxFormato.Text = "";
                txtDuracion.Text = "";
                cboxHora.Text = "";
                dtpFecha.Text = "";
            }
        }

        private void btEliminar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow filaSeleccionada = dataGridView1.SelectedRows[0];
                dataGridView1.Rows.Remove(filaSeleccionada);
                dataGridView1.ClearSelection();
            }
        }

        private void txtCodigo_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            var row = (sender as DataGridView).CurrentRow;
            txtCodigo.Text = row.Cells[0].Value.ToString();
            txtNuevaPeli.Text = row.Cells[1].Value.ToString();
            cboxCategoria.Text = row.Cells[2].Value.ToString();
            cboxFormato.Text = row.Cells[3].Value.ToString();
            txtDuracion.Text = row.Cells[4].Value.ToString();
            cboxHora.Text = row.Cells[5].Value.ToString();
            dtpFecha.Text = row.Cells[6].Value.ToString();
        }

        private void btnguardar_Click(object sender, EventArgs e)
        {
            SaveFileDialog dialogoGuardar = new SaveFileDialog();
            dialogoGuardar.Filter = "Archivos de texto (*.txt)|*.txt";

            if (dialogoGuardar.ShowDialog() == DialogResult.OK)
            {
                string rutaArchivo = dialogoGuardar.FileName;
                GuardarRegistrosEnArchivo(rutaArchivo);
            }
        }

        private void GuardarRegistrosEnArchivo(string rutaArchivo)
        {
            using (StreamWriter sw = new StreamWriter(rutaArchivo))
            {
                foreach (DataGridViewRow fila in dataGridView1.Rows)
                {
                    foreach (DataGridViewCell celda in fila.Cells)
                    {
                        if (celda.Value != null)
                        {
                            sw.Write(celda.Value.ToString() + "\t");
                        }
                        else
                        {
                            sw.Write("\t");
                        }
                    }
                    sw.WriteLine();
                }
            }

            MessageBox.Show("Registros guardados exitosamente.");
        }

        private void btncargar_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialogoAbrir = new OpenFileDialog();
            dialogoAbrir.Filter = "Archivos de texto (*.txt)|*.txt";

            if (dialogoAbrir.ShowDialog() == DialogResult.OK)
            {
                string rutaArchivo = dialogoAbrir.FileName;
                CargarRegistrosDesdeArchivo(rutaArchivo);
            }
        }
        private void CargarRegistrosDesdeArchivo(string rutaArchivo)
        {
            dataGridView1.Rows.Clear();

            if (File.Exists(rutaArchivo))
            {
                using (StreamReader sr = new StreamReader(rutaArchivo))
                {
                    string linea;
                    while ((linea = sr.ReadLine()) != null)
                    {
                        string[] datos = linea.Split('\t');
                        dataGridView1.Rows.Add(datos);
                    }
                }

                MessageBox.Show("Datos cargados correctamente.");
            }
            else
            {
                MessageBox.Show("El archivo no existe.");
            }
        }

        private void btnordenar_Click(object sender, EventArgs e)
        {
            OrdenarRegistros();
        }
        private void OrdenarRegistros()
        {
            for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
            {
                for (int j = 0; j < dataGridView1.Rows.Count - i - 1; j++)
                {
                    int codigo1 = Convert.ToInt32(dataGridView1.Rows[j].Cells[0].Value);
                    int codigo2 = Convert.ToInt32(dataGridView1.Rows[j + 1].Cells[0].Value);
                    if (codigo1 > codigo2)
                    {
                        dataGridView1.Rows[j].Selected = true;
                        dataGridView1.Rows[j + 1].Selected = true;
                        dataGridView1.CurrentCell = dataGridView1.Rows[j].Cells[0];
                        dataGridView1.Rows[j].Selected = false;
                        dataGridView1.Rows[j + 1].Selected = false;

                        string codigoTemp = dataGridView1.Rows[j].Cells[0].Value.ToString();
                        string peliculaTemp = dataGridView1.Rows[j].Cells[1].Value.ToString();
                        string categoriaTemp = dataGridView1.Rows[j].Cells[2].Value.ToString();
                        string formatoTemp = dataGridView1.Rows[j].Cells[3].Value.ToString();
                        string duracionTemp = dataGridView1.Rows[j].Cells[4].Value.ToString();
                        string horaTemp = dataGridView1.Rows[j].Cells[5].Value.ToString();
                        string fechaTemp = dataGridView1.Rows[j].Cells[6].Value.ToString();

                        dataGridView1.Rows[j].Cells[0].Value = dataGridView1.Rows[j + 1].Cells[0].Value;
                        dataGridView1.Rows[j].Cells[1].Value = dataGridView1.Rows[j + 1].Cells[1].Value;
                        dataGridView1.Rows[j].Cells[2].Value = dataGridView1.Rows[j + 1].Cells[2].Value;
                        dataGridView1.Rows[j].Cells[3].Value = dataGridView1.Rows[j + 1].Cells[3].Value;
                        dataGridView1.Rows[j].Cells[4].Value = dataGridView1.Rows[j + 1].Cells[4].Value;
                        dataGridView1.Rows[j].Cells[5].Value = dataGridView1.Rows[j + 1].Cells[5].Value;
                        dataGridView1.Rows[j].Cells[6].Value = dataGridView1.Rows[j + 1].Cells[6].Value;

                        dataGridView1.Rows[j + 1].Cells[0].Value = codigoTemp;
                        dataGridView1.Rows[j + 1].Cells[1].Value = peliculaTemp;
                        dataGridView1.Rows[j + 1].Cells[2].Value = categoriaTemp;
                        dataGridView1.Rows[j + 1].Cells[3].Value = formatoTemp;
                        dataGridView1.Rows[j + 1].Cells[4].Value = duracionTemp;
                        dataGridView1.Rows[j + 1].Cells[5].Value = horaTemp;
                        dataGridView1.Rows[j + 1].Cells[6].Value = fechaTemp;
                    }
                }
            }

            MessageBox.Show("Registros ordenados correctamente.");
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void btnSalirAlmacen_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}


