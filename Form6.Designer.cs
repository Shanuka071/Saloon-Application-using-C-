namespace SaloonApplication2
{
    partial class Form6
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
            label3 = new Label();
            label1 = new Label();
            label2 = new Label();
            label4 = new Label();
            textBox1 = new TextBox();
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            button2 = new Button();
            button3 = new Button();
            button1 = new Button();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.ControlLightLight;
            label3.Font = new Font("Lucida Calligraphy", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(24, 31);
            label3.Name = "label3";
            label3.Size = new Size(312, 36);
            label3.TabIndex = 6;
            label3.Text = "BEAUTY SALOON";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ControlLightLight;
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(51, 163);
            label1.Name = "label1";
            label1.Size = new Size(76, 25);
            label1.TabIndex = 7;
            label1.Text = "Package";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.ControlLightLight;
            label2.Location = new Point(51, 98);
            label2.Name = "label2";
            label2.Size = new Size(63, 25);
            label2.TabIndex = 8;
            label2.Text = "Name:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = SystemColors.ControlLightLight;
            label4.Location = new Point(51, 225);
            label4.Name = "label4";
            label4.Size = new Size(91, 25);
            label4.TabIndex = 9;
            label4.Text = "Total Price";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(142, 98);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(194, 31);
            textBox1.TabIndex = 10;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Bridal", "Facial", "Full Body Massage", "Leg and Foot", "Neck and Shoulder", "Mackup and Natural Mackup" });
            comboBox1.Location = new Point(142, 160);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(194, 33);
            comboBox1.TabIndex = 11;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "2000", "5000", "6500" });
            comboBox2.Location = new Point(142, 217);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(194, 33);
            comboBox2.TabIndex = 12;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(255, 255, 128);
            button2.Location = new Point(427, 344);
            button2.Name = "button2";
            button2.Size = new Size(130, 34);
            button2.TabIndex = 13;
            button2.Text = "UPDATE";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(255, 128, 128);
            button3.Location = new Point(643, 344);
            button3.Name = "button3";
            button3.Size = new Size(112, 34);
            button3.TabIndex = 14;
            button3.Text = "RESET";
            button3.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.BackgroundImage = Properties.Resources.Back_arrow;
            button1.BackgroundImageLayout = ImageLayout.Zoom;
            button1.Location = new Point(35, 331);
            button1.Name = "button1";
            button1.Size = new Size(130, 47);
            button1.TabIndex = 15;
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(378, 65);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(408, 256);
            dataGridView1.TabIndex = 16;
            // 
            // Form6
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Untitled_design__1_;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridView1);
            Controls.Add(button1);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(comboBox2);
            Controls.Add(comboBox1);
            Controls.Add(textBox1);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(label3);
            Name = "Form6";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "A.S.P.Software PVT";
            Load += Form6_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label3;
        private Label label1;
        private Label label2;
        private Label label4;
        private TextBox textBox1;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private Button button2;
        private Button button3;
        private Button button1;
        private DataGridView dataGridView1;
    }
}