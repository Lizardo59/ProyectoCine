namespace ProyectoCineGrupoV
{
    partial class FormConsultas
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
            dgvConsultas = new DataGridView();
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            comboBox3 = new ComboBox();
            comboBox4 = new ComboBox();
            comboBox5 = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            btnMostrar = new Button();
            comboBox6 = new ComboBox();
            label8 = new Label();
            Películas = new DataGridViewTextBoxColumn();
            Cine = new DataGridViewTextBoxColumn();
            Horario = new DataGridViewTextBoxColumn();
            PelículaAnimada = new DataGridViewTextBoxColumn();
            CineAnimado = new DataGridViewTextBoxColumn();
            Precio = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvConsultas).BeginInit();
            SuspendLayout();
            // 
            // dgvConsultas
            // 
            dgvConsultas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvConsultas.Columns.AddRange(new DataGridViewColumn[] { Películas, Cine, Horario, PelículaAnimada, CineAnimado, Precio });
            dgvConsultas.Location = new Point(13, 156);
            dgvConsultas.Name = "dgvConsultas";
            dgvConsultas.RowHeadersWidth = 51;
            dgvConsultas.Size = new Size(997, 257);
            dgvConsultas.TabIndex = 0;
            dgvConsultas.CellContentClick += dataGridView1_CellContentClick;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Prueba1" });
            comboBox1.Location = new Point(13, 99);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(151, 28);
            comboBox1.TabIndex = 1;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "Prueba2" });
            comboBox2.Location = new Point(182, 99);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(151, 28);
            comboBox2.TabIndex = 2;
            // 
            // comboBox3
            // 
            comboBox3.FormattingEnabled = true;
            comboBox3.Items.AddRange(new object[] { "Prueba3" });
            comboBox3.Location = new Point(349, 99);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(151, 28);
            comboBox3.TabIndex = 3;
            // 
            // comboBox4
            // 
            comboBox4.FormattingEnabled = true;
            comboBox4.Items.AddRange(new object[] { "Prueba4" });
            comboBox4.Location = new Point(518, 99);
            comboBox4.Name = "comboBox4";
            comboBox4.Size = new Size(151, 28);
            comboBox4.TabIndex = 4;
            // 
            // comboBox5
            // 
            comboBox5.FormattingEnabled = true;
            comboBox5.Items.AddRange(new object[] { "Prueba5" });
            comboBox5.Location = new Point(686, 99);
            comboBox5.Name = "comboBox5";
            comboBox5.Size = new Size(151, 28);
            comboBox5.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(46, 57);
            label1.Name = "label1";
            label1.Size = new Size(65, 20);
            label1.TabIndex = 6;
            label1.Text = "Películas";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(235, 57);
            label2.Name = "label2";
            label2.Size = new Size(38, 20);
            label2.TabIndex = 7;
            label2.Text = "Cine";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(393, 57);
            label3.Name = "label3";
            label3.Size = new Size(60, 20);
            label3.TabIndex = 8;
            label3.Text = "Horario";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(565, 37);
            label4.Name = "label4";
            label4.Size = new Size(59, 20);
            label4.TabIndex = 9;
            label4.Text = "Película";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(736, 37);
            label5.Name = "label5";
            label5.Size = new Size(38, 20);
            label5.TabIndex = 10;
            label5.Text = "Cine";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(565, 57);
            label6.Name = "label6";
            label6.Size = new Size(69, 20);
            label6.TabIndex = 11;
            label6.Text = "Animada";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(721, 57);
            label7.Name = "label7";
            label7.Size = new Size(70, 20);
            label7.TabIndex = 12;
            label7.Text = "Animado";
            // 
            // btnMostrar
            // 
            btnMostrar.Location = new Point(46, 451);
            btnMostrar.Name = "btnMostrar";
            btnMostrar.Size = new Size(94, 29);
            btnMostrar.TabIndex = 13;
            btnMostrar.Text = "Mostrar";
            btnMostrar.UseVisualStyleBackColor = true;
            btnMostrar.Click += btnMostrar_Click;
            // 
            // comboBox6
            // 
            comboBox6.FormattingEnabled = true;
            comboBox6.Location = new Point(859, 99);
            comboBox6.Name = "comboBox6";
            comboBox6.Size = new Size(151, 28);
            comboBox6.TabIndex = 14;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(907, 57);
            label8.Name = "label8";
            label8.Size = new Size(50, 20);
            label8.TabIndex = 15;
            label8.Text = "Precio";
            // 
            // Películas
            // 
            Películas.HeaderText = "Películas";
            Películas.MinimumWidth = 6;
            Películas.Name = "Películas";
            Películas.Width = 125;
            // 
            // Cine
            // 
            Cine.HeaderText = "Cine";
            Cine.MinimumWidth = 6;
            Cine.Name = "Cine";
            Cine.Width = 125;
            // 
            // Horario
            // 
            Horario.HeaderText = "Horario";
            Horario.MinimumWidth = 6;
            Horario.Name = "Horario";
            Horario.Width = 125;
            // 
            // PelículaAnimada
            // 
            PelículaAnimada.HeaderText = "Película Animada";
            PelículaAnimada.MinimumWidth = 6;
            PelículaAnimada.Name = "PelículaAnimada";
            PelículaAnimada.Width = 125;
            // 
            // CineAnimado
            // 
            CineAnimado.HeaderText = "Cine Animado";
            CineAnimado.MinimumWidth = 6;
            CineAnimado.Name = "CineAnimado";
            CineAnimado.Width = 125;
            // 
            // Precio
            // 
            Precio.HeaderText = "Precio";
            Precio.MinimumWidth = 6;
            Precio.Name = "Precio";
            Precio.Width = 125;
            // 
            // FormConsultas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1113, 524);
            Controls.Add(label8);
            Controls.Add(comboBox6);
            Controls.Add(btnMostrar);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(comboBox5);
            Controls.Add(comboBox4);
            Controls.Add(comboBox3);
            Controls.Add(comboBox2);
            Controls.Add(comboBox1);
            Controls.Add(dgvConsultas);
            Name = "FormConsultas";
            Text = "FormConsultas";
            ((System.ComponentModel.ISupportInitialize)dgvConsultas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvConsultas;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private ComboBox comboBox3;
        private ComboBox comboBox4;
        private ComboBox comboBox5;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Button btnMostrar;
        private ComboBox comboBox6;
        private Label label8;
        private DataGridViewTextBoxColumn Películas;
        private DataGridViewTextBoxColumn Cine;
        private DataGridViewTextBoxColumn Horario;
        private DataGridViewTextBoxColumn PelículaAnimada;
        private DataGridViewTextBoxColumn CineAnimado;
        private DataGridViewTextBoxColumn Precio;
    }
}