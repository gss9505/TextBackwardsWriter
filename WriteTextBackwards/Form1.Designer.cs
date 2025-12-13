namespace WriteTextBackwards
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
            label1 = new Label();
            richTextBox2 = new RichTextBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            label2 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(51, 45);
            label1.Name = "label1";
            label1.Size = new Size(198, 32);
            label1.TabIndex = 0;
            label1.Text = "Reverse your text";
            // 
            // richTextBox2
            // 
            richTextBox2.Location = new Point(51, 93);
            richTextBox2.Name = "richTextBox2";
            richTextBox2.Size = new Size(692, 271);
            richTextBox2.TabIndex = 5;
            richTextBox2.Text = "";
            // 
            // button1
            // 
            button1.Location = new Point(779, 93);
            button1.Name = "button1";
            button1.Size = new Size(289, 60);
            button1.TabIndex = 6;
            button1.Text = "Reverse Text";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(779, 308);
            button2.Name = "button2";
            button2.Size = new Size(289, 56);
            button2.TabIndex = 7;
            button2.Text = "Flush Text";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(779, 200);
            button3.Name = "button3";
            button3.Size = new Size(289, 60);
            button3.TabIndex = 8;
            button3.Text = "Reverse Wording";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(51, 385);
            label2.Name = "label2";
            label2.Size = new Size(216, 32);
            label2.TabIndex = 10;
            label2.Text = "Characters: Words: ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 450);
            Controls.Add(label2);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(richTextBox2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Backwards Writer";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private RichTextBox richTextBox2;
        private Button button1;
        private Button button2;
        private Button button3;
        private Label label2;
    }
}
