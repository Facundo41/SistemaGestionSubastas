namespace GestionSubastas.Views
{
    partial class CrearSubastaForm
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
            LblTitle = new Label();
            LblArticuloNombre = new Label();
            LblPrecioBase = new Label();
            TxtPrecioBase = new TextBox();
            TxtArticuloNombre = new TextBox();
            LblFechaFinalizacion = new Label();
            DtpFechaFinalizacion = new DateTimePicker();
            BtnCrear = new Button();
            BtnCancelar = new Button();
            SuspendLayout();
            // 
            // LblTitle
            // 
            LblTitle.AutoSize = true;
            LblTitle.Font = new Font("Segoe UI", 12F);
            LblTitle.Location = new Point(312, 18);
            LblTitle.Name = "LblTitle";
            LblTitle.Size = new Size(107, 21);
            LblTitle.TabIndex = 0;
            LblTitle.Text = "Crear Subasta";
            // 
            // LblArticuloNombre
            // 
            LblArticuloNombre.AutoSize = true;
            LblArticuloNombre.Location = new Point(85, 82);
            LblArticuloNombre.Name = "LblArticuloNombre";
            LblArticuloNombre.Size = new Size(118, 15);
            LblArticuloNombre.TabIndex = 1;
            LblArticuloNombre.Text = "Nombre del Artículo:";
            // 
            // LblPrecioBase
            // 
            LblPrecioBase.AutoSize = true;
            LblPrecioBase.Location = new Point(86, 121);
            LblPrecioBase.Name = "LblPrecioBase";
            LblPrecioBase.Size = new Size(87, 15);
            LblPrecioBase.TabIndex = 2;
            LblPrecioBase.Text = "Precio Base ($):";
            // 
            // TxtPrecioBase
            // 
            TxtPrecioBase.Location = new Point(209, 118);
            TxtPrecioBase.Name = "TxtPrecioBase";
            TxtPrecioBase.Size = new Size(100, 23);
            TxtPrecioBase.TabIndex = 3;
            // 
            // TxtArticuloNombre
            // 
            TxtArticuloNombre.Location = new Point(209, 79);
            TxtArticuloNombre.Name = "TxtArticuloNombre";
            TxtArticuloNombre.Size = new Size(100, 23);
            TxtArticuloNombre.TabIndex = 4;
            // 
            // LblFechaFinalizacion
            // 
            LblFechaFinalizacion.AutoSize = true;
            LblFechaFinalizacion.Location = new Point(406, 79);
            LblFechaFinalizacion.Name = "LblFechaFinalizacion";
            LblFechaFinalizacion.Size = new Size(211, 15);
            LblFechaFinalizacion.TabIndex = 5;
            LblFechaFinalizacion.Text = "Fecha y Hora de Finalización (Mín. 1h):";
            // 
            // DtpFechaFinalizacion
            // 
            DtpFechaFinalizacion.CustomFormat = "dd/MM/yyyy HH:mm";
            DtpFechaFinalizacion.Location = new Point(406, 115);
            DtpFechaFinalizacion.Name = "DtpFechaFinalizacion";
            DtpFechaFinalizacion.Size = new Size(200, 23);
            DtpFechaFinalizacion.TabIndex = 6;
            DtpFechaFinalizacion.ValueChanged += DtpFechaFinalizacion_ValueChanged;
            // 
            // BtnCrear
            // 
            BtnCrear.Location = new Point(310, 206);
            BtnCrear.Name = "BtnCrear";
            BtnCrear.Size = new Size(125, 42);
            BtnCrear.TabIndex = 7;
            BtnCrear.Text = "Crear Subasta";
            BtnCrear.UseVisualStyleBackColor = true;
            BtnCrear.Click += BtnCrear_Click;
            // 
            // BtnCancelar
            // 
            BtnCancelar.Location = new Point(326, 278);
            BtnCancelar.Name = "BtnCancelar";
            BtnCancelar.Size = new Size(93, 27);
            BtnCancelar.TabIndex = 8;
            BtnCancelar.Text = "Cancelar";
            BtnCancelar.UseVisualStyleBackColor = true;
            BtnCancelar.Click += BtnCancelar_Click;
            // 
            // CrearSubastaForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SteelBlue;
            ClientSize = new Size(800, 450);
            Controls.Add(BtnCancelar);
            Controls.Add(BtnCrear);
            Controls.Add(DtpFechaFinalizacion);
            Controls.Add(LblFechaFinalizacion);
            Controls.Add(TxtArticuloNombre);
            Controls.Add(TxtPrecioBase);
            Controls.Add(LblPrecioBase);
            Controls.Add(LblArticuloNombre);
            Controls.Add(LblTitle);
            Name = "CrearSubastaForm";
            Text = "CrearSubastaForm";
            Load += CrearSubastaForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        // Declaraciones de controles
        private Label LblTitle;
        private Label LblArticuloNombre;
        private Label LblPrecioBase;
        private TextBox TxtPrecioBase;
        private TextBox TxtArticuloNombre;
        private Label LblFechaFinalizacion;
        private DateTimePicker DtpFechaFinalizacion;
        private Button BtnCrear;
        private Button BtnCancelar;
    }
}