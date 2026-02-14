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
    public partial class PersonalPlantilla : Form
    {
        public PersonalPlantilla()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string[] arregloCadenas = { "EMPLEADO 1 : JUAN VELASCO ALVARADO", "EMPLEADO 2: MARIO CESAR VARGAS ACUÑA", "EMPLEADO 3: PETER GONZALES MALDINI", "EMPLEADO 4: ROSANGELA ESPINOZA" };

            string textoArreglo = string.Join(Environment.NewLine, arregloCadenas);

            label1.Text = textoArreglo;
        }

        private void button1_Click(object sender, EventArgs e)
        {

            string[] arregloCadenas = { "EMPLEADO 1 : JUAN VELASCO ALVARADO - 2015", "EMPLEADO 2: MARIO CESAR VARGAS ACUÑA - 2018", "EMPLEADO 3: PETER GONZALES MALDINI - 2016", "EMPLEADO 4: ROSANGELA ESPINOZA - 2017" };

            int cantidadEmpleados = arregloCadenas.Length;

            string[,,] matrizEmpleados = new string[arregloCadenas.Length, 3, 2];
            for (int i = 0; i < arregloCadenas.Length; i++)
            {
                string[] partes = arregloCadenas[i].Split(':');
                string[] empleadoAño = partes[1].Split('-');
                matrizEmpleados[i, 0, 0] = partes[0].Trim(); 
                matrizEmpleados[i, 1, 0] = empleadoAño[0].Trim(); 
                matrizEmpleados[i, 2, 0] = empleadoAño[1].Trim(); 
                matrizEmpleados[i, 0, 1] = "Nombre y apellido";
                matrizEmpleados[i, 1, 1] = "Año de ingreso";
            }

            // Mostrar resultados en el label2
            label2.Text = $"Cantidad de empleados: {cantidadEmpleados}{Environment.NewLine}";

            label2.Text += "Matriz de empleados:" + Environment.NewLine;
            for (int i = 0; i < matrizEmpleados.GetLength(0); i++)
            {
                for (int j = 0; j < matrizEmpleados.GetLength(1); j++)
                {
                    label2.Text += matrizEmpleados[i, j, 0] + "\t";
                }
                label2.Text += Environment.NewLine;
            }

        }

    }
}
