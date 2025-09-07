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

namespace _3MLIDTS_AlexConde_04IA
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
         // Limpia todos los TextBox del formulario
    foreach (Control ctrl in this.Controls)
            {
                if (ctrl is TextBox tb)
                {
                    tb.Clear();
                }
            }

            // Reinicia los RadioButton de género
            rbFemenino.Checked = false;
            rbMasculino.Checked = false;

            // Establece el foco en el primer campo
            tbNombre.Focus();

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = tbNombre.Text.Trim();
            string apellido = tbApellido.Text.Trim();
            string edad = tbEdad.Text.Trim();
            string estatura = tbEstatura.Text.Trim(); 
            string telefono = tbTelefono.Text.Trim();

            string genero = "";
            if (rbFemenino.Checked)
            {
                genero = "Femenino";
            }
            else if (rbMasculino.Checked)
            {
                genero = "Masculino";
            }

            // Validación de campos vacíos
            if (!string.IsNullOrWhiteSpace(nombre) &&
                !string.IsNullOrWhiteSpace(apellido) &&
                !string.IsNullOrWhiteSpace(estatura) &&
                !string.IsNullOrWhiteSpace(telefono) &&
                !string.IsNullOrWhiteSpace(edad))
            {
                // Formateo de datos
                string datos = $"Nombre: {nombre}\r\nApellidos: {apellido}\r\nEstatura: {estatura}\r\nTeléfono: {telefono}\r\nEdad: {edad}\r\nGénero: {genero}";

                // Mostrar datos al usuario
                MessageBox.Show(datos, "Información de registro", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Ruta del archivo
                string ruta = @"C:\Users\Alex Conde\Desktop\charlilalo\Edwin1.txt"; // mejora: extensión .txt

                try
                {
                    using (StreamWriter writer = new StreamWriter(ruta, true))
                    {
                        writer.WriteLine();
                        writer.WriteLine(datos);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al guardar el archivo:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Información incompleta. Por favor, llena todos los campos.", "Registro incompleto", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is TextBox tb)
                {
                    tb.Clear();
                }
            }

        }
    }
}
