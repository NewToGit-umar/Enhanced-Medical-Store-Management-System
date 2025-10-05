namespace SQL
{
    partial class All_Users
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(All_Users));
            this.dgv_user = new System.Windows.Forms.DataGridView();
            this.lbl_head = new System.Windows.Forms.Label();
            this.user_icon = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_user)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.user_icon)).BeginInit();
            this.SuspendLayout();
            // 
            // dgv_user
            // 
            this.dgv_user.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_user.Location = new System.Drawing.Point(12, 63);
            this.dgv_user.Name = "dgv_user";
            this.dgv_user.RowHeadersWidth = 51;
            this.dgv_user.RowTemplate.Height = 24;
            this.dgv_user.Size = new System.Drawing.Size(451, 375);
            this.dgv_user.TabIndex = 0;
            // 
            // lbl_head
            // 
            this.lbl_head.AutoSize = true;
            this.lbl_head.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_head.Location = new System.Drawing.Point(198, 19);
            this.lbl_head.Name = "lbl_head";
            this.lbl_head.Size = new System.Drawing.Size(110, 25);
            this.lbl_head.TabIndex = 1;
            this.lbl_head.Text = "Users Info";
            // 
            // user_icon
            // 
            this.user_icon.BackColor = System.Drawing.Color.Cyan;
            this.user_icon.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.user_icon.Image = ((System.Drawing.Image)(resources.GetObject("user_icon.Image")));
            this.user_icon.InitialImage = null;
            this.user_icon.Location = new System.Drawing.Point(106, 9);
            this.user_icon.Margin = new System.Windows.Forms.Padding(0);
            this.user_icon.Name = "user_icon";
            this.user_icon.Size = new System.Drawing.Size(54, 50);
            this.user_icon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.user_icon.TabIndex = 2;
            this.user_icon.TabStop = false;
            this.user_icon.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // All_Users
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Cyan;
            this.ClientSize = new System.Drawing.Size(475, 450);
            this.Controls.Add(this.user_icon);
            this.Controls.Add(this.lbl_head);
            this.Controls.Add(this.dgv_user);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "All_Users";
            this.Text = "All_Users";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.All_Users_FormClosing);
            this.Load += new System.EventHandler(this.All_Users_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_user)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.user_icon)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv_user;
        private System.Windows.Forms.Label lbl_head;
        private System.Windows.Forms.PictureBox user_icon;
    }
}