using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3MLIDTS_JesusCoutiño_Practica3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Datos limpiados exitosamente.");
            //Otros métodos para limpiar
            //txtCel.Text = "0.0";
            //txtFah.Text = "0.0";
            //txtKelv.Text = "0.0";
            txtCel.Clear();
            txtFah.Clear();
            txtKelv.Clear();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (txtCel.Text != "" || txtFah.Text != "" || txtKelv.Text != "")
            {
                MessageBox.Show("Calculos realizados exitosamente");
                if (!string.IsNullOrEmpty(txtCel.Text))
                {
                    MessageBox.Show("Se ingresaron datos en Celsius");
                    //Obtenemos el valor del textBox celsius y se convierte de string a float
                    float Celsius = float.Parse(txtCel.Text);
                    //Realizamos calculos y los pasamos a los otros txt
                    float Fahrenheit = (Celsius * 9.0f / 5.0f) + 32;
                    txtFah.Text = Fahrenheit.ToString();
                    float Kelvin = (Celsius + 273.15f);
                    txtKelv.Text = Kelvin.ToString();
                }
                else if (!string.IsNullOrEmpty(txtFah.Text))
                {
                    MessageBox.Show("Se ingresaron datos en Fahrenheit");
                    float Fahrenheit = float.Parse(txtFah.Text);
                    float Celsius = (Fahrenheit - 32) * 5.0f / 9.0f;
                    txtCel.Text = Celsius.ToString();
                    float Kelvin = (Fahrenheit + 273.15f);
                    txtKelv.Text = Kelvin.ToString();
                }
                else if (!string.IsNullOrEmpty(txtKelv.Text))
                {
                    MessageBox.Show("Se ingresaron datos en Kelvin");
                    float Kelvin = float.Parse(txtKelv.Text);
                    float Celsius = (Kelvin - 273.15f);
                    txtCel.Text = Celsius.ToString();
                    float Fahrenheit = (Kelvin - 273.15f) * 1.8f + 32.0f;
                    txtFah.Text = Fahrenheit.ToString();
                }
            }
            else
            {
                MessageBox.Show("No hay valores ingresados, ingrese alguno."); 
            }
        }
    }
}
