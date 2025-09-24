namespace Lesson
{
    partial class Form2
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
            txtProductID = new TextBox();
            label1 = new Label();
            txtProductName = new TextBox();
            label2 = new Label();
            cmbCategory = new ComboBox();
            label3 = new Label();
            numQuantity = new NumericUpDown();
            label4 = new Label();
            txtPrice = new TextBox();
            label5 = new Label();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            SuspendLayout();
            // 
            // txtProductID
            // 
            txtProductID.Location = new Point(12, 45);
            txtProductID.Name = "txtProductID";
            txtProductID.Size = new Size(401, 23);
            txtProductID.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 27);
            label1.Name = "label1";
            label1.Size = new Size(75, 15);
            label1.TabIndex = 1;
            label1.Text = "PRODUCT ID";
            // 
            // txtProductName
            // 
            txtProductName.Location = new Point(12, 115);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(401, 23);
            txtProductName.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 97);
            label2.Name = "label2";
            label2.Size = new Size(98, 15);
            label2.TabIndex = 1;
            label2.Text = "PRODUCT NAME";
            // 
            // cmbCategory
            // 
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(12, 182);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(401, 23);
            cmbCategory.TabIndex = 3;
            cmbCategory.SelectedIndexChanged += cmbCategory_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 164);
            label3.Name = "label3";
            label3.Size = new Size(66, 15);
            label3.TabIndex = 1;
            label3.Text = "CATEGORY";
            // 
            // numQuantity
            // 
            numQuantity.Location = new Point(12, 244);
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(401, 23);
            numQuantity.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 226);
            label4.Name = "label4";
            label4.Size = new Size(65, 15);
            label4.TabIndex = 1;
            label4.Text = "QUANTITY";
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(12, 306);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(401, 23);
            txtPrice.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(13, 288);
            label5.Name = "label5";
            label5.Size = new Size(38, 15);
            label5.TabIndex = 1;
            label5.Text = "PRICE";
            // 
            // button1
            // 
            button1.Location = new Point(304, 368);
            button1.Name = "button1";
            button1.Size = new Size(109, 38);
            button1.TabIndex = 6;
            button1.Text = "SAVE";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(425, 458);
            Controls.Add(button1);
            Controls.Add(txtPrice);
            Controls.Add(numQuantity);
            Controls.Add(cmbCategory);
            Controls.Add(txtProductName);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtProductID);
            Name = "Form2";
            Text = "DATA ENTRY";
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtProductID;
        private Label label1;
        private TextBox txtProductName;
        private Label label2;
        private ComboBox cmbCategory;
        private Label label3;
        private NumericUpDown numQuantity;
        private Label label4;
        private TextBox txtPrice;
        private Label label5;
        private Button button1;
    }
}