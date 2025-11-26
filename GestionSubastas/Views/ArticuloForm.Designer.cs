namespace GestionSubastas.Views
{
    partial class ArticuloForm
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
            LblTitulo = new Label();
            TxtNombreArticulo = new TextBox();
            TxtPrecioBase = new TextBox();
            BtnCrear = new Button();
            BtnActualizar = new Button();
            TimerOcultarEstado = new System.Windows.Forms.Timer(components);
            LblTitulo2 = new Label();
            CboArticulos = new ComboBox();
            BtnEliminar = new Button();
            LblErrorNombreArticulo = new Label();
            LblErrorPrecioBase = new Label();
            LblRegistroExitoso = new Label();
            LblActualizacionExitosa = new Label();
            BtnVolverAInicio = new Button();
            SuspendLayout();
            // 
            // LblTitulo
            // 
            LblTitulo.AutoSize = true;
            LblTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblTitulo.ForeColor = Color.White;
            LblTitulo.Location = new Point(161, 47);
            LblTitulo.Name = "LblTitulo";
            LblTitulo.Size = new Size(195, 21);
            LblTitulo.TabIndex = 0;
            LblTitulo.Text = "Registrar/Editar Articulo";
            LblTitulo.Click += LblTitulo_Click;
            // 
            // TxtNombreArticulo
            // 
            TxtNombreArticulo.Location = new Point(172, 104);
            TxtNombreArticulo.Name = "TxtNombreArticulo";
            TxtNombreArticulo.PlaceholderText = "Nombre de Articulo";
            TxtNombreArticulo.Size = new Size(156, 23);
            TxtNombreArticulo.TabIndex = 1;
            TxtNombreArticulo.TextChanged += TxtNombreArticulo_TextChanged;
            // 
            // TxtPrecioBase
            // 
            TxtPrecioBase.Location = new Point(172, 172);
            TxtPrecioBase.Name = "TxtPrecioBase";
            TxtPrecioBase.PlaceholderText = "Precio Base";
            TxtPrecioBase.Size = new Size(153, 23);
            TxtPrecioBase.TabIndex = 2;
            TxtPrecioBase.TextChanged += TxtPrecioBase_TextChanged;
            // 
            // BtnCrear
            // 
            BtnCrear.Location = new Point(201, 252);
            BtnCrear.Name = "BtnCrear";
            BtnCrear.Size = new Size(87, 37);
            BtnCrear.TabIndex = 3;
            BtnCrear.Text = "Registrar";
            BtnCrear.UseVisualStyleBackColor = true;
            BtnCrear.Click += BtnCrear_Click;
            // 
            // BtnActualizar
            // 
            BtnActualizar.Location = new Point(201, 320);
            BtnActualizar.Name = "BtnActualizar";
            BtnActualizar.Size = new Size(87, 39);
            BtnActualizar.TabIndex = 4;
            BtnActualizar.Text = "Editar";
            BtnActualizar.UseVisualStyleBackColor = true;
            BtnActualizar.Click += BtnActualizar_Click;
            // 
            // TimerOcultarEstado
            // 
            TimerOcultarEstado.Interval = 3000;
            // 
            // LblTitulo2
            // 
            LblTitulo2.AutoSize = true;
            LblTitulo2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblTitulo2.ForeColor = Color.White;
            LblTitulo2.Location = new Point(468, 102);
            LblTitulo2.Name = "LblTitulo2";
            LblTitulo2.Size = new Size(163, 21);
            LblTitulo2.TabIndex = 5;
            LblTitulo2.Text = "Seleccionar Articulo";
            LblTitulo2.Click += LblTitulo2_Click;
            // 
            // CboArticulos
            // 
            CboArticulos.FormattingEnabled = true;
            CboArticulos.Location = new Point(468, 150);
            CboArticulos.Name = "CboArticulos";
            CboArticulos.Size = new Size(151, 23);
            CboArticulos.TabIndex = 6;
            CboArticulos.SelectedIndexChanged += CboArticulos_SelectedIndexChanged;
            // 
            // BtnEliminar
            // 
            BtnEliminar.Location = new Point(492, 224);
            BtnEliminar.Name = "BtnEliminar";
            BtnEliminar.Size = new Size(101, 39);
            BtnEliminar.TabIndex = 7;
            BtnEliminar.Text = "Eliminar";
            BtnEliminar.UseVisualStyleBackColor = true;
            BtnEliminar.Click += BtnEliminar_Click;
            // 
            // LblErrorNombreArticulo
            // 
            LblErrorNombreArticulo.AutoSize = true;
            LblErrorNombreArticulo.Location = new Point(161, 86);
            LblErrorNombreArticulo.Name = "LblErrorNombreArticulo";
            LblErrorNombreArticulo.Size = new Size(173, 15);
            LblErrorNombreArticulo.TabIndex = 8;
            LblErrorNombreArticulo.Text = "El nombre no puede estar vacio";
            LblErrorNombreArticulo.Click += LblErrorNombreArticulo_Click;
            // 
            // LblErrorPrecioBase
            // 
            LblErrorPrecioBase.AutoSize = true;
            LblErrorPrecioBase.Location = new Point(166, 153);
            LblErrorPrecioBase.Name = "LblErrorPrecioBase";
            LblErrorPrecioBase.Size = new Size(164, 15);
            LblErrorPrecioBase.TabIndex = 9;
            LblErrorPrecioBase.Text = "El precio no puede estar vacio";
            LblErrorPrecioBase.Click += LblErrorPrecioBase_Click;
            // 
            // LblRegistroExitoso
            // 
            LblRegistroExitoso.AutoSize = true;
            LblRegistroExitoso.Location = new Point(180, 233);
            LblRegistroExitoso.Name = "LblRegistroExitoso";
            LblRegistroExitoso.Size = new Size(136, 15);
            LblRegistroExitoso.TabIndex = 10;
            LblRegistroExitoso.Text = "Registrado exitosamente";
            LblRegistroExitoso.Click += LblRegistroExitoso_Click;
            // 
            // LblActualizacionExitosa
            // 
            LblActualizacionExitosa.AutoSize = true;
            LblActualizacionExitosa.Location = new Point(175, 302);
            LblActualizacionExitosa.Name = "LblActualizacionExitosa";
            LblActualizacionExitosa.Size = new Size(141, 15);
            LblActualizacionExitosa.TabIndex = 11;
            LblActualizacionExitosa.Text = "Modificado exitosamente";
            LblActualizacionExitosa.Click += LblActualizacionExitosa_Click;
            // 
            // BtnVolverAInicio
            // 
            BtnVolverAInicio.Location = new Point(350, 375);
            BtnVolverAInicio.Name = "BtnVolverAInicio";
            BtnVolverAInicio.Size = new Size(112, 47);
            BtnVolverAInicio.TabIndex = 12;
            BtnVolverAInicio.Text = "Volver al Inicio";
            BtnVolverAInicio.UseVisualStyleBackColor = true;
            BtnVolverAInicio.Click += BtnVolverAInicio_Click;
            // 
            // ArticuloForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.MenuHighlight;
            ClientSize = new Size(800, 450);
            Controls.Add(BtnVolverAInicio);
            Controls.Add(LblActualizacionExitosa);
            Controls.Add(LblRegistroExitoso);
            Controls.Add(LblErrorPrecioBase);
            Controls.Add(LblErrorNombreArticulo);
            Controls.Add(BtnEliminar);
            Controls.Add(CboArticulos);
            Controls.Add(LblTitulo2);
            Controls.Add(BtnActualizar);
            Controls.Add(BtnCrear);
            Controls.Add(TxtPrecioBase);
            Controls.Add(TxtNombreArticulo);
            Controls.Add(LblTitulo);
            Name = "ArticuloForm";
            Text = "ArticuloForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LblTitulo;
        private TextBox TxtNombreArticulo;
        private TextBox TxtPrecioBase;
        private Button BtnCrear;
        private Button BtnActualizar;
        private System.Windows.Forms.Timer TimerOcultarEstado;
        private Label LblTitulo2;
        private ComboBox CboArticulos;
        private Button BtnEliminar;
        private Label LblErrorNombreArticulo;
        private Label LblErrorPrecioBase;
        private Label LblRegistroExitoso;
        private Label LblActualizacionExitosa;
        private Button BtnVolverAInicio;
    }
}