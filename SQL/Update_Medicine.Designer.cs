namespace SQL
{
    partial class Update_Medicine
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Update_Medicine));
            this.btn_update = new System.Windows.Forms.Button();
            this.textBox7 = new System.Windows.Forms.TextBox();
            this.label_quant = new System.Windows.Forms.Label();
            this.label_id = new System.Windows.Forms.Label();
            this.list_medicines = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // btn_update
            // 
            this.btn_update.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.btn_update.Location = new System.Drawing.Point(127, 244);
            this.btn_update.Name = "btn_update";
            this.btn_update.Size = new System.Drawing.Size(179, 28);
            this.btn_update.TabIndex = 20;
            this.btn_update.Text = "Update";
            this.btn_update.UseVisualStyleBackColor = false;
            this.btn_update.Click += new System.EventHandler(this.btn_update_Click);
            // 
            // textBox7
            // 
            this.textBox7.Location = new System.Drawing.Point(245, 149);
            this.textBox7.Name = "textBox7";
            this.textBox7.Size = new System.Drawing.Size(121, 22);
            this.textBox7.TabIndex = 19;
            // 
            // label_quant
            // 
            this.label_quant.AutoSize = true;
            this.label_quant.Location = new System.Drawing.Point(100, 152);
            this.label_quant.Name = "label_quant";
            this.label_quant.Size = new System.Drawing.Size(110, 16);
            this.label_quant.TabIndex = 18;
            this.label_quant.Text = "Increase Quantity";
            // 
            // label_id
            // 
            this.label_id.AutoSize = true;
            this.label_id.Location = new System.Drawing.Point(100, 85);
            this.label_id.Name = "label_id";
            this.label_id.Size = new System.Drawing.Size(102, 16);
            this.label_id.TabIndex = 16;
            this.label_id.Text = "Medicine Name";
            // 
            // list_medicines
            // 
            this.list_medicines.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.list_medicines.FormattingEnabled = true;
            this.list_medicines.Location = new System.Drawing.Point(245, 77);
            this.list_medicines.Name = "list_medicines";
            this.list_medicines.Size = new System.Drawing.Size(121, 24);
            this.list_medicines.TabIndex = 21;
            this.list_medicines.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // Update_Medicine
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Cyan;
            this.ClientSize = new System.Drawing.Size(432, 354);
            this.Controls.Add(this.list_medicines);
            this.Controls.Add(this.btn_update);
            this.Controls.Add(this.textBox7);
            this.Controls.Add(this.label_quant);
            this.Controls.Add(this.label_id);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Update_Medicine";
            this.Text = "Update_Medicine";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Update_Medicine_FormClosing);
            this.Load += new System.EventHandler(this.Update_Medicine_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_update;
        private System.Windows.Forms.TextBox textBox7;
        private System.Windows.Forms.Label label_quant;
        private System.Windows.Forms.Label label_id;
        private System.Windows.Forms.ComboBox list_medicines;
    }
}