using SistemaUsuarios.Clases;
using System;
using System.Windows.Forms;

namespace SistemaUsuarios
{
    public partial class frmMiPerfil : Form
    {
        private Usuario usuarioActual;

        // Propiedad para devolver el usuario modificado al frmPrincipal
        public Usuario UsuarioModificado { get; private set; }

        // Constructor vacío para el diseñador
        public frmMiPerfil()
        {
            InitializeComponent(); // Obligatorio para que el diseñador funcione
        }

        // Constructor real para ejecución en tiempo de ejecución
        public frmMiPerfil(Usuario usuario) : this() // Llama al constructor vacío
        {
            usuarioActual = usuario;

            if (usuarioActual != null)
            {
                txtNombre.Text = usuario.Nombre;
                txtApellido.Text = usuario.Apellido;
                txtCorreo.Text = usuario.CorreoElectronico;
                txtContraseña.Text = usuario.Contraseña;
            }

            btnGuardar.Click += BtnGuardar_Click;
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            // Validación de campos
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellido.Text) ||
                string.IsNullOrWhiteSpace(txtCorreo.Text) ||
                string.IsNullOrWhiteSpace(txtContraseña.Text))
            {
                MessageBox.Show("Por favor complete todos los campos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Actualizar datos del usuario
            usuarioActual.Nombre = txtNombre.Text.Trim();
            usuarioActual.Apellido = txtApellido.Text.Trim();
            usuarioActual.CorreoElectronico = txtCorreo.Text.Trim();
            usuarioActual.Contraseña = txtContraseña.Text.Trim();

            // Guardar en base de datos
            bool exito = UsuarioDAL.ModificarUsuario(usuarioActual);

            if (exito)
            {
                MessageBox.Show("Los cambios se guardaron correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Devolver usuario modificado a frmPrincipal
                UsuarioModificado = usuarioActual;

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Ocurrió un error al guardar los cambios.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}