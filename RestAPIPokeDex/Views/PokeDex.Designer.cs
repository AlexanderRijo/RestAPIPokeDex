namespace RestAPIPokeDex
{
    partial class PokeDex
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PokeDex));
            txtPokemon = new TextBox();
            btnBuscar = new Button();
            lblNombre = new Label();
            lblAltura = new Label();
            lblPeso = new Label();
            picPokemon = new PictureBox();
            lstTipos = new ListBox();
            ((System.ComponentModel.ISupportInitialize)picPokemon).BeginInit();
            SuspendLayout();
            // 
            // txtPokemon
            // 
            txtPokemon.BackColor = Color.Red;
            txtPokemon.BorderStyle = BorderStyle.None;
            txtPokemon.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtPokemon.ForeColor = Color.White;
            txtPokemon.Location = new Point(267, 354);
            txtPokemon.Name = "txtPokemon";
            txtPokemon.Size = new Size(302, 15);
            txtPokemon.TabIndex = 0;
            txtPokemon.Text = "INGRESE EL NOMBRE";
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.FromArgb(0, 192, 0);
            btnBuscar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBuscar.Location = new Point(329, 375);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(156, 51);
            btnBuscar.TabIndex = 1;
            btnBuscar.Text = "BUSCAR";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.BackColor = Color.Transparent;
            lblNombre.Location = new Point(279, 123);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(51, 15);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "Nombre";
            // 
            // lblAltura
            // 
            lblAltura.AutoSize = true;
            lblAltura.BackColor = Color.Transparent;
            lblAltura.Location = new Point(183, 227);
            lblAltura.Name = "lblAltura";
            lblAltura.Size = new Size(39, 15);
            lblAltura.TabIndex = 3;
            lblAltura.Text = "Altura";
            // 
            // lblPeso
            // 
            lblPeso.AutoSize = true;
            lblPeso.BackColor = Color.Transparent;
            lblPeso.Location = new Point(190, 149);
            lblPeso.Name = "lblPeso";
            lblPeso.Size = new Size(32, 15);
            lblPeso.TabIndex = 4;
            lblPeso.Text = "Peso";
            // 
            // picPokemon
            // 
            picPokemon.BackgroundImage = (Image)resources.GetObject("picPokemon.BackgroundImage");
            picPokemon.Location = new Point(282, 149);
            picPokemon.Name = "picPokemon";
            picPokemon.Size = new Size(270, 185);
            picPokemon.SizeMode = PictureBoxSizeMode.Zoom;
            picPokemon.TabIndex = 5;
            picPokemon.TabStop = false;
            // 
            // lstTipos
            // 
            lstTipos.FormattingEnabled = true;
            lstTipos.ItemHeight = 15;
            lstTipos.Location = new Point(155, 293);
            lstTipos.Name = "lstTipos";
            lstTipos.Size = new Size(96, 49);
            lstTipos.TabIndex = 6;
            // 
            // PokeDex
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(825, 515);
            Controls.Add(lstTipos);
            Controls.Add(picPokemon);
            Controls.Add(lblPeso);
            Controls.Add(lblAltura);
            Controls.Add(lblNombre);
            Controls.Add(btnBuscar);
            Controls.Add(txtPokemon);
            Name = "PokeDex";
            Text = "Form1";
            Load += PokeDex_Load;
            ((System.ComponentModel.ISupportInitialize)picPokemon).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtPokemon;
        private Button btnBuscar;
        private Label lblNombre;
        private Label lblAltura;
        private Label lblPeso;
        private PictureBox picPokemon;
        private ListBox lstTipos;
    }
}
