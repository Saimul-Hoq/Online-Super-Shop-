namespace OnlineSuperShop.Views
{
    partial class ManagerSellHistoryView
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
            this.OrderHistoryDataGrid = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.BackButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.OrderHistoryDataGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // OrderHistoryDataGrid
            // 
            this.OrderHistoryDataGrid.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.OrderHistoryDataGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.OrderHistoryDataGrid.Location = new System.Drawing.Point(51, 166);
            this.OrderHistoryDataGrid.Name = "OrderHistoryDataGrid";
            this.OrderHistoryDataGrid.RowHeadersWidth = 82;
            this.OrderHistoryDataGrid.RowTemplate.Height = 33;
            this.OrderHistoryDataGrid.Size = new System.Drawing.Size(999, 725);
            this.OrderHistoryDataGrid.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Mongolian Baiti", 19.875F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(394, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(323, 56);
            this.label1.TabIndex = 1;
            this.label1.Text = "Sold Products";
            // 
            // BackButton
            // 
            this.BackButton.BackColor = System.Drawing.Color.LightBlue;
            this.BackButton.Font = new System.Drawing.Font("Mongolian Baiti", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BackButton.Location = new System.Drawing.Point(897, 46);
            this.BackButton.Name = "BackButton";
            this.BackButton.Size = new System.Drawing.Size(193, 62);
            this.BackButton.TabIndex = 2;
            this.BackButton.Text = "Back";
            this.BackButton.UseVisualStyleBackColor = false;
            this.BackButton.Click += new System.EventHandler(this.BackButton_Click);
            // 
            // ManagerSellHistoryView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1124, 929);
            this.Controls.Add(this.BackButton);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.OrderHistoryDataGrid);
            this.MaximumSize = new System.Drawing.Size(1150, 1000);
            this.MinimizeBox = false;
            this.Name = "ManagerSellHistoryView";
            this.Text = "ManagerSellHistoryView";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.ManagerSellHistoryView_Load);
            ((System.ComponentModel.ISupportInitialize)(this.OrderHistoryDataGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView OrderHistoryDataGrid;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button BackButton;
    }
}