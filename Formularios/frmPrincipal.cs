using SistemaUsuarios;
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

namespace SistemaUsuarios.Formularios
{
    public partial class frmPrincipal : Form
    {
        private DataRow usuarioActual;

        public frmPrincipal(DataRow usuario)
        {
            InitializeComponent();
            usuarioActual = usuario;

            // Configuración del DataGridView
            dgvPrincipal.AutoGenerateColumns = true;
            dgvPrincipal.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPrincipal.MultiSelect = false;
            dgvPrincipal.ReadOnly = false; // Permitimos edición directa para admin
            dgvPrincipal.AllowUserToAddRows = false;

            // Solo el admin ve el botón de agregar usuario
            btnAgregarUsuario.Visible = usuarioActual["Rol"].ToString() == "Administrador";

            CargarDatos();
        }

        private void CargarDatos()
        {
            DataTable dt;

            string rolActual = usuarioActual["Rol"].ToString();

            if (rolActual == "Administrador")
            {
                // Mostrar todos los usuarios desde la base de datos
                List<Usuario> usuarios = UsuarioDAL.ObtenerTodosList(); // <-- Método que devuelve List<Usuario>

                dgvPrincipal.Columns.Clear();
                dgvPrincipal.AutoGenerateColumns = false;

                // Columnas
                dgvPrincipal.Columns.Add(new DataGridViewTextBoxColumn() { Name = "ID", HeaderText = "ID", DataPropertyName = "ID", Visible = false });
                dgvPrincipal.Columns.Add(new DataGridViewTextBoxColumn() { Name = "Usuario", HeaderText = "Usuario", DataPropertyName = "UsuarioNombre" });
                dgvPrincipal.Columns.Add(new DataGridViewTextBoxColumn() { Name = "Nombre", HeaderText = "Nombre", DataPropertyName = "Nombre" });
                dgvPrincipal.Columns.Add(new DataGridViewTextBoxColumn() { Name = "Apellido", HeaderText = "Apellido", DataPropertyName = "Apellido" });
                dgvPrincipal.Columns.Add(new DataGridViewTextBoxColumn() { Name = "CorreoElectronico", HeaderText = "Correo", DataPropertyName = "CorreoElectronico" });
                dgvPrincipal.Columns.Add(new DataGridViewTextBoxColumn() { Name = "Contraseña", HeaderText = "Contraseña", DataPropertyName = "Contraseña" });

                // ComboBox para Rol
                DataGridViewComboBoxColumn rolCol = new DataGridViewComboBoxColumn();
                rolCol.Name = "Rol";
                rolCol.HeaderText = "Rol";
                rolCol.DataPropertyName = "Rol";
                rolCol.Items.Add("Administrador");
                rolCol.Items.Add("Usuario");
                dgvPrincipal.Columns.Add(rolCol);

                // CheckBox para Activo
                DataGridViewCheckBoxColumn activoCol = new DataGridViewCheckBoxColumn();
                activoCol.Name = "Activo";
                activoCol.HeaderText = "Activo";
                activoCol.DataPropertyName = "Activo";
                dgvPrincipal.Columns.Add(activoCol);

                dgvPrincipal.DataSource = usuarios;
                dgvPrincipal.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvPrincipal.MultiSelect = false;
                dgvPrincipal.AllowUserToAddRows = false;
            }
            else
            {
                // Mostrar solo sus datos actualizados desde la base de datos
                int usuarioID = Convert.ToInt32(usuarioActual["ID"]);
                Usuario usuario = UsuarioDAL.ObtenerUsuarioPorID(usuarioID);

                dt = new DataTable();
                dt.Columns.Add("ID");
                dt.Columns.Add("Usuario");
                dt.Columns.Add("Nombre");
                dt.Columns.Add("Apellido");
                dt.Columns.Add("CorreoElectronico");
                dt.Columns.Add("Rol");
                dt.Columns.Add("Contraseña");
                dt.Columns.Add("Activo", typeof(bool));

                DataRow fila = dt.NewRow();
                fila["ID"] = usuario.ID;
                fila["Usuario"] = usuario.UsuarioNombre;
                fila["Nombre"] = usuario.Nombre;
                fila["Apellido"] = usuario.Apellido;
                fila["CorreoElectronico"] = usuario.CorreoElectronico;
                fila["Rol"] = usuario.Rol;
                fila["Contraseña"] = usuario.Contraseña;
                fila["Activo"] = usuario.Activo;
                dt.Rows.Add(fila);

                dgvPrincipal.DataSource = dt;
                dgvPrincipal.ReadOnly = true; // El usuario normal no puede editar
            }
        }

        private void dgvPrincipal_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Evitar clic en encabezado
            if (e.RowIndex < 0) return;

            string rolActual = usuarioActual["Rol"].ToString();

            if (rolActual == "Administrador")
            {
                // Admin edita directamente en la grilla, no abrir otro formulario
                return;
            }

            // Para usuario normal, verificar que la fila tenga DataBoundItem
            var filaView = dgvPrincipal.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (filaView == null) return;

            DataRow filaSeleccionada = filaView.Row;
            int usuarioID = Convert.ToInt32(filaSeleccionada["ID"]);

            // Obtener usuario completo desde DAL
            Usuario usuario = UsuarioDAL.ObtenerUsuarioPorID(usuarioID);

            // Abrir frmMiPerfil
            frmMiPerfil frm = new frmMiPerfil(usuario);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                // Refrescar DataGridView después de posibles cambios
                CargarDatos();
            }
        }

       private void btnAgregarUsuario_Click(object sender, EventArgs e)
{
    if (usuarioActual["Rol"].ToString() != "Administrador") return;

    frmAdmin frm = new frmAdmin();
    if (frm.ShowDialog() == DialogResult.OK)
    {
        // Obtener el usuario creado desde frmAdmin
        Usuario nuevo = frm.UsuarioCreado;

        // Agregar a la grilla del frmPrincipal
        DataTable dt = dgvPrincipal.DataSource as DataTable;

        // Si el DataSource no es un DataTable, creamos uno nuevo
        if (dt == null)
        {
            dt = new DataTable();
            dt.Columns.Add("ID", typeof(int));
            dt.Columns.Add("Usuario", typeof(string));
            dt.Columns.Add("Nombre", typeof(string));
            dt.Columns.Add("Apellido", typeof(string));
            dt.Columns.Add("CorreoElectronico", typeof(string));
            dt.Columns.Add("Contraseña", typeof(string));
            dt.Columns.Add("Rol", typeof(string));
            dt.Columns.Add("Activo", typeof(bool));

            dgvPrincipal.DataSource = dt;
        }

        DataRow fila = dt.NewRow();
        fila["ID"] = 0; // 0 indica que todavía no está en la base de datos
        fila["Usuario"] = nuevo.UsuarioNombre;
        fila["Nombre"] = nuevo.Nombre;
        fila["Apellido"] = nuevo.Apellido;
        fila["CorreoElectronico"] = nuevo.CorreoElectronico;
        fila["Contraseña"] = nuevo.Contraseña;
        fila["Rol"] = nuevo.Rol;
        fila["Activo"] = nuevo.Activo;

        dt.Rows.Add(fila);
    }
}

private void btnGuardar_Click(object sender, EventArgs e)
{
    if (usuarioActual["Rol"].ToString() != "Administrador") return;

    DataTable dt = dgvPrincipal.DataSource as DataTable;
    if (dt == null) return;

    bool todosExitos = true;

    foreach (DataRow fila in dt.Rows)
    {
        try
        {
            Usuario usuario = new Usuario
            {
                ID = fila["ID"] != DBNull.Value ? Convert.ToInt32(fila["ID"]) : 0,
                UsuarioNombre = fila["Usuario"]?.ToString() ?? "",
                Nombre = fila["Nombre"]?.ToString() ?? "",
                Apellido = fila["Apellido"]?.ToString() ?? "",
                CorreoElectronico = fila["CorreoElectronico"]?.ToString() ?? "",
                Contraseña = fila.Table.Columns.Contains("Contraseña") ? fila["Contraseña"]?.ToString() ?? "" : "",
                Rol = fila["Rol"]?.ToString() ?? "Usuario",
                Activo = fila.Table.Columns.Contains("Activo") ? Convert.ToBoolean(fila["Activo"]) : true
            };

            if (usuario.ID == 0)
            {
                // Nuevo usuario
                bool agregado = UsuarioDAL.AgregarUsuario(usuario);
                if (!agregado) todosExitos = false;
            }
            else
            {
                // Usuario existente
                bool modificado = UsuarioDAL.ModificarUsuario(usuario);
                if (!modificado) todosExitos = false;
            }
        }
        catch (Exception ex)
        {
            todosExitos = false;
            MessageBox.Show($"Error al guardar usuario {fila["Usuario"]}: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    if (todosExitos)
        MessageBox.Show("Todos los cambios se guardaron correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

    // Refrescar DataGridView
    CargarDatos();
}

        private void frmPrincipal_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}