namespace SQL
{
    partial class Delete_Medicine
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Delete_Medicine));
            this.btn_update = new System.Windows.Forms.Button();
            this.label_quant = new System.Windows.Forms.Label();
            this.list_medicines = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // btn_update
            // 
            this.btn_update.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.btn_update.Location = new System.Drawing.Point(119, 264);
            this.btn_update.Name = "btn_update";
            this.btn_update.Size = new System.Drawing.Size(179, 28);
            this.btn_update.TabIndex = 25;
            this.btn_update.Text = "Delete";
            this.btn_update.UseVisualStyleBackColor = false;
            this.btn_update.Click += new System.EventHandler(this.btn_update_Click);
            // 
            // label_quant
            // 
            this.label_quant.AutoSize = true;
            this.label_quant.Location = new System.Drawing.Point(129, 75);
            this.label_quant.Name = "label_quant";
            this.label_quant.Size = new System.Drawing.Size(160, 16);
            this.label_quant.TabIndex = 23;
            this.label_quant.Text = "Select Medicine to Delete";
            // 
            // list_medicines
            // 
            this.list_medicines.FormattingEnabled = true;
            this.list_medicines.Location = new System.Drawing.Point(150, 155);
            this.list_medicines.Name = "list_medicines";
            this.list_medicines.Size = new System.Drawing.Size(121, 24);
            this.list_medicines.TabIndex = 26;
            this.list_medicines.SelectedIndexChanged += new System.EventHandler(this.list_medicines_SelectedIndexChanged);
            // 
            // Delete_Medicine
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Cyan;
            this.ClientSize = new System.Drawing.Size(448, 450);
            this.Controls.Add(this.list_medicines);
            this.Controls.Add(this.btn_update);
            this.Controls.Add(this.label_quant);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Delete_Medicine";
            this.Text = "Delete_Medicine";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Delete_Medicine_FormClosing);
            this.Load += new System.EventHandler(this.Delete_Medicine_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_update;
        private System.Windows.Forms.Label label_quant;
        private System.Windows.Forms.ComboBox list_medicines;
    }
}