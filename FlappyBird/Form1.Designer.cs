namespace FlappyBird
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            oyunTimer = new System.Windows.Forms.Timer(components);
            menuStrip1 = new MenuStrip();
            menuOyun = new ToolStripMenuItem();
            menuYeniOyun = new ToolStripMenuItem();
            menuCikis = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            //
            // oyunTimer
            //
            oyunTimer.Interval = 20;
            oyunTimer.Tick += oyunTimer_Tick;
            //
            // menuStrip1
            //
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuOyun });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(400, 24);
            menuStrip1.TabIndex = 0;
            //
            // menuOyun
            //
            menuOyun.DropDownItems.AddRange(new ToolStripItem[] { menuYeniOyun, menuCikis });
            menuOyun.Name = "menuOyun";
            menuOyun.Size = new Size(45, 20);
            menuOyun.Text = "Oyun";
            //
            // menuYeniOyun
            //
            menuYeniOyun.Name = "menuYeniOyun";
            menuYeniOyun.ShortcutKeys = Keys.F2;
            menuYeniOyun.Size = new Size(180, 22);
            menuYeniOyun.Text = "Yeni Oyun";
            menuYeniOyun.Click += menuYeniOyun_Click;
            //
            // menuCikis
            //
            menuCikis.Name = "menuCikis";
            menuCikis.Size = new Size(180, 22);
            menuCikis.Text = "Çıkış";
            menuCikis.Click += menuCikis_Click;
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 624);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            KeyPreview = true;
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Flappy Bird";
            Load += Form1_Load;
            Paint += Form1_Paint;
            KeyDown += Form1_KeyDown;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Timer oyunTimer;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem menuOyun;
        private ToolStripMenuItem menuYeniOyun;
        private ToolStripMenuItem menuCikis;
    }
}
