using SistemaUsuarios.Formularios;
using System.Data;
using SistemaUsuarios.Clases;
namespace SistemaUsuarios
{
    public partial class frmInicioSesion : Form
    {
        public frmInicioSesion()
        {
            InitializeComponent();

            this.Shown += (s, e) => Clases.ConexionBD.ProbarConexion();
            

        }
        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string usuarioIngresado = txtUsuario.Text.Trim();
            string contraseñaIngresada = txtContraseña.Text.Trim();

            if (usuarioIngresado == "" || contraseñaIngresada == "")
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DataRow filaUsuario = UsuarioDAL.ObtenerUsuarioPorNombre(usuarioIngresado);

            if (filaUsuario == null)
            {
                MessageBox.Show("Usuario no encontrado.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (filaUsuario["Contraseña"].ToString() != contraseñaIngresada)
            {
                MessageBox.Show("Contraseña incorrecta.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!(bool)filaUsuario["Activo"])
            {
                MessageBox.Show("El usuario no está habilitado.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string rol = filaUsuario["Rol"].ToString();

            // Usuario correcto → cerrar frmInicioSesion y abrir frmPrincipal
            this.Hide();
            frmPrincipal principal = new frmPrincipal(filaUsuario); // Pasamos DataRow o creamos objeto Usuario
            principal.Show();
        }
        private void btnRecuperar_Click(object sender, EventArgs e)
        {
            
            frmRecuperarContraseña frm = new frmRecuperarContraseña();
            frm.ShowDialog();
        }
    }
}
    