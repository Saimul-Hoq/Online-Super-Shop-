namespace OnlineSuperShop.Views
{
    partial class AdminView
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.AddAdminButton = new System.Windows.Forms.Button();
            this.ViewCustomerButton = new System.Windows.Forms.Button();
            this.ViewManagerButton = new System.Windows.Forms.Button();
            this.ViewAccountButton = new System.Windows.Forms.Button();
            this.AddManagerButton = new System.Windows.Forms.Button();
            this.LogoutButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Mongolian Baiti", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(263, 243);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(348, 50);
            this.label1.TabIndex = 0;
            this.label1.Text = "Add Operation :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Palatino Linotype", 19.875F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(538, 46);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(481, 72);
            this.label2.TabIndex = 1;
            this.label2.Text = "Admin Dashboard";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Mongolian Baiti", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(920, 243);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(370, 50);
            this.label3.TabIndex = 2;
            this.label3.Text = "View Operation :";
            // 
            // AddAdminButton
            // 
            this.AddAdminButton.BackColor = System.Drawing.Color.LightBlue;
            this.AddAdminButton.Font = new System.Drawing.Font("Mongolian Baiti", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AddAdminButton.Location = new System.Drawing.Point(264, 411);
            this.AddAdminButton.Name = "AddAdminButton";
            this.AddAdminButton.Size = new System.Drawing.Size(346, 77);
            this.AddAdminButton.TabIndex = 3;
            this.AddAdminButton.Text = "Add Admin";
            this.AddAdminButton.UseVisualStyleBackColor = false;
            this.AddAdminButton.Click += new System.EventHandler(this.AddAdminButton_Click);
            // 
            // ViewCustomerButton
            // 
            this.ViewCustomerButton.BackColor = System.Drawing.Color.LightBlue;
            this.ViewCustomerButton.Font = new System.Drawing.Font("Mongolian Baiti", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ViewCustomerButton.Location = new System.Drawing.Point(944, 622);
            this.ViewCustomerButton.Name = "ViewCustomerButton";
            this.ViewCustomerButton.Size = new System.Drawing.Size(346, 77);
            this.ViewCustomerButton.TabIndex = 4;
            this.ViewCustomerButton.Text = "View Customer";
            this.ViewCustomerButton.UseVisualStyleBackColor = false;
            this.ViewCustomerButton.Click += new System.EventHandler(this.ViewCustomerButton_Click);
            // 
            // ViewManagerButton
            // 
            this.ViewManagerButton.BackColor = System.Drawing.Color.LightBlue;
            this.ViewManagerButton.Font = new System.Drawing.Font("Mongolian Baiti", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ViewManagerButton.Location = new System.Drawing.Point(944, 490);
            this.ViewManagerButton.Name = "ViewManagerButton";
            this.ViewManagerButton.Size = new System.Drawing.Size(346, 77);
            this.ViewManagerButton.TabIndex = 5;
            this.ViewManagerButton.Text = "View Managers";
            this.ViewManagerButton.UseVisualStyleBackColor = false;
            this.ViewManagerButton.Click += new System.EventHandler(this.ViewManagerButton_Click);
            // 
            // ViewAccountButton
            // 
            this.ViewAccountButton.BackColor = System.Drawing.Color.LightBlue;
            this.ViewAccountButton.Font = new System.Drawing.Font("Mongolian Baiti", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ViewAccountButton.Location = new System.Drawing.Point(944, 355);
            this.ViewAccountButton.Name = "ViewAccountButton";
            this.ViewAccountButton.Size = new System.Drawing.Size(346, 77);
            this.ViewAccountButton.TabIndex = 6;
            this.ViewAccountButton.Text = "View Account";
            this.ViewAccountButton.UseVisualStyleBackColor = false;
            this.ViewAccountButton.Click += new System.EventHandler(this.ViewAccountButton_Click);
            // 
            // AddManagerButton
            // 
            this.AddManagerButton.BackColor = System.Drawing.Color.LightBlue;
            this.AddManagerButton.Font = new System.Drawing.Font("Mongolian Baiti", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AddManagerButton.Location = new System.Drawing.Point(264, 575);
            this.AddManagerButton.Name = "AddManagerButton";
            this.AddManagerButton.Size = new System.Drawing.Size(346, 77);
            this.AddManagerButton.TabIndex = 7;
            this.AddManagerButton.Text = "Add Manager";
            this.AddManagerButton.UseVisualStyleBackColor = false;
            this.AddManagerButton.Click += new System.EventHandler(this.AddManagerButton_Click);
            // 
            // LogoutButton
            // 
            this.LogoutButton.BackColor = System.Drawing.Color.MistyRose;
            this.LogoutButton.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LogoutButton.Location = new System.Drawing.Point(1272, 27);
            this.LogoutButton.Name = "LogoutButton";
            this.LogoutButton.Size = new System.Drawing.Size(269, 67);
            this.LogoutButton.TabIndex = 8;
            this.LogoutButton.Text = "Log Out";
            this.LogoutButton.UseVisualStyleBackColor = false;
            this.LogoutButton.Click += new System.EventHandler(this.LogoutButton_Click);
            // 
            // AdminView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1574, 929);
            this.Controls.Add(this.LogoutButton);
            this.Controls.Add(this.AddManagerButton);
            this.Controls.Add(this.ViewAccountButton);
            this.Controls.Add(this.ViewManagerButton);
            this.Controls.Add(this.ViewCustomerButton);
            this.Controls.Add(this.AddAdminButton);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.MaximumSize = new System.Drawing.Size(1600, 1000);
            this.MinimizeBox = false;
            this.Name = "AdminView";
            this.Text = "AdminView";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.AdminView_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button AddAdminButton;
        private System.Windows.Forms.Button ViewCustomerButton;
        private System.Windows.Forms.Button ViewManagerButton;
        private System.Windows.Forms.Button ViewAccountButton;
        private System.Windows.Forms.Button AddManagerButton;
        private System.Windows.Forms.Button LogoutButton;
    }
}