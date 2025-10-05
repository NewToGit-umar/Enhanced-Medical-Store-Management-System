namespace SQL
{
    partial class Purchase_Medicines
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Purchase_Medicines));
            this.label1 = new System.Windows.Forms.Label();
            this.label_stock = new System.Windows.Forms.Label();
            this.label_quantity = new System.Windows.Forms.Label();
            this.txtBox_quantity = new System.Windows.Forms.TextBox();
            this.button_add = new System.Windows.Forms.Button();
            this.list_medicines = new System.Windows.Forms.ComboBox();
            this.richtxt_bill = new System.Windows.Forms.RichTextBox();
            this.lbl_locat = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btn_bill = new System.Windows.Forms.Button();
            this.dgv_medicines = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_medicines)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(61, 115);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(125, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Medicine Name";
            // 
            // label_stock
            // 
            this.label_stock.AutoSize = true;
            this.label_stock.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_stock.Location = new System.Drawing.Point(61, 174);
            this.label_stock.Name = "label_stock";
            this.label_stock.Size = new System.Drawing.Size(51, 20);
            this.label_stock.TabIndex = 2;
            this.label_stock.Text = "Stock";
            // 
            // label_quantity
            // 
            this.label_quantity.AutoSize = true;
            this.label_quantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_quantity.Location = new System.Drawing.Point(61, 236);
            this.label_quantity.Name = "label_quantity";
            this.label_quantity.Size = new System.Drawing.Size(116, 20);
            this.label_quantity.TabIndex = 4;
            this.label_quantity.Text = "Enter Quantity";
            // 
            // txtBox_quantity
            // 
            this.txtBox_quantity.Location = new System.Drawing.Point(215, 229);
            this.txtBox_quantity.Name = "txtBox_quantity";
            this.txtBox_quantity.Size = new System.Drawing.Size(100, 22);
            this.txtBox_quantity.TabIndex = 5;
            // 
            // button_add
            // 
            this.button_add.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.button_add.Location = new System.Drawing.Point(134, 294);
            this.button_add.Name = "button_add";
            this.button_add.Size = new System.Drawing.Size(139, 32);
            this.button_add.TabIndex = 6;
            this.button_add.Text = "Add";
            this.button_add.UseVisualStyleBackColor = false;
            this.button_add.Click += new System.EventHandler(this.button_increase_Click);
            // 
            // list_medicines
            // 
            this.list_medicines.AllowDrop = true;
            this.list_medicines.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.list_medicines.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.list_medicines.Location = new System.Drawing.Point(215, 111);
            this.list_medicines.Name = "list_medicines";
            this.list_medicines.Size = new System.Drawing.Size(121, 24);
            this.list_medicines.Sorted = true;
            this.list_medicines.TabIndex = 7;
            this.list_medicines.SelectedIndexChanged += new System.EventHandler(this.list_medicines_SelectedIndexChanged);
            // 
            // richtxt_bill
            // 
            this.richtxt_bill.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.richtxt_bill.Enabled = false;
            this.richtxt_bill.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.richtxt_bill.Location = new System.Drawing.Point(847, 23);
            this.richtxt_bill.Name = "richtxt_bill";
            this.richtxt_bill.Size = new System.Drawing.Size(304, 364);
            this.richtxt_bill.TabIndex = 8;
            this.richtxt_bill.Text = "";
            this.richtxt_bill.TextChanged += new System.EventHandler(this.richtxt_bill_TextChanged);
            // 
            // lbl_locat
            // 
            this.lbl_locat.AutoSize = true;
            this.lbl_locat.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_locat.Location = new System.Drawing.Point(185, 174);
            this.lbl_locat.Name = "lbl_locat";
            this.lbl_locat.Size = new System.Drawing.Size(73, 20);
            this.lbl_locat.TabIndex = 2;
            this.lbl_locat.Text = "Location";
            this.lbl_locat.Click += new System.EventHandler(this.lbl_locat_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(12, 439);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(45, 38);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 9;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(62, 449);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(60, 20);
            this.label2.TabIndex = 10;
            this.label2.Text = "Logout";
            // 
            // btn_bill
            // 
            this.btn_bill.Location = new System.Drawing.Point(944, 427);
            this.btn_bill.Name = "btn_bill";
            this.btn_bill.Size = new System.Drawing.Size(122, 35);
            this.btn_bill.TabIndex = 11;
            this.btn_bill.Text = "Generate Bill";
            this.btn_bill.UseVisualStyleBackColor = true;
            this.btn_bill.Click += new System.EventHandler(this.btn_bill_Click);
            // 
            // dgv_medicines
            // 
            this.dgv_medicines.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_medicines.Location = new System.Drawing.Point(371, 23);
            this.dgv_medicines.Name = "dgv_medicines";
            this.dgv_medicines.RowHeadersWidth = 51;
            this.dgv_medicines.RowTemplate.Height = 24;
            this.dgv_medicines.Size = new System.Drawing.Size(450, 364);
            this.dgv_medicines.TabIndex = 12;
            // 
            // Purchase_Medicines
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Cyan;
            this.ClientSize = new System.Drawing.Size(1229, 499);
            this.Controls.Add(this.dgv_medicines);
            this.Controls.Add(this.btn_bill);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.richtxt_bill);
            this.Controls.Add(this.list_medicines);
            this.Controls.Add(this.button_add);
            this.Controls.Add(this.txtBox_quantity);
            this.Controls.Add(this.label_quantity);
            this.Controls.Add(this.lbl_locat);
            this.Controls.Add(this.label_stock);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Purchase_Medicines";
            this.Text = "Purchase_Medicines";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Purchase_Medicines_FormClosing);
            this.Load += new System.EventHandler(this.Purchase_Medicines_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_medicines)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label_stock;
        private System.Windows.Forms.Label label_quantity;
        private System.Windows.Forms.TextBox txtBox_quantity;
        private System.Windows.Forms.Button button_add;
        private System.Windows.Forms.ComboBox list_medicines;
        private System.Windows.Forms.RichTextBox richtxt_bill;
        private System.Windows.Forms.Label lbl_locat;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btn_bill;
        private System.Windows.Forms.DataGridView dgv_medicines;
    }
}