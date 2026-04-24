namespace ProyectoCineGrupoV
{
    partial class FormPeliculas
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
            txtId = new TextBox();
            txttitulo = new TextBox();
            txtpelianimada = new TextBox();
            txtcineanimado = new TextBox();
            txtPrecio = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            dgvPeliculas = new DataGridView();
            btnAgregar = new Button();
            btnBuscar = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            menuStrip1 = new MenuStrip();
            idiomaToolStripMenuItem = new ToolStripMenuItem();
            esToolStripMenuItem = new ToolStripMenuItem();
            enToolStripMenuItem = new ToolStripMenuItem();
            consultasToolStripMenuItem = new ToolStripMenuItem();
            label6 = new Label();
            txtCine = new TextBox();
            txtHorario = new TextBox();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvPeliculas).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // txtId
            // 
            txtId.Location = new Point(141, 41);
            txtId.Name = "txtId";
            txtId.Size = new Size(125, 27);
            txtId.TabIndex = 0;
            // 
            // txttitulo
            // 
            txttitulo.Location = new Point(141, 98);
            txttitulo.Name = "txttitulo";
            txttitulo.Size = new Size(125, 27);
            txttitulo.TabIndex = 1;
            // 
            // txtpelianimada
            // 
            txtpelianimada.Location = new Point(141, 154);
            txtpelianimada.Name = "txtpelianimada";
            txtpelianimada.Size = new Size(125, 27);
            txtpelianimada.TabIndex = 2;
            txtpelianimada.TextChanged += txtGenero_TextChanged;
            // 
            // txtcineanimado
            // 
            txtcineanimado.Location = new Point(141, 216);
            txtcineanimado.Name = "txtcineanimado";
            txtcineanimado.Size = new Size(125, 27);
            txtcineanimado.TabIndex = 3;
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(141, 278);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(125, 27);
            txtPrecio.TabIndex = 4;
            txtPrecio.TextChanged += txtPrecio_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(64, 41);
            label1.Name = "label1";
            label1.Size = new Size(22, 20);
            label1.TabIndex = 5;
            label1.Text = "Id";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(62, 103);
            label2.Name = "label2";
            label2.Size = new Size(47, 20);
            label2.TabIndex = 6;
            label2.Text = "Título";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(65, 150);
            label3.Name = "label3";
            label3.Size = new Size(63, 20);
            label3.TabIndex = 7;
            label3.Text = "Película ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(68, 214);
            label4.Name = "label4";
            label4.Size = new Size(38, 20);
            label4.TabIndex = 8;
            label4.Text = "Cine";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(64, 284);
            label5.Name = "label5";
            label5.Size = new Size(50, 20);
            label5.TabIndex = 9;
            label5.Text = "Precio";
            // 
            // dgvPeliculas
            // 
            dgvPeliculas.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvPeliculas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPeliculas.Location = new Point(291, 42);
            dgvPeliculas.Name = "dgvPeliculas";
            dgvPeliculas.RowHeadersWidth = 51;
            dgvPeliculas.Size = new Size(488, 354);
            dgvPeliculas.TabIndex = 10;
            dgvPeliculas.CellContentClick += dgvPeliculas_CellContentClick;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(64, 457);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(94, 29);
            btnAgregar.TabIndex = 11;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += button1_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(198, 457);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(94, 29);
            btnBuscar.TabIndex = 12;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += button2_Click;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(342, 457);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(94, 29);
            btnEditar.TabIndex = 13;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += button3_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(484, 457);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(94, 29);
            btnEliminar.TabIndex = 14;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += button4_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(631, 457);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(94, 29);
            btnLimpiar.TabIndex = 15;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += button5_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { idiomaToolStripMenuItem, consultasToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 16;
            menuStrip1.Text = "menuStrip1";
            // 
            // idiomaToolStripMenuItem
            // 
            idiomaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { esToolStripMenuItem, enToolStripMenuItem });
            idiomaToolStripMenuItem.Name = "idiomaToolStripMenuItem";
            idiomaToolStripMenuItem.Size = new Size(70, 24);
            idiomaToolStripMenuItem.Text = "Idioma";
            idiomaToolStripMenuItem.Click += idiomaToolStripMenuItem_Click;
            // 
            // esToolStripMenuItem
            // 
            esToolStripMenuItem.Name = "esToolStripMenuItem";
            esToolStripMenuItem.Size = new Size(108, 26);
            esToolStripMenuItem.Text = "Es";
            esToolStripMenuItem.Click += esToolStripMenuItem_Click;
            // 
            // enToolStripMenuItem
            // 
            enToolStripMenuItem.Name = "enToolStripMenuItem";
            enToolStripMenuItem.Size = new Size(108, 26);
            enToolStripMenuItem.Text = "En";
            enToolStripMenuItem.Click += enToolStripMenuItem_Click;
            // 
            // consultasToolStripMenuItem
            // 
            consultasToolStripMenuItem.Name = "consultasToolStripMenuItem";
            consultasToolStripMenuItem.Size = new Size(86, 24);
            consultasToolStripMenuItem.Text = "Consultas";
            consultasToolStripMenuItem.Click += consultasToolStripMenuItem_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(64, 332);
            label6.Name = "label6";
            label6.Size = new Size(38, 20);
            label6.TabIndex = 17;
            label6.Text = "Cine";
            // 
            // txtCine
            // 
            txtCine.Location = new Point(141, 329);
            txtCine.Name = "txtCine";
            txtCine.Size = new Size(125, 27);
            txtCine.TabIndex = 18;
            // 
            // txtHorario
            // 
            txtHorario.Location = new Point(141, 383);
            txtHorario.Name = "txtHorario";
            txtHorario.Size = new Size(125, 27);
            txtHorario.TabIndex = 19;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(68, 390);
            label7.Name = "label7";
            label7.Size = new Size(60, 20);
            label7.TabIndex = 20;
            label7.Text = "Horario";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(59, 170);
            label8.Name = "label8";
            label8.Size = new Size(69, 20);
            label8.TabIndex = 21;
            label8.Text = "Animada";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(58, 234);
            label9.Name = "label9";
            label9.Size = new Size(70, 20);
            label9.TabIndex = 22;
            label9.Text = "Animado";
            // 
            // FormPeliculas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 527);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(txtHorario);
            Controls.Add(txtCine);
            Controls.Add(label6);
            Controls.Add(btnLimpiar);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(btnBuscar);
            Controls.Add(btnAgregar);
            Controls.Add(dgvPeliculas);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtPrecio);
            Controls.Add(txtcineanimado);
            Controls.Add(txtpelianimada);
            Controls.Add(txttitulo);
            Controls.Add(txtId);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "FormPeliculas";
            Text = "FormPeliculas";
            Load += FormPeliculas_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPeliculas).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtId;
        private TextBox txttitulo;
        private TextBox txtpelianimada;
        private TextBox txtcineanimado;
        private TextBox txtPrecio;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private DataGridView dgvPeliculas;
        private Button btnAgregar;
        private Button btnBuscar;
        private Button btnEditar;
        private Button btnEliminar;
        private Button btnLimpiar;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem idiomaToolStripMenuItem;
        private ToolStripMenuItem esToolStripMenuItem;
        private ToolStripMenuItem enToolStripMenuItem;
        private Label label6;
        private TextBox txtCine;
        private TextBox txtHorario;
        private Label label7;
        private ToolStripMenuItem consultasToolStripMenuItem;
        private Label label8;
        private Label label9;
    }
}