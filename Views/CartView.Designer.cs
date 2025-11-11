namespace OnlineSuperShop.Views
{
    partial class CartView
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
            this.components = new System.ComponentModel.Container();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.CartDataGrid = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.ProductIdText = new System.Windows.Forms.TextBox();
            this.NameText = new System.Windows.Forms.TextBox();
            this.ChangeQuantityButton = new System.Windows.Forms.Button();
            this.GoToProductListButton = new System.Windows.Forms.Button();
            this.RemoveFromCartButton = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.AmountText = new System.Windows.Forms.TextBox();
            this.QuantityText = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.GivenAmountText = new System.Windows.Forms.TextBox();
            this.PurchaseButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.CartDataGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            this.contextMenuStrip1.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStrip1_Opening);
            // 
            // CartDataGrid
            // 
            this.CartDataGrid.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.CartDataGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.CartDataGrid.Location = new System.Drawing.Point(26, 97);
            this.CartDataGrid.Name = "CartDataGrid";
            this.CartDataGrid.RowHeadersWidth = 82;
            this.CartDataGrid.RowTemplate.Height = 33;
            this.CartDataGrid.Size = new System.Drawing.Size(1427, 994);
            this.CartDataGrid.TabIndex = 2;
            this.CartDataGrid.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.CartDataGrid_CellContentClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(29, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(218, 40);
            this.label1.TabIndex = 3;
            this.label1.Text = "Product List :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Mongolian Baiti", 16.125F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(1630, 70);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(335, 45);
            this.label2.TabIndex = 4;
            this.label2.Text = "Selected Product :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(1498, 160);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(200, 40);
            this.label3.TabIndex = 5;
            this.label3.Text = "Product ID :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(1507, 248);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(124, 40);
            this.label4.TabIndex = 6;
            this.label4.Text = "Name :";
            // 
            // ProductIdText
            // 
            this.ProductIdText.Enabled = false;
            this.ProductIdText.Location = new System.Drawing.Point(1723, 160);
            this.ProductIdText.Name = "ProductIdText";
            this.ProductIdText.Size = new System.Drawing.Size(322, 31);
            this.ProductIdText.TabIndex = 7;
            // 
            // NameText
            // 
            this.NameText.Enabled = false;
            this.NameText.Location = new System.Drawing.Point(1723, 257);
            this.NameText.Name = "NameText";
            this.NameText.Size = new System.Drawing.Size(322, 31);
            this.NameText.TabIndex = 8;
            // 
            // ChangeQuantityButton
            // 
            this.ChangeQuantityButton.BackColor = System.Drawing.Color.LightBlue;
            this.ChangeQuantityButton.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ChangeQuantityButton.Location = new System.Drawing.Point(1514, 420);
            this.ChangeQuantityButton.Name = "ChangeQuantityButton";
            this.ChangeQuantityButton.Size = new System.Drawing.Size(546, 62);
            this.ChangeQuantityButton.TabIndex = 9;
            this.ChangeQuantityButton.Text = "Edit Quantity";
            this.ChangeQuantityButton.UseVisualStyleBackColor = false;
            this.ChangeQuantityButton.Click += new System.EventHandler(this.ChangeQuantityButton_Click);
            // 
            // GoToProductListButton
            // 
            this.GoToProductListButton.BackColor = System.Drawing.Color.LightBlue;
            this.GoToProductListButton.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GoToProductListButton.Location = new System.Drawing.Point(1514, 627);
            this.GoToProductListButton.Name = "GoToProductListButton";
            this.GoToProductListButton.Size = new System.Drawing.Size(546, 62);
            this.GoToProductListButton.TabIndex = 10;
            this.GoToProductListButton.Text = "Back ";
            this.GoToProductListButton.UseVisualStyleBackColor = false;
            this.GoToProductListButton.Click += new System.EventHandler(this.GoToProductListButton_Click);
            // 
            // RemoveFromCartButton
            // 
            this.RemoveFromCartButton.BackColor = System.Drawing.Color.LightBlue;
            this.RemoveFromCartButton.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RemoveFromCartButton.Location = new System.Drawing.Point(1514, 527);
            this.RemoveFromCartButton.Name = "RemoveFromCartButton";
            this.RemoveFromCartButton.Size = new System.Drawing.Size(546, 62);
            this.RemoveFromCartButton.TabIndex = 11;
            this.RemoveFromCartButton.Text = "Remove from Cart";
            this.RemoveFromCartButton.UseVisualStyleBackColor = false;
            this.RemoveFromCartButton.Click += new System.EventHandler(this.RemoveFromCartButton_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(1498, 737);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(246, 40);
            this.label5.TabIndex = 12;
            this.label5.Text = "Total Amount :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(1507, 346);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(166, 40);
            this.label6.TabIndex = 13;
            this.label6.Text = "Quantity :";
            // 
            // AmountText
            // 
            this.AmountText.Enabled = false;
            this.AmountText.Location = new System.Drawing.Point(1768, 746);
            this.AmountText.Name = "AmountText";
            this.AmountText.Size = new System.Drawing.Size(292, 31);
            this.AmountText.TabIndex = 14;
            // 
            // QuantityText
            // 
            this.QuantityText.Location = new System.Drawing.Point(1723, 355);
            this.QuantityText.Name = "QuantityText";
            this.QuantityText.Size = new System.Drawing.Size(322, 31);
            this.QuantityText.TabIndex = 15;
            this.QuantityText.TextChanged += new System.EventHandler(this.QuantityText_TextChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(1507, 820);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(248, 40);
            this.label7.TabIndex = 16;
            this.label7.Text = "Enter Amount :";
            // 
            // GivenAmountText
            // 
            this.GivenAmountText.Location = new System.Drawing.Point(1768, 820);
            this.GivenAmountText.Name = "GivenAmountText";
            this.GivenAmountText.Size = new System.Drawing.Size(292, 31);
            this.GivenAmountText.TabIndex = 17;
            // 
            // PurchaseButton
            // 
            this.PurchaseButton.BackColor = System.Drawing.Color.PowderBlue;
            this.PurchaseButton.Font = new System.Drawing.Font("Mongolian Baiti", 16.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PurchaseButton.Location = new System.Drawing.Point(1696, 951);
            this.PurchaseButton.Name = "PurchaseButton";
            this.PurchaseButton.Size = new System.Drawing.Size(235, 73);
            this.PurchaseButton.TabIndex = 18;
            this.PurchaseButton.Text = "Purchase";
            this.PurchaseButton.UseVisualStyleBackColor = false;
            this.PurchaseButton.Click += new System.EventHandler(this.PurchaseButton_Click);
            // 
            // CartView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(2074, 1079);
            this.Controls.Add(this.PurchaseButton);
            this.Controls.Add(this.GivenAmountText);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.QuantityText);
            this.Controls.Add(this.AmountText);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.RemoveFromCartButton);
            this.Controls.Add(this.GoToProductListButton);
            this.Controls.Add(this.ChangeQuantityButton);
            this.Controls.Add(this.NameText);
            this.Controls.Add(this.ProductIdText);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.CartDataGrid);
            this.MaximumSize = new System.Drawing.Size(2100, 1150);
            this.MinimizeBox = false;
            this.Name = "CartView";
            this.Text = "CartView";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.CartView_Load);
            ((System.ComponentModel.ISupportInitialize)(this.CartDataGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.DataGridView CartDataGrid;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox ProductIdText;
        private System.Windows.Forms.TextBox NameText;
        private System.Windows.Forms.Button ChangeQuantityButton;
        private System.Windows.Forms.Button GoToProductListButton;
        private System.Windows.Forms.Button RemoveFromCartButton;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox AmountText;
        private System.Windows.Forms.TextBox QuantityText;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox GivenAmountText;
        private System.Windows.Forms.Button PurchaseButton;
    }
}