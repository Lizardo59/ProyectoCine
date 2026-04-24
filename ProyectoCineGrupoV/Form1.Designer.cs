namespace ProyectoCineGrupoV
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            menuStrip1 = new MenuStrip();
            películasToolStripMenuItem = new ToolStripMenuItem();
            idiomaToolStripMenuItem = new ToolStripMenuItem();
            idiomaToolStripMenuItem1 = new ToolStripMenuItem();
            esToolStripMenuItem1 = new ToolStripMenuItem();
            enToolStripMenuItem1 = new ToolStripMenuItem();
            eSToolStripMenuItem = new ToolStripMenuItem();
            eNToolStripMenuItem = new ToolStripMenuItem();
            pictureBox1 = new PictureBox();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { películasToolStripMenuItem, idiomaToolStripMenuItem, idiomaToolStripMenuItem1 });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // películasToolStripMenuItem
            // 
            películasToolStripMenuItem.Name = "películasToolStripMenuItem";
            películasToolStripMenuItem.Size = new Size(79, 24);
            películasToolStripMenuItem.Text = "Películas";
            películasToolStripMenuItem.Click += películasToolStripMenuItem_Click;
            // 
            // idiomaToolStripMenuItem
            // 
            idiomaToolStripMenuItem.Name = "idiomaToolStripMenuItem";
            idiomaToolStripMenuItem.Size = new Size(14, 24);
            // 
            // idiomaToolStripMenuItem1
            // 
            idiomaToolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { esToolStripMenuItem1, enToolStripMenuItem1 });
            idiomaToolStripMenuItem1.Name = "idiomaToolStripMenuItem1";
            idiomaToolStripMenuItem1.Size = new Size(70, 24);
            idiomaToolStripMenuItem1.Text = "Idioma";
            idiomaToolStripMenuItem1.Click += idiomaToolStripMenuItem1_Click;
            // 
            // esToolStripMenuItem1
            // 
            esToolStripMenuItem1.Name = "esToolStripMenuItem1";
            esToolStripMenuItem1.Size = new Size(108, 26);
            esToolStripMenuItem1.Text = "Es";
            esToolStripMenuItem1.Click += esToolStripMenuItem1_Click;
            // 
            // enToolStripMenuItem1
            // 
            enToolStripMenuItem1.Name = "enToolStripMenuItem1";
            enToolStripMenuItem1.Size = new Size(108, 26);
            enToolStripMenuItem1.Text = "En";
            enToolStripMenuItem1.Click += enToolStripMenuItem1_Click;
            // 
            // eSToolStripMenuItem
            // 
            eSToolStripMenuItem.Name = "eSToolStripMenuItem";
            eSToolStripMenuItem.Size = new Size(32, 19);
            // 
            // eNToolStripMenuItem
            // 
            eNToolStripMenuItem.Name = "eNToolStripMenuItem";
            eNToolStripMenuItem.Size = new Size(32, 19);
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 28);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(800, 422);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkRed;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBox1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Entrada";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem películasToolStripMenuItem;
        private PictureBox pictureBox1;
        private ToolStripMenuItem idiomaToolStripMenuItem;
        private ToolStripMenuItem eSToolStripMenuItem;
        private ToolStripMenuItem eNToolStripMenuItem;
        private ToolStripMenuItem idiomaToolStripMenuItem1;
        private ToolStripMenuItem esToolStripMenuItem1;
        private ToolStripMenuItem enToolStripMenuItem1;
    }
}
