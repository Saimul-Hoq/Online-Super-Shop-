namespace OnlineSuperShop.Views
{
    partial class LoginView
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
            this.UserIdLebel = new System.Windows.Forms.Label();
            this.PasswordLabel = new System.Windows.Forms.Label();
            this.UserIdText = new System.Windows.Forms.TextBox();
            this.PasswordText = new System.Windows.Forms.TextBox();
            this.SignUpButton = new System.Windows.Forms.Button();
            this.RegisterButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // UserIdLebel
            // 
            this.UserIdLebel.AutoSize = true;
            this.UserIdLebel.Font = new System.Drawing.Font("Mongolian Baiti", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UserIdLebel.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.UserIdLebel.Location = new System.Drawing.Point(148, 169);
            this.UserIdLebel.Name = "UserIdLebel";
            this.UserIdLebel.Size = new System.Drawing.Size(180, 45);
            this.UserIdLebel.TabIndex = 0;
            this.UserIdLebel.Text = "User ID :";
            // 
            // PasswordLabel
            // 
            this.PasswordLabel.AutoSize = true;
            this.PasswordLabel.Font = new System.Drawing.Font("Mongolian Baiti", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PasswordLabel.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.PasswordLabel.Location = new System.Drawing.Point(148, 335);
            this.PasswordLabel.Name = "PasswordLabel";
            this.PasswordLabel.Size = new System.Drawing.Size(209, 45);
            this.PasswordLabel.TabIndex = 1;
            this.PasswordLabel.Text = "Password :";
            // 
            // UserIdText
            // 
            this.UserIdText.Location = new System.Drawing.Point(424, 169);
            this.UserIdText.Name = "UserIdText";
            this.UserIdText.Size = new System.Drawing.Size(866, 31);
            this.UserIdText.TabIndex = 2;
            // 
            // PasswordText
            // 
            this.PasswordText.Location = new System.Drawing.Point(424, 349);
            this.PasswordText.Name = "PasswordText";
            this.PasswordText.PasswordChar = '*';
            this.PasswordText.Size = new System.Drawing.Size(865, 31);
            this.PasswordText.TabIndex = 3;
            // 
            // SignUpButton
            // 
            this.SignUpButton.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.SignUpButton.Font = new System.Drawing.Font("Mongolian Baiti", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SignUpButton.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.SignUpButton.Location = new System.Drawing.Point(270, 562);
            this.SignUpButton.Name = "SignUpButton";
            this.SignUpButton.Size = new System.Drawing.Size(355, 142);
            this.SignUpButton.TabIndex = 4;
            this.SignUpButton.Text = "Login";
            this.SignUpButton.UseVisualStyleBackColor = false;
            this.SignUpButton.Click += new System.EventHandler(this.SignUpButton_Click);
            // 
            // RegisterButton
            // 
            this.RegisterButton.BackColor = System.Drawing.Color.SkyBlue;
            this.RegisterButton.Font = new System.Drawing.Font("Mongolian Baiti", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RegisterButton.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.RegisterButton.Location = new System.Drawing.Point(818, 562);
            this.RegisterButton.Name = "RegisterButton";
            this.RegisterButton.Size = new System.Drawing.Size(355, 142);
            this.RegisterButton.TabIndex = 5;
            this.RegisterButton.Text = "Register ";
            this.RegisterButton.UseVisualStyleBackColor = false;
            this.RegisterButton.Click += new System.EventHandler(this.RegisterButton_Click);
            // 
            // LoginView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1650, 1037);
            this.Controls.Add(this.RegisterButton);
            this.Controls.Add(this.SignUpButton);
            this.Controls.Add(this.PasswordText);
            this.Controls.Add(this.UserIdText);
            this.Controls.Add(this.PasswordLabel);
            this.Controls.Add(this.UserIdLebel);
            this.ForeColor = System.Drawing.SystemColors.Control;
            this.Name = "LoginView";
            this.Text = "LoginView";
            this.Load += new System.EventHandler(this.LoginView_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label UserIdLebel;
        private System.Windows.Forms.Label PasswordLabel;
        private System.Windows.Forms.TextBox UserIdText;
        private System.Windows.Forms.TextBox PasswordText;
        private System.Windows.Forms.Button SignUpButton;
        private System.Windows.Forms.Button RegisterButton;
    }
}