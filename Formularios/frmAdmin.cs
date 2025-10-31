using SistemaUsuarios.Clases;
using System;
using System.Windows.Forms;

namespace SistemaUsuarios.Formularios
{
    public partial class frmAdmin : Form
    {
        // Propiedad para devolver el usuario creado al frmPrincipal
        public Usuario UsuarioCreado { get; private set; }

        public frmAdmin()
        {
            InitializeComponent();
            CargarRoles();
        }

        private void CargarRoles()
        {
            cmbRol.Items.Clear();
            cmbRol.Items.Add("Administrador");
            cmbRol.Items.Add("Usuario");
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Validación básica
            if (string.IsNullOrWhiteSpace(txtUsuario.Text) ||
                string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellido.Text) ||
                string.IsNullOrWhiteSpace(txtCorreo.Text) ||
                string.IsNullOrWhiteSpace(txtContraseña.Text) ||
                cmbRol.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor complete todos los campos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Crear objeto Usuario
            UsuarioCreado = new Usuario
            {
                UsuarioNombre = txtUsuario.Text.Trim(),
                Nombre = txtNombre.Text.Trim(),
                Apellido = txtApellido.Text.Trim(),
                CorreoElectronico = txtCorreo.Text.Trim(),
                Contraseña = txtContraseña.Text.Trim(),
                Rol = cmbRol.SelectedItem.ToString(),
                Activo = true
            };

            // Cerrar formulario con OK para que frmPrincipal capture el objeto
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}