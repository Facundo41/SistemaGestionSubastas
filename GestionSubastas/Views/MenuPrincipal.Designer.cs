namespace GestionSubastas.Views
{
    partial class MenuPrincipal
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
            LblTitulo = new Label();
            BtnPostorForm = new Button();
            BtnSubastadorForm = new Button();
            LblSeccion = new Label();
            BtnSubastaForm = new Button();
            BtnArticuloForm = new Button();
            SuspendLayout();
            // 
            // LblTitulo
            // 
            LblTitulo.AutoSize = true;
            LblTitulo.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblTitulo.ForeColor = Color.White;
            LblTitulo.Location = new Point(222, 22);
            LblTitulo.Name = "LblTitulo";
            LblTitulo.Size = new Size(384, 30);
            LblTitulo.TabIndex = 0;
            LblTitulo.Text = "¡Bienvenido a tu Gestión de Subastas!";
            LblTitulo.Click += LblTitulo_Click;
            // 
            // BtnPostorForm
            // 
            BtnPostorForm.BackColor = Color.DodgerBlue;
            BtnPostorForm.Font = new Font("Segoe UI", 12F);
            BtnPostorForm.ForeColor = Color.White;
            BtnPostorForm.Location = new Point(337, 124);
            BtnPostorForm.Name = "BtnPostorForm";
            BtnPostorForm.Size = new Size(148, 43);
            BtnPostorForm.TabIndex = 1;
            BtnPostorForm.Text = "Postores";
            BtnPostorForm.UseVisualStyleBackColor = false;
            BtnPostorForm.Click += BtnPostorForm_Click;
            // 
            // BtnSubastadorForm
            // 
            BtnSubastadorForm.BackColor = Color.DodgerBlue;
            BtnSubastadorForm.Font = new Font("Segoe UI", 12F);
            BtnSubastadorForm.ForeColor = Color.White;
            BtnSubastadorForm.Location = new Point(337, 182);
            BtnSubastadorForm.Name = "BtnSubastadorForm";
            BtnSubastadorForm.Size = new Size(148, 43);
            BtnSubastadorForm.TabIndex = 2;
            BtnSubastadorForm.Text = "Subastadores";
            BtnSubastadorForm.UseVisualStyleBackColor = false;
            BtnSubastadorForm.Click += BtnSubastadorForm_Click;
            // 
            // LblSeccion
            // 
            LblSeccion.AutoSize = true;
            LblSeccion.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblSeccion.ForeColor = Color.White;
            LblSeccion.Location = new Point(312, 85);
            LblSeccion.Name = "LblSeccion";
            LblSeccion.Size = new Size(202, 17);
            LblSeccion.TabIndex = 3;
            LblSeccion.Text = "¿A cuál sección querés acceder?";
            LblSeccion.Click += LblSeccion_Click;
            // 
            // BtnSubastaForm
            // 
            BtnSubastaForm.BackColor = Color.DodgerBlue;
            BtnSubastaForm.Font = new Font("Segoe UI", 12F);
            BtnSubastaForm.ForeColor = Color.White;
            BtnSubastaForm.Location = new Point(337, 240);
            BtnSubastaForm.Name = "BtnSubastaForm";
            BtnSubastaForm.Size = new Size(148, 45);
            BtnSubastaForm.TabIndex = 4;
            BtnSubastaForm.Text = "Subastas";
            BtnSubastaForm.UseVisualStyleBackColor = false;
            BtnSubastaForm.Click += BtnSubastaForm_Click;
            // 
            // BtnArticuloForm
            // 
            BtnArticuloForm.BackColor = Color.DodgerBlue;
            BtnArticuloForm.Font = new Font("Segoe UI", 12F);
            BtnArticuloForm.ForeColor = Color.White;
            BtnArticuloForm.Location = new Point(337, 300);
            BtnArticuloForm.Name = "BtnArticuloForm";
            BtnArticuloForm.Size = new Size(148, 45);
            BtnArticuloForm.TabIndex = 5;
            BtnArticuloForm.Text = "Articulos";
            BtnArticuloForm.UseVisualStyleBackColor = false;
            BtnArticuloForm.Click += BtnArticuloForm_Click;
            // 
            // MenuPrincipal
            // 
            BackColor = Color.SteelBlue;
            ClientSize = new Size(833, 366);
            Controls.Add(BtnArticuloForm);
            Controls.Add(BtnSubastaForm);
            Controls.Add(LblSeccion);
            Controls.Add(BtnSubastadorForm);
            Controls.Add(BtnPostorForm);
            Controls.Add(LblTitulo);
            Name = "MenuPrincipal";
            Text = "VistaInicialForm";
            Load += MenuPrincipal_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LblTitulo;
        private Button BtnPostorForm;
        private Button BtnSubastadorForm;
        private Label LblSeccion;
        private Button BtnSubastaForm;
        private Button BtnArticuloForm;
    }
}