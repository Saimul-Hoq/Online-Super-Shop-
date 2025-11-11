namespace OnlineSuperShop.Views
{
    partial class SupplierView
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
            this.DemandDataGrid = new System.Windows.Forms.DataGridView();
            this.BidDataGrid = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.SearchNameText = new System.Windows.Forms.TextBox();
            this.CatagoryComboBox = new System.Windows.Forms.ComboBox();
            this.SearchButton = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.QuantityText = new System.Windows.Forms.TextBox();
            this.NameText = new System.Windows.Forms.TextBox();
            this.ProductIdText = new System.Windows.Forms.TextBox();
            this.PriceText = new System.Windows.Forms.TextBox();
            this.BidButton = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.MineCheckBox = new System.Windows.Forms.CheckBox();
            this.label10 = new System.Windows.Forms.Label();
            this.BidCategoryComboBox = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.BidNameText = new System.Windows.Forms.TextBox();
            this.BidSearchButton = new System.Windows.Forms.Button();
            this.ProductNameText = new System.Windows.Forms.TextBox();
            this.IdText = new System.Windows.Forms.TextBox();
            this.SupplierNameText = new System.Windows.Forms.TextBox();
            this.SupplierIdText = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.EditBidPriceText = new System.Windows.Forms.TextBox();
            this.EditPriceButton = new System.Windows.Forms.Button();
            this.label17 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.DemandDataGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.BidDataGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // DemandDataGrid
            // 
            this.DemandDataGrid.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.DemandDataGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DemandDataGrid.Location = new System.Drawing.Point(12, 185);
            this.DemandDataGrid.Name = "DemandDataGrid";
            this.DemandDataGrid.RowHeadersWidth = 82;
            this.DemandDataGrid.RowTemplate.Height = 33;
            this.DemandDataGrid.Size = new System.Drawing.Size(704, 932);
            this.DemandDataGrid.TabIndex = 0;
            this.DemandDataGrid.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DemandDataGrid_CellContentClick);
            // 
            // BidDataGrid
            // 
            this.BidDataGrid.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.BidDataGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.BidDataGrid.Location = new System.Drawing.Point(1288, 185);
            this.BidDataGrid.Name = "BidDataGrid";
            this.BidDataGrid.RowHeadersWidth = 82;
            this.BidDataGrid.RowTemplate.Height = 33;
            this.BidDataGrid.Size = new System.Drawing.Size(774, 932);
            this.BidDataGrid.TabIndex = 1;
            this.BidDataGrid.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.BidDataGrid_CellContentClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(21, 125);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(228, 40);
            this.label1.TabIndex = 2;
            this.label1.Text = "Demand List :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(21, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(172, 40);
            this.label2.TabIndex = 3;
            this.label2.Text = "Category :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(428, 22);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(249, 40);
            this.label3.TabIndex = 4;
            this.label3.Text = "Product Name :";
            // 
            // SearchNameText
            // 
            this.SearchNameText.Location = new System.Drawing.Point(435, 80);
            this.SearchNameText.Name = "SearchNameText";
            this.SearchNameText.Size = new System.Drawing.Size(242, 31);
            this.SearchNameText.TabIndex = 5;
            // 
            // CatagoryComboBox
            // 
            this.CatagoryComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CatagoryComboBox.FormattingEnabled = true;
            this.CatagoryComboBox.Items.AddRange(new object[] {
            "All",
            "Meat",
            "Fish",
            "Vegetable",
            "Fruit",
            "Stationary",
            "Fashion and Clothing",
            "Beauty and Health",
            "Pet Care"});
            this.CatagoryComboBox.Location = new System.Drawing.Point(28, 80);
            this.CatagoryComboBox.Name = "CatagoryComboBox";
            this.CatagoryComboBox.Size = new System.Drawing.Size(313, 33);
            this.CatagoryComboBox.TabIndex = 6;
            this.CatagoryComboBox.SelectedIndexChanged += new System.EventHandler(this.CatagoryComboBox_SelectedIndexChanged);
            // 
            // SearchButton
            // 
            this.SearchButton.BackColor = System.Drawing.Color.LightBlue;
            this.SearchButton.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SearchButton.Location = new System.Drawing.Point(435, 125);
            this.SearchButton.Name = "SearchButton";
            this.SearchButton.Size = new System.Drawing.Size(242, 47);
            this.SearchButton.TabIndex = 7;
            this.SearchButton.Text = "Search";
            this.SearchButton.UseVisualStyleBackColor = false;
            this.SearchButton.Click += new System.EventHandler(this.SearchButton_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Mongolian Baiti", 16.125F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(850, 132);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(328, 45);
            this.label4.TabIndex = 8;
            this.label4.Text = "Selected Product";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(824, 436);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(278, 40);
            this.label5.TabIndex = 9;
            this.label5.Text = "Set Bidding Price";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(748, 371);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(166, 40);
            this.label6.TabIndex = 10;
            this.label6.Text = "Quantity :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(748, 285);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(124, 40);
            this.label7.TabIndex = 11;
            this.label7.Text = "Name :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(748, 207);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(75, 40);
            this.label8.TabIndex = 12;
            this.label8.Text = "ID :";
            // 
            // QuantityText
            // 
            this.QuantityText.Enabled = false;
            this.QuantityText.Location = new System.Drawing.Point(917, 380);
            this.QuantityText.Name = "QuantityText";
            this.QuantityText.Size = new System.Drawing.Size(304, 31);
            this.QuantityText.TabIndex = 13;
            // 
            // NameText
            // 
            this.NameText.Enabled = false;
            this.NameText.Location = new System.Drawing.Point(917, 294);
            this.NameText.Name = "NameText";
            this.NameText.Size = new System.Drawing.Size(304, 31);
            this.NameText.TabIndex = 14;
            // 
            // ProductIdText
            // 
            this.ProductIdText.Enabled = false;
            this.ProductIdText.Location = new System.Drawing.Point(917, 216);
            this.ProductIdText.Name = "ProductIdText";
            this.ProductIdText.Size = new System.Drawing.Size(304, 31);
            this.ProductIdText.TabIndex = 15;
            // 
            // PriceText
            // 
            this.PriceText.Location = new System.Drawing.Point(799, 494);
            this.PriceText.Name = "PriceText";
            this.PriceText.Size = new System.Drawing.Size(359, 31);
            this.PriceText.TabIndex = 16;
            // 
            // BidButton
            // 
            this.BidButton.BackColor = System.Drawing.Color.LightBlue;
            this.BidButton.Font = new System.Drawing.Font("Mongolian Baiti", 16.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BidButton.Location = new System.Drawing.Point(799, 542);
            this.BidButton.Name = "BidButton";
            this.BidButton.Size = new System.Drawing.Size(359, 58);
            this.BidButton.TabIndex = 17;
            this.BidButton.Text = "Bid Product";
            this.BidButton.UseVisualStyleBackColor = false;
            this.BidButton.Click += new System.EventHandler(this.BidButton_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(1273, 132);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(223, 40);
            this.label9.TabIndex = 18;
            this.label9.Text = "Bidding List :";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.LightBlue;
            this.button1.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(1861, 78);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(186, 52);
            this.button1.TabIndex = 19;
            this.button1.Text = "Reset";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.LightBlue;
            this.button2.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(1861, 12);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(188, 54);
            this.button2.TabIndex = 20;
            this.button2.Text = "Profile";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // MineCheckBox
            // 
            this.MineCheckBox.AutoSize = true;
            this.MineCheckBox.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MineCheckBox.Location = new System.Drawing.Point(1861, 136);
            this.MineCheckBox.Name = "MineCheckBox";
            this.MineCheckBox.Size = new System.Drawing.Size(186, 38);
            this.MineCheckBox.TabIndex = 21;
            this.MineCheckBox.Text = "Mine Only";
            this.MineCheckBox.UseVisualStyleBackColor = true;
            this.MineCheckBox.CheckedChanged += new System.EventHandler(this.MineCheckBox_CheckedChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(1273, 22);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(172, 40);
            this.label10.TabIndex = 22;
            this.label10.Text = "Category :";
            // 
            // BidCategoryComboBox
            // 
            this.BidCategoryComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.BidCategoryComboBox.FormattingEnabled = true;
            this.BidCategoryComboBox.Items.AddRange(new object[] {
            "All",
            "Meat",
            "Fish",
            "Vegetable",
            "Fruit",
            "Stationary",
            "Fashion and Clothing",
            "Beauty and Health",
            "Pet Care"});
            this.BidCategoryComboBox.Location = new System.Drawing.Point(1275, 80);
            this.BidCategoryComboBox.Name = "BidCategoryComboBox";
            this.BidCategoryComboBox.Size = new System.Drawing.Size(272, 33);
            this.BidCategoryComboBox.TabIndex = 23;
            this.BidCategoryComboBox.SelectedIndexChanged += new System.EventHandler(this.BidCategoryComboBox_SelectedIndexChanged);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(1573, 19);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(249, 40);
            this.label11.TabIndex = 24;
            this.label11.Text = "Product Name :";
            // 
            // BidNameText
            // 
            this.BidNameText.Location = new System.Drawing.Point(1580, 78);
            this.BidNameText.Name = "BidNameText";
            this.BidNameText.Size = new System.Drawing.Size(242, 31);
            this.BidNameText.TabIndex = 25;
            // 
            // BidSearchButton
            // 
            this.BidSearchButton.BackColor = System.Drawing.Color.LightBlue;
            this.BidSearchButton.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BidSearchButton.Location = new System.Drawing.Point(1580, 122);
            this.BidSearchButton.Name = "BidSearchButton";
            this.BidSearchButton.Size = new System.Drawing.Size(242, 47);
            this.BidSearchButton.TabIndex = 26;
            this.BidSearchButton.Text = "Search";
            this.BidSearchButton.UseVisualStyleBackColor = false;
            this.BidSearchButton.Click += new System.EventHandler(this.BidSearchButton_Click);
            // 
            // ProductNameText
            // 
            this.ProductNameText.Enabled = false;
            this.ProductNameText.Location = new System.Drawing.Point(994, 912);
            this.ProductNameText.Name = "ProductNameText";
            this.ProductNameText.Size = new System.Drawing.Size(257, 31);
            this.ProductNameText.TabIndex = 27;
            // 
            // IdText
            // 
            this.IdText.Enabled = false;
            this.IdText.Location = new System.Drawing.Point(994, 840);
            this.IdText.Name = "IdText";
            this.IdText.Size = new System.Drawing.Size(257, 31);
            this.IdText.TabIndex = 28;
            // 
            // SupplierNameText
            // 
            this.SupplierNameText.Enabled = false;
            this.SupplierNameText.Location = new System.Drawing.Point(994, 776);
            this.SupplierNameText.Name = "SupplierNameText";
            this.SupplierNameText.Size = new System.Drawing.Size(257, 31);
            this.SupplierNameText.TabIndex = 29;
            // 
            // SupplierIdText
            // 
            this.SupplierIdText.Enabled = false;
            this.SupplierIdText.Location = new System.Drawing.Point(994, 710);
            this.SupplierIdText.Name = "SupplierIdText";
            this.SupplierIdText.Size = new System.Drawing.Size(257, 31);
            this.SupplierIdText.TabIndex = 30;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(722, 903);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(240, 40);
            this.label12.TabIndex = 31;
            this.label12.Text = "Product Name:";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(722, 831);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(191, 40);
            this.label13.TabIndex = 32;
            this.label13.Text = "Product ID:";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(722, 767);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(250, 40);
            this.label14.TabIndex = 33;
            this.label14.Text = "Supplier Name:";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(722, 701);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(210, 40);
            this.label15.TabIndex = 34;
            this.label15.Text = "Supplier ID :";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(722, 967);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(222, 40);
            this.label16.TabIndex = 35;
            this.label16.Text = "Bidding Price";
            // 
            // EditBidPriceText
            // 
            this.EditBidPriceText.Location = new System.Drawing.Point(994, 976);
            this.EditBidPriceText.Name = "EditBidPriceText";
            this.EditBidPriceText.Size = new System.Drawing.Size(257, 31);
            this.EditBidPriceText.TabIndex = 36;
            // 
            // EditPriceButton
            // 
            this.EditPriceButton.BackColor = System.Drawing.Color.LightBlue;
            this.EditPriceButton.Font = new System.Drawing.Font("Mongolian Baiti", 16.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EditPriceButton.Location = new System.Drawing.Point(799, 1039);
            this.EditPriceButton.Name = "EditPriceButton";
            this.EditPriceButton.Size = new System.Drawing.Size(359, 58);
            this.EditPriceButton.TabIndex = 37;
            this.EditPriceButton.Text = "Edit Price";
            this.EditPriceButton.UseVisualStyleBackColor = false;
            this.EditPriceButton.Click += new System.EventHandler(this.EditPriceButton_Click);
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Palatino Linotype", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(744, 22);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(473, 65);
            this.label17.TabIndex = 38;
            this.label17.Text = "Supplier Dashboard";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Mongolian Baiti", 16.125F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(861, 635);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(252, 45);
            this.label18.TabIndex = 39;
            this.label18.Text = "Selected Bid";
            // 
            // SupplierView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(2074, 1129);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.EditPriceButton);
            this.Controls.Add(this.EditBidPriceText);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.SupplierIdText);
            this.Controls.Add(this.SupplierNameText);
            this.Controls.Add(this.IdText);
            this.Controls.Add(this.ProductNameText);
            this.Controls.Add(this.BidSearchButton);
            this.Controls.Add(this.BidNameText);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.BidCategoryComboBox);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.MineCheckBox);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.BidButton);
            this.Controls.Add(this.PriceText);
            this.Controls.Add(this.ProductIdText);
            this.Controls.Add(this.NameText);
            this.Controls.Add(this.QuantityText);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.SearchButton);
            this.Controls.Add(this.CatagoryComboBox);
            this.Controls.Add(this.SearchNameText);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.BidDataGrid);
            this.Controls.Add(this.DemandDataGrid);
            this.MaximumSize = new System.Drawing.Size(2100, 1200);
            this.MinimizeBox = false;
            this.Name = "SupplierView";
            this.Text = "SupplierView";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.SupplierView_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DemandDataGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.BidDataGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView DemandDataGrid;
        private System.Windows.Forms.DataGridView BidDataGrid;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox SearchNameText;
        private System.Windows.Forms.ComboBox CatagoryComboBox;
        private System.Windows.Forms.Button SearchButton;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox QuantityText;
        private System.Windows.Forms.TextBox NameText;
        private System.Windows.Forms.TextBox ProductIdText;
        private System.Windows.Forms.TextBox PriceText;
        private System.Windows.Forms.Button BidButton;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.CheckBox MineCheckBox;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox BidCategoryComboBox;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox BidNameText;
        private System.Windows.Forms.Button BidSearchButton;
        private System.Windows.Forms.TextBox ProductNameText;
        private System.Windows.Forms.TextBox IdText;
        private System.Windows.Forms.TextBox SupplierNameText;
        private System.Windows.Forms.TextBox SupplierIdText;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox EditBidPriceText;
        private System.Windows.Forms.Button EditPriceButton;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label18;
    }
}