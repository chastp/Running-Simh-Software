namespace Running_Simh_Software
{
    partial class Form1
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.emulationsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.telnetToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.documentsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.decToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.hPToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.iBMToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pDP10ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.emulationsToolStripMenuItem,
            this.telnetToolStripMenuItem,
            this.documentsToolStripMenuItem,
            this.exitToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // emulationsToolStripMenuItem
            // 
            this.emulationsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.decToolStripMenuItem,
            this.hPToolStripMenuItem,
            this.iBMToolStripMenuItem});
            this.emulationsToolStripMenuItem.Name = "emulationsToolStripMenuItem";
            this.emulationsToolStripMenuItem.Size = new System.Drawing.Size(96, 24);
            this.emulationsToolStripMenuItem.Text = "Emulations";
            // 
            // telnetToolStripMenuItem
            // 
            this.telnetToolStripMenuItem.Name = "telnetToolStripMenuItem";
            this.telnetToolStripMenuItem.Size = new System.Drawing.Size(63, 24);
            this.telnetToolStripMenuItem.Text = "Telnet";
            // 
            // documentsToolStripMenuItem
            // 
            this.documentsToolStripMenuItem.Name = "documentsToolStripMenuItem";
            this.documentsToolStripMenuItem.Size = new System.Drawing.Size(98, 24);
            this.documentsToolStripMenuItem.Text = "Documents";
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(47, 24);
            this.exitToolStripMenuItem.Text = "Exit";
            // 
            // decToolStripMenuItem
            // 
            this.decToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.pDP10ToolStripMenuItem});
            this.decToolStripMenuItem.Name = "decToolStripMenuItem";
            this.decToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.decToolStripMenuItem.Text = "Dec";
            // 
            // hPToolStripMenuItem
            // 
            this.hPToolStripMenuItem.Name = "hPToolStripMenuItem";
            this.hPToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.hPToolStripMenuItem.Text = "HP";
            // 
            // iBMToolStripMenuItem
            // 
            this.iBMToolStripMenuItem.Name = "iBMToolStripMenuItem";
            this.iBMToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.iBMToolStripMenuItem.Text = "IBM";
            // 
            // pDP10ToolStripMenuItem
            // 
            this.pDP10ToolStripMenuItem.Name = "pDP10ToolStripMenuItem";
            this.pDP10ToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.pDP10ToolStripMenuItem.Text = "PDP10";
            this.pDP10ToolStripMenuItem.Click += new System.EventHandler(this.pDP10ToolStripMenuItem_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Form1";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem emulationsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem decToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pDP10ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem hPToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem iBMToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem telnetToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem documentsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
    }
}

