namespace OnlineSuperShop.Views
{
    partial class ProductView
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
            this.ProductDataGrid = new System.Windows.Forms.DataGridView();
            this.CategoryComboBox = new System.Windows.Forms.ComboBox();
            this.CategoryLabel = new System.Windows.Forms.Label();
            this.SearchNameLabel = new System.Windows.Forms.Label();
            this.SearchNameText = new System.Windows.Forms.TextBox();
            this.SearchButton = new System.Windows.Forms.Button();
            this.ResetButton = new System.Windows.Forms.Button();
            this.ProductListLabel = new System.Windows.Forms.Label();
            this.ProfileButton = new System.Windows.Forms.Button();
            this.SelectedProductLabel = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.ProductIdText = new System.Windows.Forms.TextBox();
            this.CategoryText = new System.Windows.Forms.TextBox();
            this.AvailableText = new System.Windows.Forms.TextBox();
            this.PriceText = new System.Windows.Forms.TextBox();
            this.NameText = new System.Windows.Forms.TextBox();
            this.QuantityText = new System.Windows.Forms.TextBox();
            this.AddCartButton = new System.Windows.Forms.Button();
            this.GoCartButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.ProductDataGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // ProductDataGrid
            // 
            this.ProductDataGrid.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.ProductDataGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.ProductDataGrid.GridColor = System.Drawing.SystemColors.ActiveCaption;
            this.ProductDataGrid.Location = new System.Drawing.Point(12, 208);
            this.ProductDataGrid.Name = "ProductDataGrid";
            this.ProductDataGrid.RowHeadersWidth = 82;
            this.ProductDataGrid.RowTemplate.Height = 33;
            this.ProductDataGrid.Size = new System.Drawing.Size(1052, 733);
            this.ProductDataGrid.TabIndex = 0;
            this.ProductDataGrid.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ProductDataGrid_CellContentClick);
            // 
            // CategoryComboBox
            // 
            this.CategoryComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CategoryComboBox.FormattingEnabled = true;
            this.CategoryComboBox.Items.AddRange(new object[] {
            "All",
            "Meat",
            "Fish",
            "Vegetable",
            "Fruit",
            "Stationary",
            "Fashion and Clothing",
            "Beauty and Health",
            "Pet Care"});
            this.CategoryComboBox.Location = new System.Drawing.Point(44, 81);
            this.CategoryComboBox.Name = "CategoryComboBox";
            this.CategoryComboBox.Size = new System.Drawing.Size(356, 33);
            this.CategoryComboBox.TabIndex = 1;
            this.CategoryComboBox.SelectedIndexChanged += new System.EventHandler(this.CategoryComboBox_SelectedIndexChanged);
            // 
            // CategoryLabel
            // 
            this.CategoryLabel.AutoSize = true;
            this.CategoryLabel.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CategoryLabel.Location = new System.Drawing.Point(37, 23);
            this.CategoryLabel.Name = "CategoryLabel";
            this.CategoryLabel.Size = new System.Drawing.Size(172, 40);
            this.CategoryLabel.TabIndex = 2;
            this.CategoryLabel.Text = "Category :";
            // 
            // SearchNameLabel
            // 
            this.SearchNameLabel.AutoSize = true;
            this.SearchNameLabel.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SearchNameLabel.Location = new System.Drawing.Point(486, 29);
            this.SearchNameLabel.Name = "SearchNameLabel";
            this.SearchNameLabel.Size = new System.Drawing.Size(358, 40);
            this.SearchNameLabel.TabIndex = 3;
            this.SearchNameLabel.Text = "Search Product Name :";
            // 
            // SearchNameText
            // 
            this.SearchNameText.Location = new System.Drawing.Point(492, 83);
            this.SearchNameText.Name = "SearchNameText";
            this.SearchNameText.Size = new System.Drawing.Size(257, 31);
            this.SearchNameText.TabIndex = 4;
            // 
            // SearchButton
            // 
            this.SearchButton.BackColor = System.Drawing.Color.LightBlue;
            this.SearchButton.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SearchButton.Location = new System.Drawing.Point(492, 134);
            this.SearchButton.Name = "SearchButton";
            this.SearchButton.Size = new System.Drawing.Size(258, 52);
            this.SearchButton.TabIndex = 5;
            this.SearchButton.Text = "Search";
            this.SearchButton.UseVisualStyleBackColor = false;
            this.SearchButton.Click += new System.EventHandler(this.SearchButton_Click);
            // 
            // ResetButton
            // 
            this.ResetButton.BackColor = System.Drawing.Color.LightBlue;
            this.ResetButton.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ResetButton.Location = new System.Drawing.Point(866, 99);
            this.ResetButton.Name = "ResetButton";
            this.ResetButton.Size = new System.Drawing.Size(152, 65);
            this.ResetButton.TabIndex = 6;
            this.ResetButton.Text = "Reset";
            this.ResetButton.UseVisualStyleBackColor = false;
            this.ResetButton.Click += new System.EventHandler(this.ResetButton_Click);
            // 
            // ProductListLabel
            // 
            this.ProductListLabel.AutoSize = true;
            this.ProductListLabel.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ProductListLabel.Location = new System.Drawing.Point(37, 144);
            this.ProductListLabel.Name = "ProductListLabel";
            this.ProductListLabel.Size = new System.Drawing.Size(218, 40);
            this.ProductListLabel.TabIndex = 7;
            this.ProductListLabel.Text = "Product List :";
            // 
            // ProfileButton
            // 
            this.ProfileButton.BackColor = System.Drawing.Color.LightBlue;
            this.ProfileButton.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ProfileButton.Location = new System.Drawing.Point(1323, 29);
            this.ProfileButton.Name = "ProfileButton";
            this.ProfileButton.Size = new System.Drawing.Size(202, 68);
            this.ProfileButton.TabIndex = 8;
            this.ProfileButton.Text = "Profile";
            this.ProfileButton.UseVisualStyleBackColor = false;
            this.ProfileButton.Click += new System.EventHandler(this.ProfileButton_Click);
            // 
            // SelectedProductLabel
            // 
            this.SelectedProductLabel.AutoSize = true;
            this.SelectedProductLabel.Font = new System.Drawing.Font("Mongolian Baiti", 16.125F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SelectedProductLabel.Location = new System.Drawing.Point(1179, 144);
            this.SelectedProductLabel.Name = "SelectedProductLabel";
            this.SelectedProductLabel.Size = new System.Drawing.Size(335, 45);
            this.SelectedProductLabel.TabIndex = 9;
            this.SelectedProductLabel.Text = "Selected Product :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(1106, 242);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(200, 40);
            this.label2.TabIndex = 10;
            this.label2.Text = "Product ID :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(1106, 547);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(172, 40);
            this.label1.TabIndex = 11;
            this.label1.Text = "Category :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(1106, 478);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(179, 40);
            this.label3.TabIndex = 12;
            this.label3.Text = "Available :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(1106, 399);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(111, 40);
            this.label4.TabIndex = 13;
            this.label4.Text = "Price :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(1106, 315);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(124, 40);
            this.label5.TabIndex = 14;
            this.label5.Text = "Name :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(1214, 619);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(240, 40);
            this.label6.TabIndex = 15;
            this.label6.Text = "Add Quantity :";
            // 
            // ProductIdText
            // 
            this.ProductIdText.Enabled = false;
            this.ProductIdText.Location = new System.Drawing.Point(1312, 242);
            this.ProductIdText.Name = "ProductIdText";
            this.ProductIdText.Size = new System.Drawing.Size(227, 31);
            this.ProductIdText.TabIndex = 16;
            // 
            // CategoryText
            // 
            this.CategoryText.Enabled = false;
            this.CategoryText.Location = new System.Drawing.Point(1312, 556);
            this.CategoryText.Name = "CategoryText";
            this.CategoryText.Size = new System.Drawing.Size(227, 31);
            this.CategoryText.TabIndex = 17;
            // 
            // AvailableText
            // 
            this.AvailableText.Enabled = false;
            this.AvailableText.Location = new System.Drawing.Point(1312, 487);
            this.AvailableText.Name = "AvailableText";
            this.AvailableText.Size = new System.Drawing.Size(227, 31);
            this.AvailableText.TabIndex = 18;
            // 
            // PriceText
            // 
            this.PriceText.Enabled = false;
            this.PriceText.Location = new System.Drawing.Point(1312, 408);
            this.PriceText.Name = "PriceText";
            this.PriceText.Size = new System.Drawing.Size(227, 31);
            this.PriceText.TabIndex = 19;
            // 
            // NameText
            // 
            this.NameText.Enabled = false;
            this.NameText.Location = new System.Drawing.Point(1312, 324);
            this.NameText.Name = "NameText";
            this.NameText.Size = new System.Drawing.Size(227, 31);
            this.NameText.TabIndex = 20;
            this.NameText.TextChanged += new System.EventHandler(this.textBox5_TextChanged);
            // 
            // QuantityText
            // 
            this.QuantityText.Location = new System.Drawing.Point(1221, 681);
            this.QuantityText.Name = "QuantityText";
            this.QuantityText.Size = new System.Drawing.Size(188, 31);
            this.QuantityText.TabIndex = 21;
            // 
            // AddCartButton
            // 
            this.AddCartButton.BackColor = System.Drawing.Color.LightBlue;
            this.AddCartButton.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AddCartButton.Location = new System.Drawing.Point(1141, 727);
            this.AddCartButton.Name = "AddCartButton";
            this.AddCartButton.Size = new System.Drawing.Size(382, 63);
            this.AddCartButton.TabIndex = 22;
            this.AddCartButton.Text = "Add to Cart";
            this.AddCartButton.UseVisualStyleBackColor = false;
            this.AddCartButton.Click += new System.EventHandler(this.AddCartButton_Click);
            // 
            // GoCartButton
            // 
            this.GoCartButton.BackColor = System.Drawing.Color.PowderBlue;
            this.GoCartButton.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GoCartButton.Location = new System.Drawing.Point(1141, 812);
            this.GoCartButton.Name = "GoCartButton";
            this.GoCartButton.Size = new System.Drawing.Size(382, 63);
            this.GoCartButton.TabIndex = 23;
            this.GoCartButton.Text = "Go to Cart";
            this.GoCartButton.UseVisualStyleBackColor = false;
            this.GoCartButton.Click += new System.EventHandler(this.GoCartButton_Click);
            // 
            // ProductView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1574, 979);
            this.Controls.Add(this.GoCartButton);
            this.Controls.Add(this.AddCartButton);
            this.Controls.Add(this.QuantityText);
            this.Controls.Add(this.NameText);
            this.Controls.Add(this.PriceText);
            this.Controls.Add(this.AvailableText);
            this.Controls.Add(this.CategoryText);
            this.Controls.Add(this.ProductIdText);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.SelectedProductLabel);
            this.Controls.Add(this.ProfileButton);
            this.Controls.Add(this.ProductListLabel);
            this.Controls.Add(this.ResetButton);
            this.Controls.Add(this.SearchButton);
            this.Controls.Add(this.SearchNameText);
            this.Controls.Add(this.SearchNameLabel);
            this.Controls.Add(this.CategoryLabel);
            this.Controls.Add(this.CategoryComboBox);
            this.Controls.Add(this.ProductDataGrid);
            this.MaximumSize = new System.Drawing.Size(1600, 1050);
            this.MinimizeBox = false;
            this.Name = "ProductView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "ProductView";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.ProductView_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ProductDataGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView ProductDataGrid;
        private System.Windows.Forms.ComboBox CategoryComboBox;
        private System.Windows.Forms.Label CategoryLabel;
        private System.Windows.Forms.Label SearchNameLabel;
        private System.Windows.Forms.TextBox SearchNameText;
        private System.Windows.Forms.Button SearchButton;
        private System.Windows.Forms.Button ResetButton;
        private System.Windows.Forms.Label ProductListLabel;
        private System.Windows.Forms.Button ProfileButton;
        private System.Windows.Forms.Label SelectedProductLabel;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox ProductIdText;
        private System.Windows.Forms.TextBox CategoryText;
        private System.Windows.Forms.TextBox AvailableText;
        private System.Windows.Forms.TextBox PriceText;
        private System.Windows.Forms.TextBox NameText;
        private System.Windows.Forms.TextBox QuantityText;
        private System.Windows.Forms.Button AddCartButton;
        private System.Windows.Forms.Button GoCartButton;
    }
}