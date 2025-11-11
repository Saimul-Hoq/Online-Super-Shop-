namespace OnlineSuperShop.Views
{
    partial class ManagerView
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
            this.DemandButton = new System.Windows.Forms.Button();
            this.AddButton = new System.Windows.Forms.Button();
            this.PurchaseHistoryButton = new System.Windows.Forms.Button();
            this.SellHistoryButton = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.ProfileButton = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Mongolian Baiti", 16.125F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(253, 291);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(362, 45);
            this.label1.TabIndex = 0;
            this.label1.Text = "Product Operation :";
            // 
            // DemandButton
            // 
            this.DemandButton.BackColor = System.Drawing.Color.LightBlue;
            this.DemandButton.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DemandButton.Location = new System.Drawing.Point(261, 438);
            this.DemandButton.Name = "DemandButton";
            this.DemandButton.Size = new System.Drawing.Size(332, 73);
            this.DemandButton.TabIndex = 1;
            this.DemandButton.Text = "Demand Product";
            this.DemandButton.UseVisualStyleBackColor = false;
            this.DemandButton.Click += new System.EventHandler(this.DemandButton_Click);
            // 
            // AddButton
            // 
            this.AddButton.BackColor = System.Drawing.Color.LightBlue;
            this.AddButton.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AddButton.Location = new System.Drawing.Point(261, 570);
            this.AddButton.Name = "AddButton";
            this.AddButton.Size = new System.Drawing.Size(332, 111);
            this.AddButton.TabIndex = 3;
            this.AddButton.Text = "Add and Update Product";
            this.AddButton.UseVisualStyleBackColor = false;
            this.AddButton.Click += new System.EventHandler(this.AddButton_Click);
            // 
            // PurchaseHistoryButton
            // 
            this.PurchaseHistoryButton.BackColor = System.Drawing.Color.LightBlue;
            this.PurchaseHistoryButton.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PurchaseHistoryButton.Location = new System.Drawing.Point(857, 608);
            this.PurchaseHistoryButton.Name = "PurchaseHistoryButton";
            this.PurchaseHistoryButton.Size = new System.Drawing.Size(299, 73);
            this.PurchaseHistoryButton.TabIndex = 4;
            this.PurchaseHistoryButton.Text = "Purchase History";
            this.PurchaseHistoryButton.UseVisualStyleBackColor = false;
            this.PurchaseHistoryButton.Click += new System.EventHandler(this.PurchaseHistoryButton_Click);
            // 
            // SellHistoryButton
            // 
            this.SellHistoryButton.BackColor = System.Drawing.Color.LightBlue;
            this.SellHistoryButton.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SellHistoryButton.Location = new System.Drawing.Point(857, 438);
            this.SellHistoryButton.Name = "SellHistoryButton";
            this.SellHistoryButton.Size = new System.Drawing.Size(299, 73);
            this.SellHistoryButton.TabIndex = 5;
            this.SellHistoryButton.Text = "Sell History";
            this.SellHistoryButton.UseVisualStyleBackColor = false;
            this.SellHistoryButton.Click += new System.EventHandler(this.SellHistoryButton_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Mongolian Baiti", 18F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(934, 291);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(151, 50);
            this.label2.TabIndex = 6;
            this.label2.Text = "View :";
            // 
            // ProfileButton
            // 
            this.ProfileButton.BackColor = System.Drawing.Color.PowderBlue;
            this.ProfileButton.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ProfileButton.Location = new System.Drawing.Point(1273, 28);
            this.ProfileButton.Name = "ProfileButton";
            this.ProfileButton.Size = new System.Drawing.Size(270, 76);
            this.ProfileButton.TabIndex = 7;
            this.ProfileButton.Text = "Profile";
            this.ProfileButton.UseVisualStyleBackColor = false;
            this.ProfileButton.Click += new System.EventHandler(this.ProfileButton_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Palatino Linotype", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(555, 97);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(477, 65);
            this.label3.TabIndex = 8;
            this.label3.Text = "Manager Dashboard";
            // 
            // ManagerView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1574, 929);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.ProfileButton);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.SellHistoryButton);
            this.Controls.Add(this.PurchaseHistoryButton);
            this.Controls.Add(this.AddButton);
            this.Controls.Add(this.DemandButton);
            this.Controls.Add(this.label1);
            this.MaximumSize = new System.Drawing.Size(1600, 1000);
            this.Name = "ManagerView";
            this.Text = "ManagerView";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.ManagerView_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button DemandButton;
        private System.Windows.Forms.Button AddButton;
        private System.Windows.Forms.Button PurchaseHistoryButton;
        private System.Windows.Forms.Button SellHistoryButton;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button ProfileButton;
        private System.Windows.Forms.Label label3;
    }
}