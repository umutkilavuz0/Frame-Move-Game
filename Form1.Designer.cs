namespace FrameGame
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
            components = new System.ComponentModel.Container();
            player = new Panel();
            Loop = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // player
            // 
            player.BackColor = Color.Blue;
            player.Location = new Point(133, 81);
            player.Name = "player";
            player.Size = new Size(60, 60);
            player.TabIndex = 0;
            // 
            // Loop
            // 
            Loop.Interval = 16;
            Loop.Tick += Loop_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 561);
            Controls.Add(player);
            DoubleBuffered = true;
            KeyPreview = true;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Adım 1 – Temel Hareket";
            Load += Form1_Load;
            KeyDown += Form1_KeyDown;
            KeyUp += Form1_KeyUp;
            ResumeLayout(false);
        }

        #endregion

        private Panel player;
        private System.Windows.Forms.Timer Loop;
    }
}
