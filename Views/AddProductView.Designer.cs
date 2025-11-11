namespace OnlineSuperShop.Views
{
    partial class AddProductView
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
            this.BidDataGrid = new System.Windows.Forms.DataGridView();
            this.ProductDataGrid = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.BidCatagoryComboBox = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.SearchNameText = new System.Windows.Forms.TextBox();
            this.SearchButton = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.SupplierNameText = new System.Windows.Forms.TextBox();
            this.PriceText = new System.Windows.Forms.TextBox();
            this.QuantityText = new System.Windows.Forms.TextBox();
            this.ProductNameText = new System.Windows.Forms.TextBox();
            this.ProductIdText = new System.Windows.Forms.TextBox();
            this.SupplierIdText = new System.Windows.Forms.TextBox();
            this.AddButton = new System.Windows.Forms.Button();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.UpdateButton = new System.Windows.Forms.Button();
            this.NameText = new System.Windows.Forms.TextBox();
            this.IdText = new System.Windows.Forms.TextBox();
            this.SetPriceText = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.ProductCategoryComboBox = new System.Windows.Forms.ComboBox();
            this.label16 = new System.Windows.Forms.Label();
            this.PNameText = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.label17 = new System.Windows.Forms.Label();
            this.ResetButton = new System.Windows.Forms.Button();
            this.BackButton = new System.Windows.Forms.Button();
            this.label18 = new System.Windows.Forms.Label();
            this.TotalPriceText = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.BidDataGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ProductDataGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // BidDataGrid
            // 
            this.BidDataGrid.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.BidDataGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.BidDataGrid.Location = new System.Drawing.Point(12, 224);
            this.BidDataGrid.Name = "BidDataGrid";
            this.BidDataGrid.RowHeadersWidth = 82;
            this.BidDataGrid.RowTemplate.Height = 33;
            this.BidDataGrid.Size = new System.Drawing.Size(685, 893);
            this.BidDataGrid.TabIndex = 0;
            this.BidDataGrid.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.BidDataGrid_CellContentClick);
            // 
            // ProductDataGrid
            // 
            this.ProductDataGrid.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.ProductDataGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.ProductDataGrid.Location = new System.Drawing.Point(1279, 224);
            this.ProductDataGrid.Name = "ProductDataGrid";
            this.ProductDataGrid.RowHeadersWidth = 82;
            this.ProductDataGrid.RowTemplate.Height = 33;
            this.ProductDataGrid.Size = new System.Drawing.Size(810, 893);
            this.ProductDataGrid.TabIndex = 1;
            this.ProductDataGrid.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ProductDataGrid_CellContentClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 178);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(223, 40);
            this.label1.TabIndex = 2;
            this.label1.Text = "Bidding List :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 26);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(172, 40);
            this.label2.TabIndex = 3;
            this.label2.Text = "Category :";
            // 
            // BidCatagoryComboBox
            // 
            this.BidCatagoryComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.BidCatagoryComboBox.FormattingEnabled = true;
            this.BidCatagoryComboBox.Items.AddRange(new object[] {
            "All",
            "Meat",
            "Fish",
            "Vegetable",
            "Fruit",
            "Stationary",
            "Fashion and Clothing",
            "Beauty and Health",
            "Pet Care"});
            this.BidCatagoryComboBox.Location = new System.Drawing.Point(19, 103);
            this.BidCatagoryComboBox.Name = "BidCatagoryComboBox";
            this.BidCatagoryComboBox.Size = new System.Drawing.Size(297, 33);
            this.BidCatagoryComboBox.TabIndex = 4;
            this.BidCatagoryComboBox.SelectedIndexChanged += new System.EventHandler(this.BidCatagoryComboBox_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(432, 26);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(249, 40);
            this.label3.TabIndex = 5;
            this.label3.Text = "Product Name :";
            // 
            // SearchNameText
            // 
            this.SearchNameText.Location = new System.Drawing.Point(439, 105);
            this.SearchNameText.Name = "SearchNameText";
            this.SearchNameText.Size = new System.Drawing.Size(258, 31);
            this.SearchNameText.TabIndex = 6;
            this.SearchNameText.TextChanged += new System.EventHandler(this.SearchNameText_TextChanged);
            // 
            // SearchButton
            // 
            this.SearchButton.BackColor = System.Drawing.Color.LightBlue;
            this.SearchButton.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SearchButton.Location = new System.Drawing.Point(439, 164);
            this.SearchButton.Name = "SearchButton";
            this.SearchButton.Size = new System.Drawing.Size(258, 42);
            this.SearchButton.TabIndex = 7;
            this.SearchButton.Text = "Search";
            this.SearchButton.UseVisualStyleBackColor = false;
            this.SearchButton.Click += new System.EventHandler(this.SearchButton_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Mongolian Baiti", 16.125F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(884, 114);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(252, 45);
            this.label4.TabIndex = 8;
            this.label4.Text = "Add Product";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Mongolian Baiti", 16.125F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(844, 755);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(305, 45);
            this.label5.TabIndex = 9;
            this.label5.Text = "Update Product";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(719, 185);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(201, 40);
            this.label6.TabIndex = 10;
            this.label6.Text = "Supplier ID:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(719, 397);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(240, 40);
            this.label7.TabIndex = 11;
            this.label7.Text = "Product Name:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(719, 330);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(191, 40);
            this.label8.TabIndex = 12;
            this.label8.Text = "Product ID:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(719, 261);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(250, 40);
            this.label9.TabIndex = 13;
            this.label9.Text = "Supplier Name:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(719, 464);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(157, 40);
            this.label10.TabIndex = 14;
            this.label10.Text = "Quantity:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(719, 533);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(111, 40);
            this.label11.TabIndex = 15;
            this.label11.Text = "Price :";
            // 
            // SupplierNameText
            // 
            this.SupplierNameText.Enabled = false;
            this.SupplierNameText.Location = new System.Drawing.Point(990, 261);
            this.SupplierNameText.Name = "SupplierNameText";
            this.SupplierNameText.Size = new System.Drawing.Size(258, 31);
            this.SupplierNameText.TabIndex = 16;
            // 
            // PriceText
            // 
            this.PriceText.Enabled = false;
            this.PriceText.Location = new System.Drawing.Point(990, 533);
            this.PriceText.Name = "PriceText";
            this.PriceText.Size = new System.Drawing.Size(258, 31);
            this.PriceText.TabIndex = 17;
            // 
            // QuantityText
            // 
            this.QuantityText.Enabled = false;
            this.QuantityText.Location = new System.Drawing.Point(990, 464);
            this.QuantityText.Name = "QuantityText";
            this.QuantityText.Size = new System.Drawing.Size(258, 31);
            this.QuantityText.TabIndex = 18;
            // 
            // ProductNameText
            // 
            this.ProductNameText.Enabled = false;
            this.ProductNameText.Location = new System.Drawing.Point(990, 397);
            this.ProductNameText.Name = "ProductNameText";
            this.ProductNameText.Size = new System.Drawing.Size(258, 31);
            this.ProductNameText.TabIndex = 19;
            this.ProductNameText.TextChanged += new System.EventHandler(this.textBox4_TextChanged);
            // 
            // ProductIdText
            // 
            this.ProductIdText.Enabled = false;
            this.ProductIdText.Location = new System.Drawing.Point(990, 330);
            this.ProductIdText.Name = "ProductIdText";
            this.ProductIdText.Size = new System.Drawing.Size(258, 31);
            this.ProductIdText.TabIndex = 20;
            // 
            // SupplierIdText
            // 
            this.SupplierIdText.Enabled = false;
            this.SupplierIdText.Location = new System.Drawing.Point(990, 194);
            this.SupplierIdText.Name = "SupplierIdText";
            this.SupplierIdText.Size = new System.Drawing.Size(258, 31);
            this.SupplierIdText.TabIndex = 21;
            // 
            // AddButton
            // 
            this.AddButton.BackColor = System.Drawing.Color.LightBlue;
            this.AddButton.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AddButton.Location = new System.Drawing.Point(864, 669);
            this.AddButton.Name = "AddButton";
            this.AddButton.Size = new System.Drawing.Size(272, 55);
            this.AddButton.TabIndex = 22;
            this.AddButton.Text = "Purchase";
            this.AddButton.UseVisualStyleBackColor = false;
            this.AddButton.Click += new System.EventHandler(this.AddButton_Click);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(719, 969);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(167, 40);
            this.label12.TabIndex = 23;
            this.label12.Text = "Set Price :";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(719, 900);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(124, 40);
            this.label13.TabIndex = 24;
            this.label13.Text = "Name :";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(719, 835);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(191, 40);
            this.label14.TabIndex = 25;
            this.label14.Text = "Product ID:";
            // 
            // UpdateButton
            // 
            this.UpdateButton.BackColor = System.Drawing.Color.LightBlue;
            this.UpdateButton.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UpdateButton.Location = new System.Drawing.Point(864, 1040);
            this.UpdateButton.Name = "UpdateButton";
            this.UpdateButton.Size = new System.Drawing.Size(272, 60);
            this.UpdateButton.TabIndex = 26;
            this.UpdateButton.Text = "Update";
            this.UpdateButton.UseVisualStyleBackColor = false;
            this.UpdateButton.Click += new System.EventHandler(this.UpdateButton_Click);
            // 
            // NameText
            // 
            this.NameText.Enabled = false;
            this.NameText.Location = new System.Drawing.Point(990, 909);
            this.NameText.Name = "NameText";
            this.NameText.Size = new System.Drawing.Size(258, 31);
            this.NameText.TabIndex = 27;
            // 
            // IdText
            // 
            this.IdText.Enabled = false;
            this.IdText.Location = new System.Drawing.Point(990, 835);
            this.IdText.Name = "IdText";
            this.IdText.Size = new System.Drawing.Size(258, 31);
            this.IdText.TabIndex = 28;
            // 
            // SetPriceText
            // 
            this.SetPriceText.Location = new System.Drawing.Point(990, 978);
            this.SetPriceText.Name = "SetPriceText";
            this.SetPriceText.Size = new System.Drawing.Size(258, 31);
            this.SetPriceText.TabIndex = 29;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(1272, 26);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(172, 40);
            this.label15.TabIndex = 30;
            this.label15.Text = "Category :";
            // 
            // ProductCategoryComboBox
            // 
            this.ProductCategoryComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ProductCategoryComboBox.FormattingEnabled = true;
            this.ProductCategoryComboBox.Items.AddRange(new object[] {
            "All",
            "Meat",
            "Fish",
            "Vegetable",
            "Fruit",
            "Stationary",
            "Fashion and Clothing",
            "Beauty and Health",
            "Pet Care"});
            this.ProductCategoryComboBox.Location = new System.Drawing.Point(1279, 105);
            this.ProductCategoryComboBox.Name = "ProductCategoryComboBox";
            this.ProductCategoryComboBox.Size = new System.Drawing.Size(297, 33);
            this.ProductCategoryComboBox.TabIndex = 31;
            this.ProductCategoryComboBox.SelectedIndexChanged += new System.EventHandler(this.ProductCategoryComboBox_SelectedIndexChanged);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(1272, 163);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(218, 40);
            this.label16.TabIndex = 32;
            this.label16.Text = "Product List :";
            // 
            // PNameText
            // 
            this.PNameText.Location = new System.Drawing.Point(1619, 86);
            this.PNameText.Name = "PNameText";
            this.PNameText.Size = new System.Drawing.Size(258, 31);
            this.PNameText.TabIndex = 34;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.LightBlue;
            this.button1.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(1619, 144);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(258, 42);
            this.button1.TabIndex = 35;
            this.button1.Text = "Search";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(1612, 26);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(249, 40);
            this.label17.TabIndex = 36;
            this.label17.Text = "Product Name :";
            // 
            // ResetButton
            // 
            this.ResetButton.BackColor = System.Drawing.Color.LightBlue;
            this.ResetButton.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ResetButton.Location = new System.Drawing.Point(1907, 135);
            this.ResetButton.Name = "ResetButton";
            this.ResetButton.Size = new System.Drawing.Size(182, 56);
            this.ResetButton.TabIndex = 37;
            this.ResetButton.Text = "Reset";
            this.ResetButton.UseVisualStyleBackColor = false;
            this.ResetButton.Click += new System.EventHandler(this.ResetButton_Click);
            // 
            // BackButton
            // 
            this.BackButton.BackColor = System.Drawing.Color.PowderBlue;
            this.BackButton.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BackButton.Location = new System.Drawing.Point(1907, 47);
            this.BackButton.Name = "BackButton";
            this.BackButton.Size = new System.Drawing.Size(182, 56);
            this.BackButton.TabIndex = 38;
            this.BackButton.Text = "Back";
            this.BackButton.UseVisualStyleBackColor = false;
            this.BackButton.Click += new System.EventHandler(this.BackButton_Click);
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(719, 602);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(198, 40);
            this.label18.TabIndex = 39;
            this.label18.Text = "Total Price :";
            // 
            // TotalPriceText
            // 
            this.TotalPriceText.Enabled = false;
            this.TotalPriceText.Location = new System.Drawing.Point(990, 602);
            this.TotalPriceText.Name = "TotalPriceText";
            this.TotalPriceText.Size = new System.Drawing.Size(258, 31);
            this.TotalPriceText.TabIndex = 40;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Palatino Linotype", 16.125F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.Location = new System.Drawing.Point(745, 26);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(503, 58);
            this.label19.TabIndex = 41;
            this.label19.Text = "Product Operation Form";
            // 
            // AddProductView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(2114, 1129);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.TotalPriceText);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.BackButton);
            this.Controls.Add(this.ResetButton);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.PNameText);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.ProductCategoryComboBox);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.SetPriceText);
            this.Controls.Add(this.IdText);
            this.Controls.Add(this.NameText);
            this.Controls.Add(this.UpdateButton);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.AddButton);
            this.Controls.Add(this.SupplierIdText);
            this.Controls.Add(this.ProductIdText);
            this.Controls.Add(this.ProductNameText);
            this.Controls.Add(this.QuantityText);
            this.Controls.Add(this.PriceText);
            this.Controls.Add(this.SupplierNameText);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.SearchButton);
            this.Controls.Add(this.SearchNameText);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.BidCatagoryComboBox);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ProductDataGrid);
            this.Controls.Add(this.BidDataGrid);
            this.MaximumSize = new System.Drawing.Size(2140, 1200);
            this.MinimizeBox = false;
            this.Name = "AddProductView";
            this.Text = "AddProductView";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.AddProductView_Load);
            ((System.ComponentModel.ISupportInitialize)(this.BidDataGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ProductDataGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView BidDataGrid;
        private System.Windows.Forms.DataGridView ProductDataGrid;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox BidCatagoryComboBox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox SearchNameText;
        private System.Windows.Forms.Button SearchButton;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox SupplierNameText;
        private System.Windows.Forms.TextBox PriceText;
        private System.Windows.Forms.TextBox QuantityText;
        private System.Windows.Forms.TextBox ProductNameText;
        private System.Windows.Forms.TextBox ProductIdText;
        private System.Windows.Forms.TextBox SupplierIdText;
        private System.Windows.Forms.Button AddButton;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Button UpdateButton;
        private System.Windows.Forms.TextBox NameText;
        private System.Windows.Forms.TextBox IdText;
        private System.Windows.Forms.TextBox SetPriceText;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.ComboBox ProductCategoryComboBox;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox PNameText;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Button ResetButton;
        private System.Windows.Forms.Button BackButton;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.TextBox TotalPriceText;
        private System.Windows.Forms.Label label19;
    }
}