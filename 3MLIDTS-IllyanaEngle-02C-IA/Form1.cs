using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3MLIDTS_IllyanaEngle_02C_IA
{
    public partial class Practica2IA : Form
    {
        public Practica2IA()
        {
            InitializeComponent();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text;
            string edadTexto = txtEdad.Text;
            int edad;

            if(string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(edadTexto)) 
             {

                MessageBox.Show("Debes llenar todos los campos", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if(!int.TryParse(txtEdad.Text, out edad))
            {
                MessageBox.Show("La edad debe ser un numero", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);    
            }
            else
            {
                MessageBox.Show($"Hola {nombre}, tienes {edad} años", "Datos recibidos",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Presionaste el boton cancelar, la ventana se cerrara",
                "Cerrar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            this.Close();
        }
    }
}
