namespace GestionSubastas.Views
{
    partial class MenuSubastas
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
            DgvSubastas = new DataGridView();
            CboPostorId = new ComboBox();
            BtnAbrirSubasta = new Button();
            CboSubastadorId = new ComboBox();
            BtnCrearSubasta = new Button();
            BtnRefrescar = new Button();
            ((System.ComponentModel.ISupportInitialize)DgvSubastas).BeginInit();
            SuspendLayout();
            // 
            // DgvSubastas
            // 
            DgvSubastas.AllowUserToAddRows = false;
            DgvSubastas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvSubastas.Location = new Point(12, 286);
            DgvSubastas.Name = "DgvSubastas";
            DgvSubastas.ReadOnly = true;
            DgvSubastas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DgvSubastas.Size = new Size(850, 150);
            DgvSubastas.TabIndex = 0;
            DgvSubastas.CellContentClick += DgvSubastas_CellContentClick;
            // 
            // CboPostorId
            // 
            CboPostorId.DropDownStyle = ComboBoxStyle.DropDownList;
            CboPostorId.FormattingEnabled = true;
            CboPostorId.Location = new Point(54, 51);
            CboPostorId.Name = "CboPostorId";
            CboPostorId.Size = new Size(149, 23);
            CboPostorId.TabIndex = 1;
            CboPostorId.SelectedIndexChanged += CboPostorId_SelectedIndexChanged;
            // 
            // BtnAbrirSubasta
            // 
            BtnAbrirSubasta.Location = new Point(279, 51);
            BtnAbrirSubasta.Name = "BtnAbrirSubasta";
            BtnAbrirSubasta.Size = new Size(163, 35);
            BtnAbrirSubasta.TabIndex = 2;
            BtnAbrirSubasta.Text = "Abrir Subasta (Participar)";
            BtnAbrirSubasta.UseVisualStyleBackColor = true;
            BtnAbrirSubasta.Click += BtnAbrirSubasta_Click;
            // 
            // CboSubastadorId
            // 
            CboSubastadorId.DropDownStyle = ComboBoxStyle.DropDownList;
            CboSubastadorId.FormattingEnabled = true;
            CboSubastadorId.Location = new Point(54, 182);
            CboSubastadorId.Name = "CboSubastadorId";
            CboSubastadorId.Size = new Size(149, 23);
            CboSubastadorId.TabIndex = 3;
            CboSubastadorId.SelectedIndexChanged += CboSubastadorId_SelectedIndexChanged;
            // 
            // BtnCrearSubasta
            // 
            BtnCrearSubasta.Location = new Point(279, 182);
            BtnCrearSubasta.Name = "BtnCrearSubasta";
            BtnCrearSubasta.Size = new Size(163, 35);
            BtnCrearSubasta.TabIndex = 4;
            BtnCrearSubasta.Text = "Crear Subasta";
            BtnCrearSubasta.UseVisualStyleBackColor = true;
            BtnCrearSubasta.Click += BtnCrearSubasta_Click;
            // 
            // BtnRefrescar
            // 
            BtnRefrescar.Location = new Point(605, 40);
            BtnRefrescar.Name = "BtnRefrescar";
            BtnRefrescar.Size = new Size(109, 43);
            BtnRefrescar.TabIndex = 5;
            BtnRefrescar.Text = "Actualizar lista de Subastas";
            BtnRefrescar.UseVisualStyleBackColor = true;
            BtnRefrescar.Click += BtnRefrescar_Click;
            // 
            // MenuSubastas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SteelBlue;
            ClientSize = new Size(915, 545);
            Controls.Add(BtnRefrescar);
            Controls.Add(BtnCrearSubasta);
            Controls.Add(CboSubastadorId);
            Controls.Add(BtnAbrirSubasta);
            Controls.Add(CboPostorId);
            Controls.Add(DgvSubastas);
            Name = "MenuSubastas";
            Text = "SubastaForm";
            ((System.ComponentModel.ISupportInitialize)DgvSubastas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView DgvSubastas;
        private ComboBox CboPostorId;
        private Button BtnAbrirSubasta;
        private ComboBox CboSubastadorId;
        private Button BtnCrearSubasta;
        private Button BtnRefrescar;
    }
}