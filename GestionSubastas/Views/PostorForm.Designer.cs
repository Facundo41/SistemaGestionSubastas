namespace GestionSubastas.Views
{
    partial class PostorForm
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
            components = new System.ComponentModel.Container();
            TxtPassword = new TextBox();
            BtnActualizar = new Button();
            TxtUserName = new TextBox();
            BtnCrear = new Button();
            LblTitulo1 = new Label();
            BtnEliminar = new Button();
            CboPostores = new ComboBox();
            LblTitulo2 = new Label();
            panel1 = new Panel();
            LblActualizacionExitosa = new Label();
            LblRegistroExitoso = new Label();
            LblErrorUserName = new Label();
            LblErrorPassword = new Label();
            panel2 = new Panel();
            LblEliminadoOk = new Label();
            TimerOcultarEstado = new System.Windows.Forms.Timer(components);
            BtnVolverAInicio = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // TxtPassword
            // 
            TxtPassword.Location = new Point(7, 111);
            TxtPassword.Name = "TxtPassword";
            TxtPassword.PlaceholderText = "Contraseña";
            TxtPassword.Size = new Size(203, 23);
            TxtPassword.TabIndex = 2;
            TxtPassword.TextChanged += TxtPassword_TextChanged;
            // 
            // BtnActualizar
            // 
            BtnActualizar.BackColor = Color.DodgerBlue;
            BtnActualizar.Font = new Font("Segoe UI", 12F);
            BtnActualizar.ForeColor = Color.White;
            BtnActualizar.Location = new Point(7, 221);
            BtnActualizar.Name = "BtnActualizar";
            BtnActualizar.Size = new Size(203, 38);
            BtnActualizar.TabIndex = 3;
            BtnActualizar.Text = "Editar";
            BtnActualizar.UseVisualStyleBackColor = false;
            BtnActualizar.Click += BtnActualizar_Click;
            // 
            // TxtUserName
            // 
            TxtUserName.Location = new Point(7, 61);
            TxtUserName.Name = "TxtUserName";
            TxtUserName.PlaceholderText = "Nombre de usuario";
            TxtUserName.Size = new Size(203, 23);
            TxtUserName.TabIndex = 1;
            TxtUserName.TextChanged += TxtUserName_TextChanged;
            // 
            // BtnCrear
            // 
            BtnCrear.BackColor = Color.DodgerBlue;
            BtnCrear.Font = new Font("Segoe UI", 12F);
            BtnCrear.ForeColor = Color.White;
            BtnCrear.Location = new Point(7, 162);
            BtnCrear.Name = "BtnCrear";
            BtnCrear.Size = new Size(203, 38);
            BtnCrear.TabIndex = 2;
            BtnCrear.Text = "Registrar";
            BtnCrear.UseVisualStyleBackColor = false;
            BtnCrear.Click += BtnCrear_Click;
            // 
            // LblTitulo1
            // 
            LblTitulo1.AutoSize = true;
            LblTitulo1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            LblTitulo1.ForeColor = Color.White;
            LblTitulo1.Location = new Point(26, 13);
            LblTitulo1.Name = "LblTitulo1";
            LblTitulo1.Size = new Size(163, 19);
            LblTitulo1.TabIndex = 0;
            LblTitulo1.Text = "Registrar/Editar Postor";
            LblTitulo1.Click += LblTitulo1_Click;
            // 
            // BtnEliminar
            // 
            BtnEliminar.BackColor = Color.DodgerBlue;
            BtnEliminar.Font = new Font("Segoe UI", 12F);
            BtnEliminar.ForeColor = Color.White;
            BtnEliminar.Location = new Point(6, 221);
            BtnEliminar.Name = "BtnEliminar";
            BtnEliminar.Size = new Size(203, 38);
            BtnEliminar.TabIndex = 4;
            BtnEliminar.Text = "Eliminar";
            BtnEliminar.UseVisualStyleBackColor = false;
            BtnEliminar.Click += BtnEliminar_Click;
            // 
            // CboPostores
            // 
            CboPostores.FormattingEnabled = true;
            CboPostores.Location = new Point(6, 111);
            CboPostores.Name = "CboPostores";
            CboPostores.Size = new Size(203, 23);
            CboPostores.TabIndex = 2;
            CboPostores.SelectedIndexChanged += CboPostores_SelectedIndexChanged;
            // 
            // LblTitulo2
            // 
            LblTitulo2.AutoSize = true;
            LblTitulo2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            LblTitulo2.ForeColor = Color.White;
            LblTitulo2.Location = new Point(57, 13);
            LblTitulo2.Name = "LblTitulo2";
            LblTitulo2.Size = new Size(101, 19);
            LblTitulo2.TabIndex = 0;
            LblTitulo2.Text = "Buscar Postor";
            LblTitulo2.Click += LblTitulo2_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Navy;
            panel1.Controls.Add(LblActualizacionExitosa);
            panel1.Controls.Add(LblRegistroExitoso);
            panel1.Controls.Add(LblErrorUserName);
            panel1.Controls.Add(LblErrorPassword);
            panel1.Controls.Add(TxtPassword);
            panel1.Controls.Add(LblTitulo1);
            panel1.Controls.Add(BtnActualizar);
            panel1.Controls.Add(BtnCrear);
            panel1.Controls.Add(TxtUserName);
            panel1.Location = new Point(59, 31);
            panel1.Name = "panel1";
            panel1.Size = new Size(215, 271);
            panel1.TabIndex = 2;
            panel1.Paint += panel1_Paint;
            // 
            // LblActualizacionExitosa
            // 
            LblActualizacionExitosa.AutoSize = true;
            LblActualizacionExitosa.BackColor = Color.Transparent;
            LblActualizacionExitosa.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblActualizacionExitosa.ForeColor = Color.Lime;
            LblActualizacionExitosa.Location = new Point(7, 205);
            LblActualizacionExitosa.Name = "LblActualizacionExitosa";
            LblActualizacionExitosa.Size = new Size(162, 13);
            LblActualizacionExitosa.TabIndex = 7;
            LblActualizacionExitosa.Text = "¡Postor modificado con éxito!";
            LblActualizacionExitosa.Click += LblActualizacionExitosa_Click;
            // 
            // LblRegistroExitoso
            // 
            LblRegistroExitoso.AutoSize = true;
            LblRegistroExitoso.BackColor = Color.Transparent;
            LblRegistroExitoso.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblRegistroExitoso.ForeColor = Color.Lime;
            LblRegistroExitoso.Location = new Point(7, 146);
            LblRegistroExitoso.Name = "LblRegistroExitoso";
            LblRegistroExitoso.Size = new Size(161, 13);
            LblRegistroExitoso.TabIndex = 6;
            LblRegistroExitoso.Text = "¡Postor resgistrado con éxito!";
            LblRegistroExitoso.Click += LblRegistroExitoso_Click;
            // 
            // LblErrorUserName
            // 
            LblErrorUserName.AutoSize = true;
            LblErrorUserName.BackColor = Color.Transparent;
            LblErrorUserName.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblErrorUserName.ForeColor = Color.Red;
            LblErrorUserName.Location = new Point(7, 45);
            LblErrorUserName.Name = "LblErrorUserName";
            LblErrorUserName.Size = new Size(172, 13);
            LblErrorUserName.TabIndex = 5;
            LblErrorUserName.Text = "El usuario no puede estar vacío.";
            LblErrorUserName.Click += LblErrorUserName_Click;
            // 
            // LblErrorPassword
            // 
            LblErrorPassword.AutoSize = true;
            LblErrorPassword.BackColor = Color.Transparent;
            LblErrorPassword.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            LblErrorPassword.ForeColor = Color.Red;
            LblErrorPassword.Location = new Point(7, 95);
            LblErrorPassword.Name = "LblErrorPassword";
            LblErrorPassword.Size = new Size(192, 13);
            LblErrorPassword.TabIndex = 4;
            LblErrorPassword.Text = "La contraseña no puede estar vacía.";
            LblErrorPassword.Click += LblErrorPassword_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Navy;
            panel2.Controls.Add(LblEliminadoOk);
            panel2.Controls.Add(BtnEliminar);
            panel2.Controls.Add(LblTitulo2);
            panel2.Controls.Add(CboPostores);
            panel2.Location = new Point(333, 31);
            panel2.Name = "panel2";
            panel2.Size = new Size(215, 271);
            panel2.TabIndex = 3;
            panel2.Paint += panel2_Paint;
            // 
            // LblEliminadoOk
            // 
            LblEliminadoOk.AutoSize = true;
            LblEliminadoOk.BackColor = Color.Transparent;
            LblEliminadoOk.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblEliminadoOk.ForeColor = Color.Lime;
            LblEliminadoOk.Location = new Point(6, 205);
            LblEliminadoOk.Name = "LblEliminadoOk";
            LblEliminadoOk.Size = new Size(155, 13);
            LblEliminadoOk.TabIndex = 5;
            LblEliminadoOk.Text = "¡Postor eliminado con éxito!";
            LblEliminadoOk.Click += LblEliminadoOk_Click;
            // 
            // TimerOcultarEstado
            // 
            TimerOcultarEstado.Interval = 3000;
            TimerOcultarEstado.Tick += TimerOcultarEstado_Tick;
            // 
            // BtnVolverAInicio
            // 
            BtnVolverAInicio.BackColor = Color.DodgerBlue;
            BtnVolverAInicio.Font = new Font("Segoe UI", 12F);
            BtnVolverAInicio.ForeColor = Color.White;
            BtnVolverAInicio.Location = new Point(248, 323);
            BtnVolverAInicio.Name = "BtnVolverAInicio";
            BtnVolverAInicio.Size = new Size(121, 42);
            BtnVolverAInicio.TabIndex = 4;
            BtnVolverAInicio.Text = "Volver al Inicio";
            BtnVolverAInicio.UseVisualStyleBackColor = false;
            BtnVolverAInicio.Click += BtnVolverAInicio_Click;
            // 
            // PostorForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SteelBlue;
            ClientSize = new Size(601, 377);
            Controls.Add(BtnVolverAInicio);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "PostorForm";
            Text = "PostorForm";
            Load += PostorForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Label LblTitulo1;
        private Label LblTitulo2;
        private TextBox TxtUserName;
        private TextBox TxtPassword;
        private ComboBox CboPostores;
        private Button BtnCrear;
        private Button BtnActualizar;
        private Button BtnEliminar;
        private Panel panel1;
        private Panel panel2;
        private Label LblErrorPassword;
        private Label LblErrorUserName;
        private Label LblRegistroExitoso;
        private Label LblActualizacionExitosa;
        private System.Windows.Forms.Timer TimerOcultarEstado;
        private Label LblEliminadoOk;
        private Button BtnVolverAInicio;
    }
}