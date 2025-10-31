namespace SistemaUsuarios.Formularios
{
    partial class frmAdmin
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblUsuario = new Label();
            txtUsuario = new TextBox();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblApellido = new Label();
            txtApellido = new TextBox();
            lblCorreo = new Label();
            txtCorreo = new TextBox();
            lblContraseña = new Label();
            txtContraseña = new TextBox();
            lblRol = new Label();
            cmbRol = new ComboBox();
            btnGuardar = new Button();
            SuspendLayout();

            // lblUsuario
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(25, 40);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(50, 15);
            lblUsuario.Text = "Usuario:";

            // txtUsuario
            txtUsuario.Location = new Point(150, 37);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(150, 23);

            // lblNombre
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(25, 80);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(54, 15);
            lblNombre.Text = "Nombre:";

            // txtNombre
            txtNombre.Location = new Point(150, 77);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(150, 23);

            // lblApellido
            lblApellido.AutoSize = true;
            lblApellido.Location = new Point(25, 120);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(54, 15);
            lblApellido.Text = "Apellido:";

            // txtApellido
            txtApellido.Location = new Point(150, 117);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(150, 23);

            // lblCorreo
            lblCorreo.AutoSize = true;
            lblCorreo.Location = new Point(25, 160);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(105, 15);
            lblCorreo.Text = "Correo electrónico:";

            // txtCorreo
            txtCorreo.Location = new Point(150, 157);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(150, 23);

            // lblContraseña
            lblContraseña.AutoSize = true;
            lblContraseña.Location = new Point(25, 200);
            lblContraseña.Name = "lblContraseña";
            lblContraseña.Size = new Size(70, 15);
            lblContraseña.Text = "Contraseña:";

            // txtContraseña
            txtContraseña.Location = new Point(150, 197);
            txtContraseña.Name = "txtContraseña";
            txtContraseña.Size = new Size(150, 23);
            txtContraseña.UseSystemPasswordChar = true;

            // lblRol
            lblRol.AutoSize = true;
            lblRol.Location = new Point(25, 240);
            lblRol.Name = "lblRol";
            lblRol.Size = new Size(27, 15);
            lblRol.Text = "Rol:";

            // cmbRol
            cmbRol.Location = new Point(150, 237);
            cmbRol.Name = "cmbRol";
            cmbRol.Size = new Size(150, 23);

            // btnGuardar
            btnGuardar.Location = new Point(150, 280);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(100, 23);
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;

            // frmAdmin
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 350);
            Controls.Add(lblUsuario);
            Controls.Add(txtUsuario);
            Controls.Add(lblNombre);
            Controls.Add(txtNombre);
            Controls.Add(lblApellido);
            Controls.Add(txtApellido);
            Controls.Add(lblCorreo);
            Controls.Add(txtCorreo);
            Controls.Add(lblContraseña);
            Controls.Add(txtContraseña);
            Controls.Add(lblRol);
            Controls.Add(cmbRol);
            Controls.Add(btnGuardar);
            Name = "frmAdmin";
            Text = "frmAdmin";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblUsuario;
        private TextBox txtUsuario;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblApellido;
        private TextBox txtApellido;
        private Label lblCorreo;
        private TextBox txtCorreo;
        private Label lblContraseña;
        private TextBox txtContraseña;
        private Label lblRol;
        private ComboBox cmbRol;
        private Button btnGuardar;
    }
}