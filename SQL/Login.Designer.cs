namespace SQL
{
    partial class Login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            this.label_name = new System.Windows.Forms.Label();
            this.txtBox_name = new System.Windows.Forms.TextBox();
            this.txtBox_password = new System.Windows.Forms.TextBox();
            this.label_password = new System.Windows.Forms.Label();
            this.btn_sign_in = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.cBox_pass = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btn_register = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label_name
            // 
            this.label_name.AutoSize = true;
            this.label_name.Location = new System.Drawing.Point(98, 116);
            this.label_name.Name = "label_name";
            this.label_name.Size = new System.Drawing.Size(76, 16);
            this.label_name.TabIndex = 0;
            this.label_name.Text = "User Name";
            // 
            // txtBox_name
            // 
            this.txtBox_name.Location = new System.Drawing.Point(193, 113);
            this.txtBox_name.Name = "txtBox_name";
            this.txtBox_name.Size = new System.Drawing.Size(188, 22);
            this.txtBox_name.TabIndex = 1;
            // 
            // txtBox_password
            // 
            this.txtBox_password.Location = new System.Drawing.Point(193, 184);
            this.txtBox_password.Name = "txtBox_password";
            this.txtBox_password.Size = new System.Drawing.Size(188, 22);
            this.txtBox_password.TabIndex = 2;
            this.txtBox_password.UseSystemPasswordChar = true;
            // 
            // label_password
            // 
            this.label_password.AutoSize = true;
            this.label_password.Location = new System.Drawing.Point(98, 187);
            this.label_password.Name = "label_password";
            this.label_password.Size = new System.Drawing.Size(67, 16);
            this.label_password.TabIndex = 3;
            this.label_password.Text = "Password";
            // 
            // btn_sign_in
            // 
            this.btn_sign_in.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.btn_sign_in.Location = new System.Drawing.Point(101, 258);
            this.btn_sign_in.Name = "btn_sign_in";
            this.btn_sign_in.Size = new System.Drawing.Size(280, 36);
            this.btn_sign_in.TabIndex = 4;
            this.btn_sign_in.Text = "Sign in";
            this.btn_sign_in.UseVisualStyleBackColor = false;
            this.btn_sign_in.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Algerian", 25.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(38, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(387, 48);
            this.label1.TabIndex = 5;
            this.label1.Text = "TRUST PHARMACY";
            // 
            // cBox_pass
            // 
            this.cBox_pass.AutoSize = true;
            this.cBox_pass.Location = new System.Drawing.Point(193, 232);
            this.cBox_pass.Name = "cBox_pass";
            this.cBox_pass.Size = new System.Drawing.Size(125, 20);
            this.cBox_pass.TabIndex = 6;
            this.cBox_pass.Text = "Show Password";
            this.cBox_pass.UseVisualStyleBackColor = true;
            this.cBox_pass.CheckedChanged += new System.EventHandler(this.cBox_pass_CheckedChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(98, 319);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(149, 16);
            this.label2.TabIndex = 3;
            this.label2.Text = "Don\'t have an account ?";
            // 
            // btn_register
            // 
            this.btn_register.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.btn_register.Location = new System.Drawing.Point(275, 313);
            this.btn_register.Name = "btn_register";
            this.btn_register.Size = new System.Drawing.Size(75, 29);
            this.btn_register.TabIndex = 7;
            this.btn_register.Text = "Register";
            this.btn_register.UseVisualStyleBackColor = false;
            this.btn_register.Click += new System.EventHandler(this.btn_register_Click_1);
            // 
            // Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.BackColor = System.Drawing.Color.Cyan;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(465, 395);
            this.Controls.Add(this.btn_register);
            this.Controls.Add(this.cBox_pass);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btn_sign_in);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label_password);
            this.Controls.Add(this.txtBox_password);
            this.Controls.Add(this.txtBox_name);
            this.Controls.Add(this.label_name);
            this.HelpButton = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Login";
            this.Text = "Login";
            this.Load += new System.EventHandler(this.Login_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label_name;
        private System.Windows.Forms.TextBox txtBox_name;
        private System.Windows.Forms.TextBox txtBox_password;
        private System.Windows.Forms.Label label_password;
        private System.Windows.Forms.Button btn_sign_in;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox cBox_pass;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btn_register;
    }
}