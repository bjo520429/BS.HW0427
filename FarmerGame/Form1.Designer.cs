namespace FarmerGame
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
            button1 = new Button();
            listBox1 = new ListBox();
            listBox2 = new ListBox();
            button2 = new Button();
            listBox3 = new ListBox();
            button3 = new Button();
            button4 = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(373, 232);
            button1.Name = "button1";
            button1.Size = new Size(150, 100);
            button1.TabIndex = 0;
            button1.Text = "-->";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(82, 70);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(240, 784);
            listBox1.TabIndex = 1;
            // 
            // listBox2
            // 
            listBox2.FormattingEnabled = true;
            listBox2.Location = new Point(569, 70);
            listBox2.Name = "listBox2";
            listBox2.Size = new Size(240, 784);
            listBox2.TabIndex = 2;
            // 
            // button2
            // 
            button2.Location = new Point(373, 388);
            button2.Name = "button2";
            button2.Size = new Size(150, 100);
            button2.TabIndex = 3;
            button2.Text = "<--";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // listBox3
            // 
            listBox3.FormattingEnabled = true;
            listBox3.Location = new Point(869, 70);
            listBox3.Name = "listBox3";
            listBox3.Size = new Size(558, 784);
            listBox3.TabIndex = 4;
            // 
            // button3
            // 
            button3.Location = new Point(373, 616);
            button3.Name = "button3";
            button3.Size = new Size(150, 100);
            button3.TabIndex = 5;
            button3.Text = "-->\r\n<--";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Location = new Point(373, 798);
            button4.Name = "button4";
            button4.Size = new Size(150, 56);
            button4.TabIndex = 6;
            button4.Text = "Back";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(14F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1474, 929);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(listBox3);
            Controls.Add(button2);
            Controls.Add(listBox2);
            Controls.Add(listBox1);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
        private ListBox listBox1;
        private ListBox listBox2;
        private Button button2;
        private ListBox listBox3;
        private Button button3;
        private Button button4;
    }
}
