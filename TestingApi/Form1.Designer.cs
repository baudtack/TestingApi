namespace TestingApi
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
            codeLabel = new Label();
            txtCode = new TextBox();
            button2 = new Button();
            pictureBox1 = new PictureBox();
            lblVisitor = new Label();
            pictureBox2 = new PictureBox();
            button3 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(614, 121);
            button1.Name = "button1";
            button1.Size = new Size(174, 40);
            button1.TabIndex = 0;
            button1.Text = "Create Room";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // codeLabel
            // 
            codeLabel.AutoSize = true;
            codeLabel.Location = new Point(525, 32);
            codeLabel.Name = "codeLabel";
            codeLabel.Size = new Size(68, 30);
            codeLabel.TabIndex = 1;
            codeLabel.Text = "label1";
            // 
            // txtCode
            // 
            txtCode.Location = new Point(619, 29);
            txtCode.Name = "txtCode";
            txtCode.Size = new Size(169, 35);
            txtCode.TabIndex = 2;
            // 
            // button2
            // 
            button2.Location = new Point(613, 176);
            button2.Name = "button2";
            button2.Size = new Size(175, 40);
            button2.TabIndex = 3;
            button2.Text = "Join Room";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Location = new Point(12, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(483, 448);
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // lblVisitor
            // 
            lblVisitor.AutoSize = true;
            lblVisitor.Location = new Point(170, 467);
            lblVisitor.Name = "lblVisitor";
            lblVisitor.Size = new Size(68, 30);
            lblVisitor.TabIndex = 5;
            lblVisitor.Text = "label1";
            // 
            // pictureBox2
            // 
            pictureBox2.BorderStyle = BorderStyle.FixedSingle;
            pictureBox2.Location = new Point(822, 10);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(579, 441);
            pictureBox2.TabIndex = 6;
            pictureBox2.TabStop = false;
            // 
            // button3
            // 
            button3.Location = new Point(614, 240);
            button3.Name = "button3";
            button3.Size = new Size(174, 40);
            button3.TabIndex = 7;
            button3.Text = "Open Image";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1456, 519);
            Controls.Add(button3);
            Controls.Add(pictureBox2);
            Controls.Add(lblVisitor);
            Controls.Add(pictureBox1);
            Controls.Add(button2);
            Controls.Add(txtCode);
            Controls.Add(codeLabel);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label codeLabel;
        private TextBox txtCode;
        private Button button2;
        private PictureBox pictureBox1;
        private Label lblVisitor;
        private PictureBox pictureBox2;
        private Button button3;
    }
}
