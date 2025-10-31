using SistemaUsuarios.Clases;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SistemaUsuarios.Formularios;

namespace SistemaUsuarios.Formularios
{
    public partial class frmRecuperarContraseña : Form
    {
        private string codigoGenerado = "";
        private DataRow usuarioRecuperado;
        public frmRecuperarContraseña()
        {
            InitializeComponent();
            btnConfirmar.Enabled = false;
        }
        private void btnEnviarCodigo_Click(object sender, EventArgs e)
        {
            string correo = txtCorreo.Text.Trim();

            if (string.IsNullOrEmpty(correo))
            {
                MessageBox.Show("Por favor ingrese su correo electrónico.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Buscar usuario por correo
            usuarioRecuperado = UsuarioDAL.ObtenerUsuarioPorCorreo(correo);

            if (usuarioRecuperado == null)
            {
                MessageBox.Show("No existe una cuenta asociada a ese correo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Simular envío de código
            Random rnd = new Random();
            codigoGenerado = rnd.Next(100000, 999999).ToString();

            MessageBox.Show($"Código simulado: {codigoGenerado}", "Código de verificación");
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            if (usuarioRecuperado == null)
            {
                MessageBox.Show("Debe ingresar su correo y solicitar el código primero.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (txtCodigo.Text.Trim() != codigoGenerado)
            {
                MessageBox.Show("El código ingresado no es correcto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (txtNuevaContraseña.Text != txtConfirmarContraseña.Text)
            {
                MessageBox.Show("Las contraseñas no coinciden.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string nuevaPass = txtNuevaContraseña.Text.Trim();

            if (string.IsNullOrEmpty(nuevaPass))
            {
                MessageBox.Show("Debe ingresar una nueva contraseña.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Actualizar en la base de datos
            bool actualizado = UsuarioDAL.ActualizarContraseña(
                Convert.ToInt32(usuarioRecuperado["ID"]),
                nuevaPass
            );

            if (actualizado)
            {
                MessageBox.Show("Contraseña actualizada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Error al actualizar la contraseña.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTest_Click(object sender, EventArgs e)
        {
            string codigoIngresado = txtCodigo.Text.Trim();

            if (string.IsNullOrEmpty(codigoIngresado))
            {
                MessageBox.Show("Ingrese el código de verificación.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnConfirmar.Enabled = false;
                return;
            }

            if (string.IsNullOrEmpty(codigoGenerado))
            {
                MessageBox.Show("Primero debe generar un código con 'Enviar código'.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnConfirmar.Enabled = false;
                return;
            }

            if (codigoIngresado == codigoGenerado)
            {
                MessageBox.Show("Código correcto. Puede continuar.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnConfirmar.Enabled = true; // ✅ habilitamos Confirmar Cambios
            }
            else
            {
                MessageBox.Show("Código incorrecto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnConfirmar.Enabled = false; // ❌ mantenemos deshabilitado
            }
        }

    }
}
    

