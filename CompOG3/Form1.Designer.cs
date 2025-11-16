namespace CompOG3
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel buttonPanel;
        private System.Windows.Forms.Button btnCircle;
        private System.Windows.Forms.Button btnHorizontalLine;
        private System.Windows.Forms.Button btnVerticalLine;
        private System.Windows.Forms.Button btnFillOrange;
        private System.Windows.Forms.Button btnFillBlue;
        private System.Windows.Forms.Button btnFillRed1;
        private System.Windows.Forms.Button btnFillRed2;
        private System.Windows.Forms.Button btnClear;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            buttonPanel = new Panel();
            btnCircle = new Button();
            btnFillRed1 = new Button();
            btnHorizontalLine = new Button();
            btnVerticalLine = new Button();
            btnFillOrange = new Button();
            btnFillBlue = new Button();
            btnFillRed2 = new Button();
            btnClear = new Button();
            buttonPanel.SuspendLayout();
            SuspendLayout();
            // 
            // buttonPanel
            // 
            buttonPanel.Controls.Add(btnCircle);
            buttonPanel.Controls.Add(btnFillRed1);
            buttonPanel.Controls.Add(btnHorizontalLine);
            buttonPanel.Controls.Add(btnVerticalLine);
            buttonPanel.Controls.Add(btnFillOrange);
            buttonPanel.Controls.Add(btnFillBlue);
            buttonPanel.Controls.Add(btnFillRed2);
            buttonPanel.Controls.Add(btnClear);
            buttonPanel.Dock = DockStyle.Top;
            buttonPanel.Location = new Point(0, 0);
            buttonPanel.Margin = new Padding(5, 4, 5, 4);
            buttonPanel.Name = "buttonPanel";
            buttonPanel.Size = new Size(667, 123);
            buttonPanel.TabIndex = 0;
            // 
            // btnCircle
            // 
            btnCircle.Location = new Point(5, 19);
            btnCircle.Margin = new Padding(5, 4, 5, 4);
            btnCircle.Name = "btnCircle";
            btnCircle.Size = new Size(163, 47);
            btnCircle.TabIndex = 0;
            btnCircle.Text = "Нарисовать круг";
            btnCircle.UseVisualStyleBackColor = true;
            // 
            // btnFillRed1
            // 
            btnFillRed1.Location = new Point(334, 72);
            btnFillRed1.Margin = new Padding(5, 4, 5, 4);
            btnFillRed1.Name = "btnFillRed1";
            btnFillRed1.Size = new Size(163, 47);
            btnFillRed1.TabIndex = 5;
            btnFillRed1.Text = "Залить короедом1";
            btnFillRed1.UseVisualStyleBackColor = true;
            // 
            // btnHorizontalLine
            // 
            btnHorizontalLine.Location = new Point(169, 19);
            btnHorizontalLine.Margin = new Padding(5, 4, 5, 4);
            btnHorizontalLine.Name = "btnHorizontalLine";
            btnHorizontalLine.Size = new Size(163, 47);
            btnHorizontalLine.TabIndex = 1;
            btnHorizontalLine.Text = "Еще круг";
            btnHorizontalLine.UseVisualStyleBackColor = true;
            btnHorizontalLine.Click += btnHorizontalLine_Click;
            // 
            // btnVerticalLine
            // 
            btnVerticalLine.Location = new Point(334, 19);
            btnVerticalLine.Margin = new Padding(5, 4, 5, 4);
            btnVerticalLine.Name = "btnVerticalLine";
            btnVerticalLine.Size = new Size(163, 47);
            btnVerticalLine.TabIndex = 2;
            btnVerticalLine.Text = "Линия";
            btnVerticalLine.UseVisualStyleBackColor = true;
            // 
            // btnFillOrange
            // 
            btnFillOrange.Location = new Point(5, 72);
            btnFillOrange.Margin = new Padding(5, 4, 5, 4);
            btnFillOrange.Name = "btnFillOrange";
            btnFillOrange.Size = new Size(163, 47);
            btnFillOrange.TabIndex = 3;
            btnFillOrange.Text = "Кружочки";
            btnFillOrange.UseVisualStyleBackColor = true;
            // 
            // btnFillBlue
            // 
            btnFillBlue.Location = new Point(169, 72);
            btnFillBlue.Margin = new Padding(5, 4, 5, 4);
            btnFillBlue.Name = "btnFillBlue";
            btnFillBlue.Size = new Size(163, 47);
            btnFillBlue.TabIndex = 4;
            btnFillBlue.Text = "Залить синим";
            btnFillBlue.UseVisualStyleBackColor = true;
            btnFillBlue.Click += btnFillBlue_Click;
            // 
            // btnFillRed2
            // 
            btnFillRed2.Location = new Point(499, 73);
            btnFillRed2.Margin = new Padding(5, 4, 5, 4);
            btnFillRed2.Name = "btnFillRed2";
            btnFillRed2.Size = new Size(163, 47);
            btnFillRed2.TabIndex = 6;
            btnFillRed2.Text = "Залить короедом2";
            btnFillRed2.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(499, 19);
            btnClear.Margin = new Padding(5, 4, 5, 4);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(163, 47);
            btnClear.TabIndex = 7;
            btnClear.Text = "Очистить";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(667, 863);
            Controls.Add(buttonPanel);
            Margin = new Padding(5, 4, 5, 4);
            Name = "Form1";
            Text = "Компьютерная графика — Лабораторная №3";
            buttonPanel.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
