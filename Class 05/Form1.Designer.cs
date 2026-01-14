namespace Class_05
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
            txtPurchase = new TextBox();
            label2 = new Label();
            btnCalculat = new Button();
            checkBox1 = new CheckBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(37, 38);
            label1.Name = "label1";
            label1.Size = new Size(123, 20);
            label1.TabIndex = 0;
            label1.Text = "ยอดซื้อสินค้า (บาท)";
            // 
            // txtPurchase
            // 
            txtPurchase.Location = new Point(185, 35);
            txtPurchase.Name = "txtPurchase";
            txtPurchase.Size = new Size(125, 27);
            txtPurchase.TabIndex = 1;
            // 
            // label2
            // 
            label2.Location = new Point(37, 134);
            label2.Name = "label2";
            label2.Size = new Size(323, 218);
            label2.TabIndex = 4;
            // 
            // btnCalculat
            // 
            btnCalculat.Location = new Point(371, 38);
            btnCalculat.Name = "btnCalculat";
            btnCalculat.Size = new Size(94, 29);
            btnCalculat.TabIndex = 5;
            btnCalculat.Text = "button1";
            btnCalculat.UseVisualStyleBackColor = true;
            btnCalculat.Click += btnCalculat_Click_1;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(50, 83);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(72, 24);
            checkBox1.TabIndex = 6;
            checkBox1.Text = "สมาชิก";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(820, 473);
            Controls.Add(checkBox1);
            Controls.Add(btnCalculat);
            Controls.Add(label2);
            Controls.Add(txtPurchase);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtPurchase;
        private CheckBox chkMember;
        private Button btnCalculate;
        private Label label2;
        private Button btnCalculat;
        private CheckBox checkBox1;
    }
}
