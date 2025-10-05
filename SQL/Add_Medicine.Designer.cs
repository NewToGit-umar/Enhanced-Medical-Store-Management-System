namespace SQL
{
    partial class Add_Medicine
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Add_Medicine));
            this.label_m_id = new System.Windows.Forms.Label();
            this.txtBox_Mid = new System.Windows.Forms.TextBox();
            this.txtBox_name = new System.Windows.Forms.TextBox();
            this.label_name = new System.Windows.Forms.Label();
            this.txtBox_price = new System.Windows.Forms.TextBox();
            this.label_price = new System.Windows.Forms.Label();
            this.txtBox_stock = new System.Windows.Forms.TextBox();
            this.label_stock = new System.Windows.Forms.Label();
            this.button_add = new System.Windows.Forms.Button();
            this.btn_back = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txt_location = new System.Windows.Forms.TextBox();
            this.lbl_loc = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label_m_id
            // 
            this.label_m_id.AutoSize = true;
            this.label_m_id.Location = new System.Drawing.Point(69, 103);
            this.label_m_id.Name = "label_m_id";
            this.label_m_id.Size = new System.Drawing.Size(78, 16);
            this.label_m_id.TabIndex = 0;
            this.label_m_id.Text = "Medicine ID";
            // 
            // txtBox_Mid
            // 
            this.txtBox_Mid.Location = new System.Drawing.Point(276, 100);
            this.txtBox_Mid.Name = "txtBox_Mid";
            this.txtBox_Mid.Size = new System.Drawing.Size(165, 22);
            this.txtBox_Mid.TabIndex = 1;
            // 
            // txtBox_name
            // 
            this.txtBox_name.Location = new System.Drawing.Point(276, 167);
            this.txtBox_name.Name = "txtBox_name";
            this.txtBox_name.Size = new System.Drawing.Size(165, 22);
            this.txtBox_name.TabIndex = 3;
            // 
            // label_name
            // 
            this.label_name.AutoSize = true;
            this.label_name.Location = new System.Drawing.Point(69, 170);
            this.label_name.Name = "label_name";
            this.label_name.Size = new System.Drawing.Size(102, 16);
            this.label_name.TabIndex = 2;
            this.label_name.Text = "Medicine Name";
            // 
            // txtBox_price
            // 
            this.txtBox_price.Location = new System.Drawing.Point(276, 227);
            this.txtBox_price.Name = "txtBox_price";
            this.txtBox_price.Size = new System.Drawing.Size(165, 22);
            this.txtBox_price.TabIndex = 5;
            // 
            // label_price
            // 
            this.label_price.AutoSize = true;
            this.label_price.Location = new System.Drawing.Point(69, 230);
            this.label_price.Name = "label_price";
            this.label_price.Size = new System.Drawing.Size(38, 16);
            this.label_price.TabIndex = 4;
            this.label_price.Text = "Price";
            // 
            // txtBox_stock
            // 
            this.txtBox_stock.Location = new System.Drawing.Point(276, 284);
            this.txtBox_stock.Name = "txtBox_stock";
            this.txtBox_stock.Size = new System.Drawing.Size(165, 22);
            this.txtBox_stock.TabIndex = 9;
            // 
            // label_stock
            // 
            this.label_stock.AutoSize = true;
            this.label_stock.Location = new System.Drawing.Point(69, 287);
            this.label_stock.Name = "label_stock";
            this.label_stock.Size = new System.Drawing.Size(41, 16);
            this.label_stock.TabIndex = 8;
            this.label_stock.Text = "Stock";
            // 
            // button_add
            // 
            this.button_add.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.button_add.Location = new System.Drawing.Point(143, 402);
            this.button_add.Name = "button_add";
            this.button_add.Size = new System.Drawing.Size(179, 41);
            this.button_add.TabIndex = 14;
            this.button_add.Text = "Add Medicine";
            this.button_add.UseVisualStyleBackColor = false;
            this.button_add.Click += new System.EventHandler(this.button_add_Click_1);
            // 
            // btn_back
            // 
            this.btn_back.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_back.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_back.Image = ((System.Drawing.Image)(resources.GetObject("btn_back.Image")));
            this.btn_back.Location = new System.Drawing.Point(12, 12);
            this.btn_back.Name = "btn_back";
            this.btn_back.Size = new System.Drawing.Size(31, 28);
            this.btn_back.TabIndex = 16;
            this.btn_back.UseVisualStyleBackColor = false;
            this.btn_back.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(55, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(108, 16);
            this.label1.TabIndex = 17;
            this.label1.Text = "Goto Sales Form";
            // 
            // txt_location
            // 
            this.txt_location.Location = new System.Drawing.Point(276, 339);
            this.txt_location.Name = "txt_location";
            this.txt_location.Size = new System.Drawing.Size(165, 22);
            this.txt_location.TabIndex = 18;
            this.txt_location.TextChanged += new System.EventHandler(this.txt_location_TextChanged);
            // 
            // lbl_loc
            // 
            this.lbl_loc.AutoSize = true;
            this.lbl_loc.Location = new System.Drawing.Point(69, 342);
            this.lbl_loc.Name = "lbl_loc";
            this.lbl_loc.Size = new System.Drawing.Size(58, 16);
            this.lbl_loc.TabIndex = 8;
            this.lbl_loc.Text = "Location";
            // 
            // Add_Medicine
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Cyan;
            this.ClientSize = new System.Drawing.Size(494, 534);
            this.Controls.Add(this.txt_location);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btn_back);
            this.Controls.Add(this.button_add);
            this.Controls.Add(this.txtBox_stock);
            this.Controls.Add(this.lbl_loc);
            this.Controls.Add(this.label_stock);
            this.Controls.Add(this.txtBox_price);
            this.Controls.Add(this.label_price);
            this.Controls.Add(this.txtBox_name);
            this.Controls.Add(this.label_name);
            this.Controls.Add(this.txtBox_Mid);
            this.Controls.Add(this.label_m_id);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Add_Medicine";
            this.Text = "Add_Medicine";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Add_Medicine_FormClosing);
            this.Load += new System.EventHandler(this.Add_Medicine_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label_m_id;
        private System.Windows.Forms.TextBox txtBox_Mid;
        private System.Windows.Forms.TextBox txtBox_name;
        private System.Windows.Forms.Label label_name;
        private System.Windows.Forms.TextBox txtBox_price;
        private System.Windows.Forms.Label label_price;
        private System.Windows.Forms.TextBox txtBox_stock;
        private System.Windows.Forms.Label label_stock;
        private System.Windows.Forms.Button button_add;
        private System.Windows.Forms.Button btn_back;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_location;
        private System.Windows.Forms.Label lbl_loc;
    }
}