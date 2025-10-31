namespace SistemaUsuarios.Formularios
{
    partial class frmRecuperarContraseña
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblCorreo = new Label();
            txtCorreo = new TextBox();
            btnEnviarCodigo = new Button();
            lblCodigo = new Label();
            txtCodigo = new TextBox();
            lblNuevaContraseña = new Label();
            txtNuevaContraseña = new TextBox();
            lblConfirmarContraseña = new Label();
            txtConfirmarContraseña = new TextBox();
            btnConfirmar = new Button();
            btnTest = new Button();
            SuspendLayout();
            // 
            // lblCorreo
            // 
            lblCorreo.AutoSize = true;
            lblCorreo.Location = new Point(48, 39);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(105, 15);
            lblCorreo.TabIndex = 0;
            lblCorreo.Text = "Correo electrónico";
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(188, 37);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(100, 23);
            txtCorreo.TabIndex = 1;
            // 
            // btnEnviarCodigo
            // 
            btnEnviarCodigo.Location = new Point(344, 37);
            btnEnviarCodigo.Name = "btnEnviarCodigo";
            btnEnviarCodigo.Size = new Size(117, 23);
            btnEnviarCodigo.TabIndex = 2;
            btnEnviarCodigo.Text = "Enviar código";
            btnEnviarCodigo.UseVisualStyleBackColor = true;
            btnEnviarCodigo.Click += btnEnviarCodigo_Click;
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Location = new Point(41, 90);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(92, 15);
            lblCodigo.TabIndex = 3;
            lblCodigo.Text = "Código recibido";
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(177, 90);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(100, 23);
            txtCodigo.TabIndex = 4;
            // 
            // lblNuevaContraseña
            // 
            lblNuevaContraseña.AutoSize = true;
            lblNuevaContraseña.Location = new Point(31, 133);
            lblNuevaContraseña.Name = "lblNuevaContraseña";
            lblNuevaContraseña.Size = new Size(102, 15);
            lblNuevaContraseña.TabIndex = 5;
            lblNuevaContraseña.Text = "Nueva contraseña";
            // 
            // txtNuevaContraseña
            // 
            txtNuevaContraseña.Location = new Point(222, 134);
            txtNuevaContraseña.Name = "txtNuevaContraseña";
            txtNuevaContraseña.Size = new Size(100, 23);
            txtNuevaContraseña.TabIndex = 6;
            txtNuevaContraseña.UseSystemPasswordChar = true;
            // 
            // lblConfirmarContraseña
            // 
            lblConfirmarContraseña.AutoSize = true;
            lblConfirmarContraseña.Location = new Point(43, 193);
            lblConfirmarContraseña.Name = "lblConfirmarContraseña";
            lblConfirmarContraseña.Size = new Size(122, 15);
            lblConfirmarContraseña.TabIndex = 7;
            lblConfirmarContraseña.Text = "Confirmar contraseña";
            // 
            // txtConfirmarContraseña
            // 
            txtConfirmarContraseña.Location = new Point(235, 193);
            txtConfirmarContraseña.Name = "txtConfirmarContraseña";
            txtConfirmarContraseña.Size = new Size(100, 23);
            txtConfirmarContraseña.TabIndex = 8;
            txtConfirmarContraseña.UseSystemPasswordChar = true;
            // 
            // btnConfirmar
            // 
            btnConfirmar.Location = new Point(222, 258);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(125, 23);
            btnConfirmar.TabIndex = 9;
            btnConfirmar.Text = "Confirmar cambio";
            btnConfirmar.UseVisualStyleBackColor = true;
            btnConfirmar.Click += btnConfirmar_Click;
            // 
            // btnTest
            // 
            btnTest.Location = new Point(344, 90);
            btnTest.Name = "btnTest";
            btnTest.Size = new Size(117, 23);
            btnTest.TabIndex = 10;
            btnTest.Text = "Confirmar codigo";
            btnTest.UseVisualStyleBackColor = true;
            btnTest.Click += btnTest_Click;
            // 
            // frmRecuperarContraseña
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnTest);
            Controls.Add(btnConfirmar);
            Controls.Add(txtConfirmarContraseña);
            Controls.Add(lblConfirmarContraseña);
            Controls.Add(txtNuevaContraseña);
            Controls.Add(lblNuevaContraseña);
            Controls.Add(txtCodigo);
            Controls.Add(lblCodigo);
            Controls.Add(btnEnviarCodigo);
            Controls.Add(txtCorreo);
            Controls.Add(lblCorreo);
            Name = "frmRecuperarContraseña";
            Text = "frmRecuperarContraseña";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCorreo;
        private TextBox txtCorreo;
        private Button btnEnviarCodigo;
        private Label lblCodigo;
        private TextBox txtCodigo;
        private Label lblNuevaContraseña;
        private TextBox txtNuevaContraseña;
        private Label lblConfirmarContraseña;
        private TextBox txtConfirmarContraseña;
        private Button btnConfirmar;
        private Button btnTest;
    }
}