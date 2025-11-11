namespace OnlineSuperShop.Views
{
    partial class SupplierRejectedBidView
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
            this.RejectDataGrid = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.BackButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.RejectDataGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // RejectDataGrid
            // 
            this.RejectDataGrid.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.RejectDataGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.RejectDataGrid.Location = new System.Drawing.Point(12, 159);
            this.RejectDataGrid.Name = "RejectDataGrid";
            this.RejectDataGrid.RowHeadersWidth = 82;
            this.RejectDataGrid.RowTemplate.Height = 33;
            this.RejectDataGrid.Size = new System.Drawing.Size(1546, 752);
            this.RejectDataGrid.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Mongolian Baiti", 19.875F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(605, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(323, 56);
            this.label1.TabIndex = 1;
            this.label1.Text = "Rejected Bids";
            // 
            // BackButton
            // 
            this.BackButton.BackColor = System.Drawing.Color.LightBlue;
            this.BackButton.Font = new System.Drawing.Font("Mongolian Baiti", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BackButton.Location = new System.Drawing.Point(1264, 43);
            this.BackButton.Name = "BackButton";
            this.BackButton.Size = new System.Drawing.Size(261, 70);
            this.BackButton.TabIndex = 2;
            this.BackButton.Text = "Back";
            this.BackButton.UseVisualStyleBackColor = false;
            this.BackButton.Click += new System.EventHandler(this.BackButton_Click);
            // 
            // SupplierRejectedBidView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1574, 929);
            this.Controls.Add(this.BackButton);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.RejectDataGrid);
            this.MaximumSize = new System.Drawing.Size(1600, 1000);
            this.MinimizeBox = false;
            this.Name = "SupplierRejectedBidView";
            this.Text = "SupplierRejectedBidView";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.SupplierRejectedBidView_Load);
            ((System.ComponentModel.ISupportInitialize)(this.RejectDataGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView RejectDataGrid;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button BackButton;
    }
}