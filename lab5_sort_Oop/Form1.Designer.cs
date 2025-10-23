namespace lab5_sort_Oop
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
            btnGenerate = new Button();
            button2 = new Button();
            button3 = new Button();
            txtKey = new TextBox();
            listBoxOriginal = new ListBox();
            listBoxSorted = new ListBox();
            label1 = new Label();
            lblResult = new Label();
            lblTimeSort = new Label();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // btnGenerate
            // 
            btnGenerate.Location = new Point(12, 12);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(131, 42);
            btnGenerate.TabIndex = 0;
            btnGenerate.Text = "Generate Array";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // button2
            // 
            button2.Location = new Point(282, 12);
            button2.Name = "button2";
            button2.Size = new Size(131, 42);
            button2.TabIndex = 1;
            button2.Text = "Sort Array";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(542, 12);
            button3.Name = "button3";
            button3.Size = new Size(131, 42);
            button3.TabIndex = 2;
            button3.Text = "Search Key";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // txtKey
            // 
            txtKey.Location = new Point(54, 76);
            txtKey.Name = "txtKey";
            txtKey.Size = new Size(135, 27);
            txtKey.TabIndex = 3;
            // 
            // listBoxOriginal
            // 
            listBoxOriginal.AllowDrop = true;
            listBoxOriginal.FormattingEnabled = true;
            listBoxOriginal.Location = new Point(12, 137);
            listBoxOriginal.Name = "listBoxOriginal";
            listBoxOriginal.ScrollAlwaysVisible = true;
            listBoxOriginal.Size = new Size(661, 64);
            listBoxOriginal.TabIndex = 4;
            // 
            // listBoxSorted
            // 
            listBoxSorted.FormattingEnabled = true;
            listBoxSorted.Location = new Point(12, 246);
            listBoxSorted.Name = "listBoxSorted";
            listBoxSorted.ScrollAlwaysVisible = true;
            listBoxSorted.Size = new Size(661, 64);
            listBoxSorted.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 79);
            label1.Name = "label1";
            label1.Size = new Size(36, 20);
            label1.TabIndex = 6;
            label1.Text = "Key:";
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(12, 391);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(49, 20);
            lblResult.TabIndex = 7;
            lblResult.Text = "Result";
            // 
            // lblTimeSort
            // 
            lblTimeSort.AutoSize = true;
            lblTimeSort.Location = new Point(12, 350);
            lblTimeSort.Name = "lblTimeSort";
            lblTimeSort.Size = new Size(71, 20);
            lblTimeSort.TabIndex = 8;
            lblTimeSort.Text = "Time sort";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(297, 114);
            label2.Name = "label2";
            label2.Size = new Size(101, 20);
            label2.TabIndex = 9;
            label2.Text = "Original Array";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(306, 223);
            label3.Name = "label3";
            label3.Size = new Size(92, 20);
            label3.TabIndex = 10;
            label3.Text = "Sorted Array";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(685, 439);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(lblTimeSort);
            Controls.Add(lblResult);
            Controls.Add(label1);
            Controls.Add(listBoxSorted);
            Controls.Add(listBoxOriginal);
            Controls.Add(txtKey);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(btnGenerate);
            Name = "Form1";
            Text = "Робота з масивом (сортування і пошук) ";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnGenerate;
        private Button button2;
        private Button button3;
        private TextBox txtKey;
        private ListBox listBoxOriginal;
        private ListBox listBoxSorted;
        private Label label1;
        private Label lblResult;
        private Label lblTimeSort;
        private Label label2;
        private Label label3;
    }
}
