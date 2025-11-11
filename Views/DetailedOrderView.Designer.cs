namespace OnlineSuperShop.Views
{
    partial class DetailedOrderView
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
            this.OrderIdText = new System.Windows.Forms.TextBox();
            this.CartDataGrid = new System.Windows.Forms.DataGridView();
            this.OrderDateText = new System.Windows.Forms.TextBox();
            this.AmountText = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.PlaceOrderButton = new System.Windows.Forms.Button();
            this.BackButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.CartDataGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(1063, 169);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(170, 40);
            this.label1.TabIndex = 0;
            this.label1.Text = "Order ID :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(1063, 467);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(246, 40);
            this.label2.TabIndex = 1;
            this.label2.Text = "Total Amount :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(1063, 322);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(200, 40);
            this.label3.TabIndex = 2;
            this.label3.Text = "Order Date :";
            // 
            // OrderIdText
            // 
            this.OrderIdText.Enabled = false;
            this.OrderIdText.Location = new System.Drawing.Point(1315, 178);
            this.OrderIdText.Name = "OrderIdText";
            this.OrderIdText.Size = new System.Drawing.Size(275, 31);
            this.OrderIdText.TabIndex = 3;
            // 
            // CartDataGrid
            // 
            this.CartDataGrid.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.CartDataGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.CartDataGrid.Location = new System.Drawing.Point(27, 98);
            this.CartDataGrid.Name = "CartDataGrid";
            this.CartDataGrid.RowHeadersWidth = 82;
            this.CartDataGrid.RowTemplate.Height = 33;
            this.CartDataGrid.Size = new System.Drawing.Size(1013, 936);
            this.CartDataGrid.TabIndex = 4;
            // 
            // OrderDateText
            // 
            this.OrderDateText.Enabled = false;
            this.OrderDateText.Location = new System.Drawing.Point(1315, 322);
            this.OrderDateText.Name = "OrderDateText";
            this.OrderDateText.Size = new System.Drawing.Size(275, 31);
            this.OrderDateText.TabIndex = 5;
            // 
            // AmountText
            // 
            this.AmountText.Enabled = false;
            this.AmountText.Location = new System.Drawing.Point(1315, 476);
            this.AmountText.Name = "AmountText";
            this.AmountText.Size = new System.Drawing.Size(275, 31);
            this.AmountText.TabIndex = 6;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(20, 34);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(296, 40);
            this.label4.TabIndex = 7;
            this.label4.Text = "Ordered Products :";
            // 
            // PlaceOrderButton
            // 
            this.PlaceOrderButton.BackColor = System.Drawing.Color.LightBlue;
            this.PlaceOrderButton.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PlaceOrderButton.Location = new System.Drawing.Point(1138, 641);
            this.PlaceOrderButton.Name = "PlaceOrderButton";
            this.PlaceOrderButton.Size = new System.Drawing.Size(384, 92);
            this.PlaceOrderButton.TabIndex = 8;
            this.PlaceOrderButton.Text = "Place Same Order";
            this.PlaceOrderButton.UseVisualStyleBackColor = false;
            this.PlaceOrderButton.Click += new System.EventHandler(this.PlaceOrderButton_Click);
            // 
            // BackButton
            // 
            this.BackButton.BackColor = System.Drawing.Color.LightBlue;
            this.BackButton.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BackButton.Location = new System.Drawing.Point(1138, 830);
            this.BackButton.Name = "BackButton";
            this.BackButton.Size = new System.Drawing.Size(384, 92);
            this.BackButton.TabIndex = 9;
            this.BackButton.Text = "Back";
            this.BackButton.UseVisualStyleBackColor = false;
            this.BackButton.Click += new System.EventHandler(this.BackButton_Click);
            // 
            // DetailedOrderView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1674, 1079);
            this.Controls.Add(this.BackButton);
            this.Controls.Add(this.PlaceOrderButton);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.AmountText);
            this.Controls.Add(this.OrderDateText);
            this.Controls.Add(this.CartDataGrid);
            this.Controls.Add(this.OrderIdText);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.MaximumSize = new System.Drawing.Size(1700, 1150);
            this.Name = "DetailedOrderView";
            this.Text = "DetailedOrderView";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.DetailedOrderView_Load);
            ((System.ComponentModel.ISupportInitialize)(this.CartDataGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox OrderIdText;
        private System.Windows.Forms.DataGridView CartDataGrid;
        private System.Windows.Forms.TextBox OrderDateText;
        private System.Windows.Forms.TextBox AmountText;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button PlaceOrderButton;
        private System.Windows.Forms.Button BackButton;
    }
}