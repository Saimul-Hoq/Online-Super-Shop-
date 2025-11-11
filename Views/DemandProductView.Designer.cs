namespace OnlineSuperShop.Views
{
    partial class DemandProductView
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
            this.DemandDataGrid = new System.Windows.Forms.DataGridView();
            this.CategoryComboBox = new System.Windows.Forms.ComboBox();
            this.CategoryLabel = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.SearchNameText = new System.Windows.Forms.TextBox();
            this.SearchButton = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.SetQuantityText = new System.Windows.Forms.TextBox();
            this.ProductIdText = new System.Windows.Forms.TextBox();
            this.NameText = new System.Windows.Forms.TextBox();
            this.DemandButton = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.NewProductIdText = new System.Windows.Forms.TextBox();
            this.NewNameText = new System.Windows.Forms.TextBox();
            this.NewCatagoryComboBox = new System.Windows.Forms.ComboBox();
            this.NewSetQuantityText = new System.Windows.Forms.TextBox();
            this.NewDemandButton = new System.Windows.Forms.Button();
            this.ResetButton = new System.Windows.Forms.Button();
            this.label12 = new System.Windows.Forms.Label();
            this.BackButton = new System.Windows.Forms.Button();
            this.label13 = new System.Windows.Forms.Label();
            this.PriceText = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.DemandCategoryComboBox = new System.Windows.Forms.ComboBox();
            this.label16 = new System.Windows.Forms.Label();
            this.SearchDemandText = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.IdText = new System.Windows.Forms.TextBox();
            this.NText = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.UpdatedQuantityText = new System.Windows.Forms.TextBox();
            this.UpdateButton = new System.Windows.Forms.Button();
            this.SearchButton2 = new System.Windows.Forms.Button();
            this.label20 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.ProductDataGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DemandDataGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // ProductDataGrid
            // 
            this.ProductDataGrid.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.ProductDataGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.ProductDataGrid.Location = new System.Drawing.Point(12, 190);
            this.ProductDataGrid.Name = "ProductDataGrid";
            this.ProductDataGrid.RowHeadersWidth = 82;
            this.ProductDataGrid.RowTemplate.Height = 33;
            this.ProductDataGrid.Size = new System.Drawing.Size(712, 916);
            this.ProductDataGrid.TabIndex = 0;
            this.ProductDataGrid.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ProductDataGrid_CellContentClick);
            // 
            // DemandDataGrid
            // 
            this.DemandDataGrid.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.DemandDataGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DemandDataGrid.Location = new System.Drawing.Point(1267, 190);
            this.DemandDataGrid.Name = "DemandDataGrid";
            this.DemandDataGrid.RowHeadersWidth = 82;
            this.DemandDataGrid.RowTemplate.Height = 33;
            this.DemandDataGrid.Size = new System.Drawing.Size(695, 701);
            this.DemandDataGrid.TabIndex = 1;
            this.DemandDataGrid.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DemandDataGrid_CellContentClick);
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
            this.CategoryComboBox.Location = new System.Drawing.Point(12, 83);
            this.CategoryComboBox.Name = "CategoryComboBox";
            this.CategoryComboBox.Size = new System.Drawing.Size(312, 33);
            this.CategoryComboBox.TabIndex = 2;
            this.CategoryComboBox.SelectedIndexChanged += new System.EventHandler(this.CategoryComboBox_SelectedIndexChanged);
            // 
            // CategoryLabel
            // 
            this.CategoryLabel.AutoSize = true;
            this.CategoryLabel.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CategoryLabel.Location = new System.Drawing.Point(12, 25);
            this.CategoryLabel.Name = "CategoryLabel";
            this.CategoryLabel.Size = new System.Drawing.Size(153, 40);
            this.CategoryLabel.TabIndex = 3;
            this.CategoryLabel.Text = "Category";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(433, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(249, 40);
            this.label1.TabIndex = 4;
            this.label1.Text = "Product Name :";
            // 
            // SearchNameText
            // 
            this.SearchNameText.Location = new System.Drawing.Point(438, 83);
            this.SearchNameText.Name = "SearchNameText";
            this.SearchNameText.Size = new System.Drawing.Size(244, 31);
            this.SearchNameText.TabIndex = 5;
            // 
            // SearchButton
            // 
            this.SearchButton.BackColor = System.Drawing.Color.LightBlue;
            this.SearchButton.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SearchButton.Location = new System.Drawing.Point(438, 130);
            this.SearchButton.Name = "SearchButton";
            this.SearchButton.Size = new System.Drawing.Size(243, 45);
            this.SearchButton.TabIndex = 6;
            this.SearchButton.Text = "Search";
            this.SearchButton.UseVisualStyleBackColor = false;
            this.SearchButton.Click += new System.EventHandler(this.SearchButton_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 135);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(218, 40);
            this.label2.TabIndex = 7;
            this.label2.Text = "Product List :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(804, 588);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(365, 40);
            this.label3.TabIndex = 8;
            this.label3.Text = "Demand New Product";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(776, 190);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(424, 40);
            this.label4.TabIndex = 9;
            this.label4.Text = "Demand Existing Product";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(726, 420);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(222, 40);
            this.label5.TabIndex = 10;
            this.label5.Text = "Set Quantity :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(731, 347);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(124, 40);
            this.label6.TabIndex = 11;
            this.label6.Text = "Name :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(731, 270);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(200, 40);
            this.label7.TabIndex = 12;
            this.label7.Text = "Product ID :";
            // 
            // SetQuantityText
            // 
            this.SetQuantityText.Location = new System.Drawing.Point(954, 429);
            this.SetQuantityText.Name = "SetQuantityText";
            this.SetQuantityText.Size = new System.Drawing.Size(286, 31);
            this.SetQuantityText.TabIndex = 13;
            // 
            // ProductIdText
            // 
            this.ProductIdText.Enabled = false;
            this.ProductIdText.Location = new System.Drawing.Point(959, 279);
            this.ProductIdText.Name = "ProductIdText";
            this.ProductIdText.Size = new System.Drawing.Size(286, 31);
            this.ProductIdText.TabIndex = 14;
            // 
            // NameText
            // 
            this.NameText.Enabled = false;
            this.NameText.Location = new System.Drawing.Point(959, 356);
            this.NameText.Name = "NameText";
            this.NameText.Size = new System.Drawing.Size(286, 31);
            this.NameText.TabIndex = 15;
            // 
            // DemandButton
            // 
            this.DemandButton.BackColor = System.Drawing.Color.LightBlue;
            this.DemandButton.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DemandButton.Location = new System.Drawing.Point(859, 493);
            this.DemandButton.Name = "DemandButton";
            this.DemandButton.Size = new System.Drawing.Size(266, 67);
            this.DemandButton.TabIndex = 16;
            this.DemandButton.Text = "Demand";
            this.DemandButton.UseVisualStyleBackColor = false;
            this.DemandButton.Click += new System.EventHandler(this.DemandButton_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(731, 659);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(200, 40);
            this.label8.TabIndex = 17;
            this.label8.Text = "Product ID :";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(731, 739);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(124, 40);
            this.label9.TabIndex = 18;
            this.label9.Text = "Name :";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(731, 951);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(213, 40);
            this.label10.TabIndex = 19;
            this.label10.Text = "Set Quantity:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(731, 815);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(172, 40);
            this.label11.TabIndex = 20;
            this.label11.Text = "Category :";
            // 
            // NewProductIdText
            // 
            this.NewProductIdText.Enabled = false;
            this.NewProductIdText.Location = new System.Drawing.Point(950, 668);
            this.NewProductIdText.Name = "NewProductIdText";
            this.NewProductIdText.Size = new System.Drawing.Size(286, 31);
            this.NewProductIdText.TabIndex = 21;
            // 
            // NewNameText
            // 
            this.NewNameText.Location = new System.Drawing.Point(950, 748);
            this.NewNameText.Name = "NewNameText";
            this.NewNameText.Size = new System.Drawing.Size(286, 31);
            this.NewNameText.TabIndex = 22;
            // 
            // NewCatagoryComboBox
            // 
            this.NewCatagoryComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.NewCatagoryComboBox.FormattingEnabled = true;
            this.NewCatagoryComboBox.Items.AddRange(new object[] {
            "Meat",
            "Fish",
            "Vegetable",
            "Fruit",
            "Stationary",
            "Fashion and Clothing",
            "Beauty and Health",
            "Pet Care"});
            this.NewCatagoryComboBox.Location = new System.Drawing.Point(950, 824);
            this.NewCatagoryComboBox.Name = "NewCatagoryComboBox";
            this.NewCatagoryComboBox.Size = new System.Drawing.Size(286, 33);
            this.NewCatagoryComboBox.TabIndex = 23;
            // 
            // NewSetQuantityText
            // 
            this.NewSetQuantityText.Location = new System.Drawing.Point(950, 960);
            this.NewSetQuantityText.Name = "NewSetQuantityText";
            this.NewSetQuantityText.Size = new System.Drawing.Size(286, 31);
            this.NewSetQuantityText.TabIndex = 24;
            // 
            // NewDemandButton
            // 
            this.NewDemandButton.BackColor = System.Drawing.Color.LightBlue;
            this.NewDemandButton.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NewDemandButton.Location = new System.Drawing.Point(859, 1025);
            this.NewDemandButton.Name = "NewDemandButton";
            this.NewDemandButton.Size = new System.Drawing.Size(266, 67);
            this.NewDemandButton.TabIndex = 25;
            this.NewDemandButton.Text = "Demand";
            this.NewDemandButton.UseVisualStyleBackColor = false;
            this.NewDemandButton.Click += new System.EventHandler(this.NewDemandButton_Click);
            // 
            // ResetButton
            // 
            this.ResetButton.BackColor = System.Drawing.Color.PowderBlue;
            this.ResetButton.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ResetButton.Location = new System.Drawing.Point(1776, 97);
            this.ResetButton.Name = "ResetButton";
            this.ResetButton.Size = new System.Drawing.Size(175, 55);
            this.ResetButton.TabIndex = 26;
            this.ResetButton.Text = "Reset";
            this.ResetButton.UseVisualStyleBackColor = false;
            this.ResetButton.Click += new System.EventHandler(this.ResetButton_Click);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(1269, 130);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(228, 40);
            this.label12.TabIndex = 27;
            this.label12.Text = "Demand List :";
            // 
            // BackButton
            // 
            this.BackButton.BackColor = System.Drawing.Color.LightBlue;
            this.BackButton.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BackButton.Location = new System.Drawing.Point(1776, 18);
            this.BackButton.Name = "BackButton";
            this.BackButton.Size = new System.Drawing.Size(175, 55);
            this.BackButton.TabIndex = 28;
            this.BackButton.Text = "Back";
            this.BackButton.UseVisualStyleBackColor = false;
            this.BackButton.Click += new System.EventHandler(this.BackButton_Click);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(731, 892);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(111, 40);
            this.label13.TabIndex = 29;
            this.label13.Text = "Price :";
            // 
            // PriceText
            // 
            this.PriceText.Location = new System.Drawing.Point(950, 892);
            this.PriceText.Name = "PriceText";
            this.PriceText.Size = new System.Drawing.Size(286, 31);
            this.PriceText.TabIndex = 30;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Palatino Linotype", 16.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(755, 56);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(472, 58);
            this.label14.TabIndex = 31;
            this.label14.Text = "Product Demand Form";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(1260, 25);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(153, 40);
            this.label15.TabIndex = 32;
            this.label15.Text = "Category";
            // 
            // DemandCategoryComboBox
            // 
            this.DemandCategoryComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.DemandCategoryComboBox.FormattingEnabled = true;
            this.DemandCategoryComboBox.Items.AddRange(new object[] {
            "All",
            "Meat",
            "Fish",
            "Vegetable",
            "Fruit",
            "Stationary",
            "Fashion and Clothing",
            "Beauty and Health",
            "Pet Care"});
            this.DemandCategoryComboBox.Location = new System.Drawing.Point(1267, 81);
            this.DemandCategoryComboBox.Name = "DemandCategoryComboBox";
            this.DemandCategoryComboBox.Size = new System.Drawing.Size(230, 33);
            this.DemandCategoryComboBox.TabIndex = 33;
            this.DemandCategoryComboBox.SelectedIndexChanged += new System.EventHandler(this.DemandCategoryComboBox_SelectedIndexChanged);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(1529, 25);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(124, 40);
            this.label16.TabIndex = 34;
            this.label16.Text = "Name :";
            // 
            // SearchDemandText
            // 
            this.SearchDemandText.Location = new System.Drawing.Point(1536, 83);
            this.SearchDemandText.Name = "SearchDemandText";
            this.SearchDemandText.Size = new System.Drawing.Size(204, 31);
            this.SearchDemandText.TabIndex = 35;
            this.SearchDemandText.TextChanged += new System.EventHandler(this.SearchDemandText_TextChanged);
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(1289, 971);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(75, 40);
            this.label17.TabIndex = 36;
            this.label17.Text = "ID :";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(1289, 1016);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(124, 40);
            this.label18.TabIndex = 37;
            this.label18.Text = "Name :";
            // 
            // IdText
            // 
            this.IdText.Enabled = false;
            this.IdText.Location = new System.Drawing.Point(1419, 971);
            this.IdText.Name = "IdText";
            this.IdText.Size = new System.Drawing.Size(217, 31);
            this.IdText.TabIndex = 38;
            // 
            // NText
            // 
            this.NText.Enabled = false;
            this.NText.Location = new System.Drawing.Point(1419, 1025);
            this.NText.Name = "NText";
            this.NText.Size = new System.Drawing.Size(217, 31);
            this.NText.TabIndex = 39;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.Location = new System.Drawing.Point(1288, 1075);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(292, 40);
            this.label19.TabIndex = 40;
            this.label19.Text = "Updated Quantity:";
            // 
            // UpdatedQuantityText
            // 
            this.UpdatedQuantityText.Location = new System.Drawing.Point(1586, 1075);
            this.UpdatedQuantityText.Name = "UpdatedQuantityText";
            this.UpdatedQuantityText.Size = new System.Drawing.Size(337, 31);
            this.UpdatedQuantityText.TabIndex = 41;
            // 
            // UpdateButton
            // 
            this.UpdateButton.BackColor = System.Drawing.Color.LightBlue;
            this.UpdateButton.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UpdateButton.Location = new System.Drawing.Point(1657, 971);
            this.UpdateButton.Name = "UpdateButton";
            this.UpdateButton.Size = new System.Drawing.Size(266, 81);
            this.UpdateButton.TabIndex = 42;
            this.UpdateButton.Text = "Update";
            this.UpdateButton.UseVisualStyleBackColor = false;
            this.UpdateButton.Click += new System.EventHandler(this.UpdateButton_Click);
            // 
            // SearchButton2
            // 
            this.SearchButton2.BackColor = System.Drawing.Color.LightBlue;
            this.SearchButton2.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SearchButton2.Location = new System.Drawing.Point(1536, 130);
            this.SearchButton2.Name = "SearchButton2";
            this.SearchButton2.Size = new System.Drawing.Size(204, 45);
            this.SearchButton2.TabIndex = 44;
            this.SearchButton2.Text = "Search";
            this.SearchButton2.UseVisualStyleBackColor = false;
            this.SearchButton2.Click += new System.EventHandler(this.button2_Click);
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Mongolian Baiti", 13.875F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(1288, 906);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(467, 40);
            this.label20.TabIndex = 45;
            this.label20.Text = "Update Demanded Quantity ";
            // 
            // DemandProductView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1974, 1129);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.SearchButton2);
            this.Controls.Add(this.UpdateButton);
            this.Controls.Add(this.UpdatedQuantityText);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.NText);
            this.Controls.Add(this.IdText);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.SearchDemandText);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.DemandCategoryComboBox);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.PriceText);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.BackButton);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.ResetButton);
            this.Controls.Add(this.NewDemandButton);
            this.Controls.Add(this.NewSetQuantityText);
            this.Controls.Add(this.NewCatagoryComboBox);
            this.Controls.Add(this.NewNameText);
            this.Controls.Add(this.NewProductIdText);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.DemandButton);
            this.Controls.Add(this.NameText);
            this.Controls.Add(this.ProductIdText);
            this.Controls.Add(this.SetQuantityText);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.SearchButton);
            this.Controls.Add(this.SearchNameText);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.CategoryLabel);
            this.Controls.Add(this.CategoryComboBox);
            this.Controls.Add(this.DemandDataGrid);
            this.Controls.Add(this.ProductDataGrid);
            this.MaximumSize = new System.Drawing.Size(2000, 1200);
            this.MinimizeBox = false;
            this.Name = "DemandProductView";
            this.Text = "DemandProductView";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.DemandProductView_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ProductDataGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DemandDataGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView ProductDataGrid;
        private System.Windows.Forms.DataGridView DemandDataGrid;
        private System.Windows.Forms.ComboBox CategoryComboBox;
        private System.Windows.Forms.Label CategoryLabel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox SearchNameText;
        private System.Windows.Forms.Button SearchButton;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox SetQuantityText;
        private System.Windows.Forms.TextBox ProductIdText;
        private System.Windows.Forms.TextBox NameText;
        private System.Windows.Forms.Button DemandButton;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox NewProductIdText;
        private System.Windows.Forms.TextBox NewNameText;
        private System.Windows.Forms.ComboBox NewCatagoryComboBox;
        private System.Windows.Forms.TextBox NewSetQuantityText;
        private System.Windows.Forms.Button NewDemandButton;
        private System.Windows.Forms.Button ResetButton;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Button BackButton;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox PriceText;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.ComboBox DemandCategoryComboBox;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox SearchDemandText;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.TextBox IdText;
        private System.Windows.Forms.TextBox NText;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.TextBox UpdatedQuantityText;
        private System.Windows.Forms.Button UpdateButton;
        private System.Windows.Forms.Button SearchButton2;
        private System.Windows.Forms.Label label20;
    }
}