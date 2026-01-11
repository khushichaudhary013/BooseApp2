namespace ASE_Assessment_Khushi_Chaudhary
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
            RunBut = new Button();
            ProgramWindow = new TextBox();
            OutputWindow = new PictureBox();
            LogWindow = new TextBox();
            label1 = new Label();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            label2 = new Label();
            label3 = new Label();
            toolStripMenuItem1 = new ToolStripMenuItem();
            fileToolStripMenuItem = new ToolStripMenuItem();
            openToolStripMenuItem = new ToolStripMenuItem();
            saveAsToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1 = new MenuStrip();
            textBox1 = new TextBox();
            ((System.ComponentModel.ISupportInitialize)OutputWindow).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // RunBut
            // 
            RunBut.BackColor = Color.DimGray;
            RunBut.FlatStyle = FlatStyle.Popup;
            RunBut.Font = new Font("Consolas", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            RunBut.ForeColor = Color.Snow;
            RunBut.Location = new Point(26, 662);
            RunBut.Name = "RunBut";
            RunBut.Size = new Size(196, 67);
            RunBut.TabIndex = 0;
            RunBut.Text = "RUN";
            RunBut.UseVisualStyleBackColor = false;
            RunBut.Click += RunBut_Click;
            // 
            // ProgramWindow
            // 
            ProgramWindow.BackColor = Color.Black;
            ProgramWindow.Font = new Font("Consolas", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ProgramWindow.ForeColor = Color.White;
            ProgramWindow.Location = new Point(26, 154);
            ProgramWindow.Multiline = true;
            ProgramWindow.Name = "ProgramWindow";
            ProgramWindow.ScrollBars = ScrollBars.Vertical;
            ProgramWindow.Size = new Size(736, 486);
            ProgramWindow.TabIndex = 1;
            // 
            // OutputWindow
            // 
            OutputWindow.BackColor = Color.FloralWhite;
            OutputWindow.BorderStyle = BorderStyle.Fixed3D;
            OutputWindow.Location = new Point(802, 154);
            OutputWindow.Name = "OutputWindow";
            OutputWindow.Size = new Size(474, 486);
            OutputWindow.TabIndex = 2;
            OutputWindow.TabStop = false;
            OutputWindow.Paint += OutputWindow_Paint;
            // 
            // LogWindow
            // 
            LogWindow.BackColor = SystemColors.ActiveCaptionText;
            LogWindow.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LogWindow.ForeColor = Color.WhiteSmoke;
            LogWindow.Location = new Point(1310, 154);
            LogWindow.Multiline = true;
            LogWindow.Name = "LogWindow";
            LogWindow.ReadOnly = true;
            LogWindow.ScrollBars = ScrollBars.Vertical;
            LogWindow.Size = new Size(590, 486);
            LogWindow.TabIndex = 3;
            // 
            // label1
            // 
            label1.BorderStyle = BorderStyle.Fixed3D;
            label1.Location = new Point(26, 749);
            label1.Name = "label1";
            label1.Size = new Size(398, 2);
            label1.TabIndex = 21;
            // 
            // textBox2
            // 
            textBox2.BackColor = Color.Silver;
            textBox2.BorderStyle = BorderStyle.None;
            textBox2.Font = new Font("Calibri", 11F);
            textBox2.Location = new Point(26, 82);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(283, 43);
            textBox2.TabIndex = 24;
            textBox2.Text = "Command Window";
            // 
            // textBox3
            // 
            textBox3.BackColor = Color.Silver;
            textBox3.BorderStyle = BorderStyle.None;
            textBox3.Font = new Font("Calibri", 11F);
            textBox3.Location = new Point(824, 84);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(236, 41);
            textBox3.TabIndex = 25;
            textBox3.Text = "Output Window";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Calibri", 11F);
            label2.Location = new Point(26, 769);
            label2.Name = "label2";
            label2.Size = new Size(452, 40);
            label2.TabIndex = 26;
            label2.Text = "For help, click on the Help menu.";
            // 
            // label3
            // 
            label3.BorderStyle = BorderStyle.Fixed3D;
            label3.Location = new Point(0, 44);
            label3.Name = "label3";
            label3.Size = new Size(1941, 10);
            label3.TabIndex = 27;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(22, 44);
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { openToolStripMenuItem, saveAsToolStripMenuItem });
            fileToolStripMenuItem.Font = new Font("Calibri", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.F;
            fileToolStripMenuItem.Size = new Size(86, 44);
            fileToolStripMenuItem.Text = "&File";
            // 
            // openToolStripMenuItem
            // 
            openToolStripMenuItem.Name = "openToolStripMenuItem";
            openToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.O;
            openToolStripMenuItem.Size = new Size(364, 48);
            openToolStripMenuItem.Text = "&Open";
            openToolStripMenuItem.Click += openToolStripMenuItem_Click;
            // 
            // saveAsToolStripMenuItem
            // 
            saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
            saveAsToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.S;
            saveAsToolStripMenuItem.Size = new Size(364, 48);
            saveAsToolStripMenuItem.Text = "&Save As";
            saveAsToolStripMenuItem.Click += saveAsToolStripMenuItem_Click;
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.Font = new Font("Calibri", 11F);
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.ShortcutKeys = Keys.Alt | Keys.F1;
            helpToolStripMenuItem.Size = new Size(101, 44);
            helpToolStripMenuItem.Text = "&Help";
            helpToolStripMenuItem.Click += helpToolStripMenuItem_Click;
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Font = new Font("Calibri", 11F);
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.Q;
            exitToolStripMenuItem.Size = new Size(88, 44);
            exitToolStripMenuItem.Text = "&Exit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.Silver;
            menuStrip1.Font = new Font("Consolas", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { toolStripMenuItem1, fileToolStripMenuItem, helpToolStripMenuItem, exitToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(6, 4, 0, 4);
            menuStrip1.Size = new Size(1931, 52);
            menuStrip1.TabIndex = 23;
            menuStrip1.Text = "menuStrip1";
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.Silver;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = new Font("Calibri", 11F);
            textBox1.Location = new Point(1330, 82);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(236, 41);
            textBox1.TabIndex = 28;
            textBox1.Text = "Log Window";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(17F, 37F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(1931, 842);
            Controls.Add(textBox1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(RunBut);
            Controls.Add(label1);
            Controls.Add(LogWindow);
            Controls.Add(OutputWindow);
            Controls.Add(ProgramWindow);
            Controls.Add(menuStrip1);
            Font = new Font("Consolas", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.Black;
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "BOOSE_Interpreter";
            ((System.ComponentModel.ISupportInitialize)OutputWindow).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button RunBut;
        public TextBox ProgramWindow;
        private PictureBox OutputWindow;
        public static TextBox LogWindow;
        private Label label1;
        private TextBox textBox3;
        private TextBox textBox2;
        private Label label2;
        private Label label3;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem openToolStripMenuItem;
        private ToolStripMenuItem saveAsToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;
        private MenuStrip menuStrip1;
        private TextBox textBox1;
    }
}
