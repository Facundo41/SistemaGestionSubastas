namespace GestionSubastas.Views
{
    partial class SubastadorForm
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
            LblTitulo1 = new Label();
            TxtUserName = new TextBox();
            TxtPassword = new TextBox();
            BtnCrear = new Button();
            BtnActualizar = new Button();
            LblTitulo2 = new Label();
            CboSubastadores = new ComboBox();
            BtnEliminar = new Button();
            panel1 = new Panel();
            LblActualizacionExitosa = new Label();
            LblRegistroExitoso = new Label();
            LblErrorPassword = new Label();
            LblErrorUserName = new Label();
            panel2 = new Panel();
            LblEliminadoOk = new Label();
            BtnVolverAInicio = new Button();
            TimerOcultarEstado = new System.Windows.Forms.Timer(components);
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // LblTitulo1
            // 
            LblTitulo1.AutoSize = true;
            LblTitulo1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblTitulo1.ForeColor = Color.White;
            LblTitulo1.Location = new Point(21, 15);
            LblTitulo1.Name = "LblTitulo1";
            LblTitulo1.Size = new Size(220, 21);
            LblTitulo1.TabIndex = 0;
            LblTitulo1.Text = "Registrar/Editar Subastador";
            LblTitulo1.Click += LblTitulo1_Click;
            // 
            // TxtUserName
            // 
            TxtUserName.Location = new Point(38, 59);
            TxtUserName.Name = "TxtUserName";
            TxtUserName.PlaceholderText = "Nombre de Usuario";
            TxtUserName.Size = new Size(192, 23);
            TxtUserName.TabIndex = 1;
            TxtUserName.TextChanged += TxtUserName_TextChanged;
            // 
            // TxtPassword
            // 
            TxtPassword.Location = new Point(38, 105);
            TxtPassword.Name = "TxtPassword";
            TxtPassword.PlaceholderText = "Contraseña";
            TxtPassword.Size = new Size(191, 23);
            TxtPassword.TabIndex = 2;
            TxtPassword.TextChanged += TxtPassword_TextChanged;
            // 
            // BtnCrear
            // 
            BtnCrear.Location = new Point(38, 174);
            BtnCrear.Name = "BtnCrear";
            BtnCrear.Size = new Size(192, 39);
            BtnCrear.TabIndex = 3;
            BtnCrear.Text = "Registrar";
            BtnCrear.UseVisualStyleBackColor = true;
            BtnCrear.Click += BtnCrear_Click;
            // 
            // BtnActualizar
            // 
            BtnActualizar.Location = new Point(39, 240);
            BtnActualizar.Name = "BtnActualizar";
            BtnActualizar.Size = new Size(191, 41);
            BtnActualizar.TabIndex = 4;
            BtnActualizar.Text = "Editar";
            BtnActualizar.UseVisualStyleBackColor = true;
            // 
            // LblTitulo2
            // 
            LblTitulo2.AutoSize = true;
            LblTitulo2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblTitulo2.ForeColor = Color.White;
            LblTitulo2.Location = new Point(24, 16);
            LblTitulo2.Name = "LblTitulo2";
            LblTitulo2.Size = new Size(150, 21);
            LblTitulo2.TabIndex = 5;
            LblTitulo2.Text = "Buscar Subastador";
            LblTitulo2.Click += LblTitulo2_Click;
            // 
            // CboSubastadores
            // 
            CboSubastadores.FormattingEnabled = true;
            CboSubastadores.Location = new Point(24, 49);
            CboSubastadores.Name = "CboSubastadores";
            CboSubastadores.Size = new Size(149, 23);
            CboSubastadores.TabIndex = 7;
            CboSubastadores.SelectedIndexChanged += CboSubastadores_SelectedIndexChanged;
            // 
            // BtnEliminar
            // 
            BtnEliminar.Location = new Point(40, 132);
            BtnEliminar.Name = "BtnEliminar";
            BtnEliminar.Size = new Size(119, 44);
            BtnEliminar.TabIndex = 8;
            BtnEliminar.Text = "Eliminar";
            BtnEliminar.UseVisualStyleBackColor = true;
            BtnEliminar.Click += BtnEliminar_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(LblActualizacionExitosa);
            panel1.Controls.Add(LblRegistroExitoso);
            panel1.Controls.Add(LblErrorPassword);
            panel1.Controls.Add(LblErrorUserName);
            panel1.Controls.Add(LblTitulo1);
            panel1.Controls.Add(TxtUserName);
            panel1.Controls.Add(TxtPassword);
            panel1.Controls.Add(BtnCrear);
            panel1.Controls.Add(BtnActualizar);
            panel1.Location = new Point(52, 34);
            panel1.Name = "panel1";
            panel1.Size = new Size(268, 312);
            panel1.TabIndex = 9;
            // 
            // LblActualizacionExitosa
            // 
            LblActualizacionExitosa.AutoSize = true;
            LblActualizacionExitosa.Location = new Point(59, 222);
            LblActualizacionExitosa.Name = "LblActualizacionExitosa";
            LblActualizacionExitosa.Size = new Size(119, 15);
            LblActualizacionExitosa.TabIndex = 8;
            LblActualizacionExitosa.Text = "Modificado con exito";
            // 
            // LblRegistroExitoso
            // 
            LblRegistroExitoso.AutoSize = true;
            LblRegistroExitoso.Location = new Point(59, 156);
            LblRegistroExitoso.Name = "LblRegistroExitoso";
            LblRegistroExitoso.Size = new Size(136, 15);
            LblRegistroExitoso.TabIndex = 7;
            LblRegistroExitoso.Text = "Registrado exitosamente";
            LblRegistroExitoso.Click += LblRegistroExitoso_Click;
            // 
            // LblErrorPassword
            // 
            LblErrorPassword.AutoSize = true;
            LblErrorPassword.Location = new Point(35, 88);
            LblErrorPassword.Name = "LblErrorPassword";
            LblErrorPassword.Size = new Size(191, 15);
            LblErrorPassword.TabIndex = 6;
            LblErrorPassword.Text = "La contraseña no puede estar vacia";
            // 
            // LblErrorUserName
            // 
            LblErrorUserName.AutoSize = true;
            LblErrorUserName.Location = new Point(38, 41);
            LblErrorUserName.Name = "LblErrorUserName";
            LblErrorUserName.Size = new Size(170, 15);
            LblErrorUserName.TabIndex = 5;
            LblErrorUserName.Text = "El usuario no puede estar vacio";
            // 
            // panel2
            // 
            panel2.Controls.Add(LblEliminadoOk);
            panel2.Controls.Add(LblTitulo2);
            panel2.Controls.Add(CboSubastadores);
            panel2.Controls.Add(BtnEliminar);
            panel2.Location = new Point(465, 58);
            panel2.Name = "panel2";
            panel2.Size = new Size(200, 205);
            panel2.TabIndex = 10;
            panel2.Paint += panel2_Paint;
            // 
            // LblEliminadoOk
            // 
            LblEliminadoOk.AutoSize = true;
            LblEliminadoOk.Location = new Point(40, 114);
            LblEliminadoOk.Name = "LblEliminadoOk";
            LblEliminadoOk.Size = new Size(133, 15);
            LblEliminadoOk.TabIndex = 9;
            LblEliminadoOk.Text = "Eliminado exitosamente";
            LblEliminadoOk.Click += LblEliminadoOk_Click;
            // 
            // BtnVolverAInicio
            // 
            BtnVolverAInicio.Font = new Font("Segoe UI", 12F);
            BtnVolverAInicio.Location = new Point(328, 375);
            BtnVolverAInicio.Name = "BtnVolverAInicio";
            BtnVolverAInicio.Size = new Size(130, 50);
            BtnVolverAInicio.TabIndex = 11;
            BtnVolverAInicio.Text = "Volver a Inicio";
            BtnVolverAInicio.UseVisualStyleBackColor = true;
            BtnVolverAInicio.Click += BtnVolverAInicio_Click;
            // 
            // TimerOcultarEstado
            // 
            TimerOcultarEstado.Interval = 3000;
            // 
            // SubastadorForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.MenuHighlight;
            ClientSize = new Size(800, 450);
            Controls.Add(BtnVolverAInicio);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "SubastadorForm";
            Text = "SubastadorForm";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label LblTitulo1;
        private TextBox TxtUserName;
        private TextBox TxtPassword;
        private Button BtnCrear;
        private Button BtnActualizar;
        private Label LblTitulo2;
        private ComboBox CboSubastadores;
        private Button BtnEliminar;
        private Panel panel1;
        private Panel panel2;
        private Button BtnVolverAInicio;
        private Label LblErrorUserName;
        private Label LblErrorPassword;
        private Label LblRegistroExitoso;
        private Label LblActualizacionExitosa;
        private Label LblEliminadoOk;
        private System.Windows.Forms.Timer TimerOcultarEstado;
    }
}