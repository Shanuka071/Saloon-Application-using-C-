namespace SaloonApplication2
{
    partial class Form8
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
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            label3 = new Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackgroundImage = Properties.Resources.Customer1;
            button1.BackgroundImageLayout = ImageLayout.Zoom;
            button1.Location = new Point(129, 88);
            button1.Name = "button1";
            button1.Size = new Size(159, 83);
            button1.TabIndex = 0;
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackgroundImage = Properties.Resources.calender;
            button2.BackgroundImageLayout = ImageLayout.Zoom;
            button2.Location = new Point(490, 88);
            button2.Name = "button2";
            button2.Size = new Size(159, 83);
            button2.TabIndex = 1;
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackgroundImage = Properties.Resources.Calculator;
            button3.BackgroundImageLayout = ImageLayout.Zoom;
            button3.Location = new Point(129, 249);
            button3.Name = "button3";
            button3.Size = new Size(159, 83);
            button3.TabIndex = 2;
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.BackgroundImage = Properties.Resources.setting;
            button4.BackgroundImageLayout = ImageLayout.Zoom;
            button4.Location = new Point(506, 249);
            button4.Name = "button4";
            button4.Size = new Size(159, 83);
            button4.TabIndex = 3;
            button4.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.ControlLightLight;
            label3.Font = new Font("Lucida Calligraphy", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(50, 21);
            label3.Name = "label3";
            label3.Size = new Size(312, 36);
            label3.TabIndex = 5;
            label3.Text = "BEAUTY SALOON";
            // 
            // Form8
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Untitled_design__1_;
            ClientSize = new Size(800, 450);
            Controls.Add(label3);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "Form8";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "A.S.P. SOFTWARE PVT";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Label label3;
    }
}