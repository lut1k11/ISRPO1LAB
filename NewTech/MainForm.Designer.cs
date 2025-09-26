namespace NewTech
{
    public partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            InfoLabel = new Label();
            TabControl = new TabControl();
            UsersManagePage = new TabPage();
            RequestPage = new TabPage();
            label3 = new Label();
            SortByPartnerComboBox = new ComboBox();
            RequestsPanel = new FlowLayoutPanel();
            LoginHistoryPage = new TabPage();
            LoginDontFound = new Label();
            label1 = new Label();
            SearchLoginField = new TextBox();
            SystemLoginTable = new DataGridView();
            ProductsPage = new TabPage();
            DeleteProduct = new Button();
            EditProduct = new Button();
            AddProduct = new Button();
            ProductDontFound = new Label();
            label2 = new Label();
            SearchProductField = new TextBox();
            ProductsTable = new DataGridView();
            CalculatorPage = new TabPage();
            MaterialReqared = new Label();
            label4 = new Label();
            CalculateButton = new Button();
            HeightField = new TextBox();
            WeightField = new TextBox();
            CountOfProductInStockField = new TextBox();
            CountOfProductField = new TextBox();
            MaterialIdField = new TextBox();
            ProductIdField = new TextBox();
            LoginButton = new Button();
            GoBackward = new Button();
            GoForward = new Button();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            TabControl.SuspendLayout();
            RequestPage.SuspendLayout();
            LoginHistoryPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)SystemLoginTable).BeginInit();
            ProductsPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ProductsTable).BeginInit();
            CalculatorPage.SuspendLayout();
            SuspendLayout();
            // 
            // InfoLabel
            // 
            InfoLabel.AutoSize = true;
            InfoLabel.Font = new Font("Bahnschrift Light SemiCondensed", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            InfoLabel.Location = new Point(324, 9);
            InfoLabel.Name = "InfoLabel";
            InfoLabel.Size = new Size(50, 23);
            InfoLabel.TabIndex = 0;
            InfoLabel.Text = "Гость";
            // 
            // TabControl
            // 
            TabControl.Controls.Add(UsersManagePage);
            TabControl.Controls.Add(RequestPage);
            TabControl.Controls.Add(LoginHistoryPage);
            TabControl.Controls.Add(ProductsPage);
            TabControl.Controls.Add(CalculatorPage);
            TabControl.Font = new Font("Bahnschrift Light SemiCondensed", 9F);
            TabControl.Location = new Point(12, 75);
            TabControl.Name = "TabControl";
            TabControl.SelectedIndex = 0;
            TabControl.Size = new Size(776, 363);
            TabControl.TabIndex = 0;
            TabControl.SelectedIndexChanged += TabControlSelectedIndexChanged;
            // 
            // UsersManagePage
            // 
            UsersManagePage.BackColor = Color.FromArgb(187, 220, 250);
            UsersManagePage.ForeColor = Color.FromArgb(12, 72, 130);
            UsersManagePage.Location = new Point(4, 23);
            UsersManagePage.Name = "UsersManagePage";
            UsersManagePage.Padding = new Padding(3);
            UsersManagePage.Size = new Size(768, 336);
            UsersManagePage.TabIndex = 0;
            UsersManagePage.Text = "Управление пользователями";
            // 
            // RequestPage
            // 
            RequestPage.BackColor = Color.FromArgb(187, 220, 250);
            RequestPage.Controls.Add(label3);
            RequestPage.Controls.Add(SortByPartnerComboBox);
            RequestPage.Controls.Add(RequestsPanel);
            RequestPage.ForeColor = Color.FromArgb(12, 72, 130);
            RequestPage.Location = new Point(4, 23);
            RequestPage.Name = "RequestPage";
            RequestPage.Padding = new Padding(3);
            RequestPage.Size = new Size(768, 336);
            RequestPage.TabIndex = 1;
            RequestPage.Text = "Заявки";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(16, 311);
            label3.Name = "label3";
            label3.Size = new Size(160, 14);
            label3.TabIndex = 1;
            label3.Text = "Сортировать по id поставщика";
            // 
            // SortByPartnerComboBox
            // 
            SortByPartnerComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            SortByPartnerComboBox.FormattingEnabled = true;
            SortByPartnerComboBox.Items.AddRange(new object[] { "По убыванию", "По возрастанию", "Все поставщики" });
            SortByPartnerComboBox.Location = new Point(182, 308);
            SortByPartnerComboBox.Name = "SortByPartnerComboBox";
            SortByPartnerComboBox.Size = new Size(121, 22);
            SortByPartnerComboBox.TabIndex = 0;
            SortByPartnerComboBox.SelectedIndexChanged += SortByPartnerComboBoxSelectedIndexChanged;
            // 
            // RequestsPanel
            // 
            RequestsPanel.AutoScroll = true;
            RequestsPanel.Location = new Point(0, 0);
            RequestsPanel.Name = "RequestsPanel";
            RequestsPanel.Size = new Size(768, 289);
            RequestsPanel.TabIndex = 0;
            // 
            // LoginHistoryPage
            // 
            LoginHistoryPage.BackColor = Color.FromArgb(187, 220, 250);
            LoginHistoryPage.Controls.Add(LoginDontFound);
            LoginHistoryPage.Controls.Add(label1);
            LoginHistoryPage.Controls.Add(SearchLoginField);
            LoginHistoryPage.Controls.Add(SystemLoginTable);
            LoginHistoryPage.Location = new Point(4, 23);
            LoginHistoryPage.Name = "LoginHistoryPage";
            LoginHistoryPage.Size = new Size(768, 336);
            LoginHistoryPage.TabIndex = 2;
            LoginHistoryPage.Text = "Входы в систему";
            // 
            // LoginDontFound
            // 
            LoginDontFound.AutoSize = true;
            LoginDontFound.BackColor = SystemColors.ControlDark;
            LoginDontFound.Font = new Font("Bahnschrift Light SemiCondensed", 14.25F);
            LoginDontFound.Location = new Point(296, 124);
            LoginDontFound.Name = "LoginDontFound";
            LoginDontFound.Size = new Size(152, 23);
            LoginDontFound.TabIndex = 3;
            LoginDontFound.Text = "Ничего не найдено";
            LoginDontFound.Visible = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 297);
            label1.Name = "label1";
            label1.Size = new Size(21, 14);
            label1.TabIndex = 2;
            label1.Text = "🔍";
            // 
            // SearchLoginField
            // 
            SearchLoginField.Location = new Point(55, 294);
            SearchLoginField.Name = "SearchLoginField";
            SearchLoginField.PlaceholderText = "Логин";
            SearchLoginField.Size = new Size(336, 22);
            SearchLoginField.TabIndex = 1;
            SearchLoginField.TextChanged += LoginSearchTextBoxTextChanged;
            // 
            // SystemLoginTable
            // 
            SystemLoginTable.AllowUserToAddRows = false;
            SystemLoginTable.AllowUserToDeleteRows = false;
            SystemLoginTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            SystemLoginTable.Location = new Point(3, 3);
            SystemLoginTable.Name = "SystemLoginTable";
            SystemLoginTable.ReadOnly = true;
            SystemLoginTable.Size = new Size(762, 275);
            SystemLoginTable.TabIndex = 0;
            // 
            // ProductsPage
            // 
            ProductsPage.BackColor = Color.FromArgb(187, 220, 250);
            ProductsPage.Controls.Add(DeleteProduct);
            ProductsPage.Controls.Add(EditProduct);
            ProductsPage.Controls.Add(AddProduct);
            ProductsPage.Controls.Add(ProductDontFound);
            ProductsPage.Controls.Add(label2);
            ProductsPage.Controls.Add(SearchProductField);
            ProductsPage.Controls.Add(ProductsTable);
            ProductsPage.Location = new Point(4, 23);
            ProductsPage.Name = "ProductsPage";
            ProductsPage.Size = new Size(768, 336);
            ProductsPage.TabIndex = 3;
            ProductsPage.Text = "Продукция";
            // 
            // DeleteProduct
            // 
            DeleteProduct.Location = new Point(628, 284);
            DeleteProduct.Name = "DeleteProduct";
            DeleteProduct.Size = new Size(137, 40);
            DeleteProduct.TabIndex = 8;
            DeleteProduct.Text = "Удалить выбранный";
            DeleteProduct.UseVisualStyleBackColor = true;
            DeleteProduct.Click += DeleteProductClick;
            // 
            // EditProduct
            // 
            EditProduct.Location = new Point(478, 284);
            EditProduct.Name = "EditProduct";
            EditProduct.Size = new Size(144, 40);
            EditProduct.TabIndex = 7;
            EditProduct.Text = "Редактировать выбранный";
            EditProduct.UseVisualStyleBackColor = true;
            EditProduct.Click += EditProductClick;
            // 
            // AddProduct
            // 
            AddProduct.Location = new Point(397, 284);
            AddProduct.Name = "AddProduct";
            AddProduct.Size = new Size(75, 40);
            AddProduct.TabIndex = 6;
            AddProduct.Text = "Добавить";
            AddProduct.UseVisualStyleBackColor = true;
            AddProduct.Click += AddProductClick;
            // 
            // ProductDontFound
            // 
            ProductDontFound.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ProductDontFound.AutoSize = true;
            ProductDontFound.BackColor = SystemColors.ControlDark;
            ProductDontFound.Font = new Font("Bahnschrift Light SemiCondensed", 14.25F);
            ProductDontFound.Location = new Point(294, 126);
            ProductDontFound.Name = "ProductDontFound";
            ProductDontFound.Size = new Size(152, 23);
            ProductDontFound.TabIndex = 5;
            ProductDontFound.Text = "Ничего не найдено";
            ProductDontFound.TextAlign = ContentAlignment.MiddleCenter;
            ProductDontFound.Visible = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 297);
            label2.Name = "label2";
            label2.Size = new Size(21, 14);
            label2.TabIndex = 4;
            label2.Text = "🔍";
            // 
            // SearchProductField
            // 
            SearchProductField.Location = new Point(55, 294);
            SearchProductField.Name = "SearchProductField";
            SearchProductField.PlaceholderText = "Продукт";
            SearchProductField.Size = new Size(336, 22);
            SearchProductField.TabIndex = 3;
            SearchProductField.TextChanged += SearchProductFieldTextChanged;
            // 
            // ProductsTable
            // 
            ProductsTable.AllowUserToAddRows = false;
            ProductsTable.AllowUserToDeleteRows = false;
            ProductsTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            ProductsTable.Location = new Point(3, 3);
            ProductsTable.Name = "ProductsTable";
            ProductsTable.ReadOnly = true;
            ProductsTable.Size = new Size(762, 275);
            ProductsTable.TabIndex = 0;
            // 
            // CalculatorPage
            // 
            CalculatorPage.BackColor = Color.FromArgb(187, 220, 250);
            CalculatorPage.Controls.Add(label10);
            CalculatorPage.Controls.Add(label9);
            CalculatorPage.Controls.Add(label8);
            CalculatorPage.Controls.Add(label7);
            CalculatorPage.Controls.Add(label6);
            CalculatorPage.Controls.Add(label5);
            CalculatorPage.Controls.Add(MaterialReqared);
            CalculatorPage.Controls.Add(label4);
            CalculatorPage.Controls.Add(CalculateButton);
            CalculatorPage.Controls.Add(HeightField);
            CalculatorPage.Controls.Add(WeightField);
            CalculatorPage.Controls.Add(CountOfProductInStockField);
            CalculatorPage.Controls.Add(CountOfProductField);
            CalculatorPage.Controls.Add(MaterialIdField);
            CalculatorPage.Controls.Add(ProductIdField);
            CalculatorPage.Location = new Point(4, 23);
            CalculatorPage.Name = "CalculatorPage";
            CalculatorPage.Size = new Size(768, 336);
            CalculatorPage.TabIndex = 4;
            CalculatorPage.Text = "Калькулятор";
            // 
            // MaterialReqared
            // 
            MaterialReqared.AutoSize = true;
            MaterialReqared.Font = new Font("Bahnschrift Light SemiCondensed", 14.25F);
            MaterialReqared.Location = new Point(578, 164);
            MaterialReqared.Name = "MaterialReqared";
            MaterialReqared.Size = new Size(19, 23);
            MaterialReqared.TabIndex = 8;
            MaterialReqared.Text = "0";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Bahnschrift Light SemiCondensed", 14.25F);
            label4.Location = new Point(381, 164);
            label4.Name = "label4";
            label4.Size = new Size(201, 23);
            label4.TabIndex = 7;
            label4.Text = "Материалов потребуется:";
            // 
            // CalculateButton
            // 
            CalculateButton.Location = new Point(141, 288);
            CalculateButton.Name = "CalculateButton";
            CalculateButton.Size = new Size(165, 23);
            CalculateButton.TabIndex = 6;
            CalculateButton.Text = "Посчитать";
            CalculateButton.UseVisualStyleBackColor = true;
            CalculateButton.Click += CalculateButtonClick;
            // 
            // HeightField
            // 
            HeightField.Location = new Point(225, 260);
            HeightField.Name = "HeightField";
            HeightField.PlaceholderText = "height";
            HeightField.Size = new Size(81, 22);
            HeightField.TabIndex = 5;
            // 
            // WeightField
            // 
            WeightField.Location = new Point(141, 260);
            WeightField.Name = "WeightField";
            WeightField.PlaceholderText = "weight";
            WeightField.Size = new Size(81, 22);
            WeightField.TabIndex = 4;
            // 
            // CountOfProductInStockField
            // 
            CountOfProductInStockField.Location = new Point(141, 211);
            CountOfProductInStockField.Name = "CountOfProductInStockField";
            CountOfProductInStockField.PlaceholderText = "count_in_stock";
            CountOfProductInStockField.Size = new Size(165, 22);
            CountOfProductInStockField.TabIndex = 3;
            // 
            // CountOfProductField
            // 
            CountOfProductField.Location = new Point(141, 164);
            CountOfProductField.Name = "CountOfProductField";
            CountOfProductField.PlaceholderText = "count_of_product";
            CountOfProductField.Size = new Size(165, 22);
            CountOfProductField.TabIndex = 2;
            // 
            // MaterialIdField
            // 
            MaterialIdField.Location = new Point(141, 112);
            MaterialIdField.Name = "MaterialIdField";
            MaterialIdField.PlaceholderText = "material_type_id";
            MaterialIdField.Size = new Size(165, 22);
            MaterialIdField.TabIndex = 1;
            // 
            // ProductIdField
            // 
            ProductIdField.Location = new Point(141, 63);
            ProductIdField.Name = "ProductIdField";
            ProductIdField.PlaceholderText = "product_id";
            ProductIdField.Size = new Size(165, 22);
            ProductIdField.TabIndex = 0;
            // 
            // LoginButton
            // 
            LoginButton.Font = new Font("Bahnschrift Light SemiCondensed", 14.25F);
            LoginButton.ForeColor = Color.FromArgb(12, 72, 130);
            LoginButton.Location = new Point(16, 9);
            LoginButton.Name = "LoginButton";
            LoginButton.Size = new Size(75, 33);
            LoginButton.TabIndex = 2;
            LoginButton.Text = "Войти";
            LoginButton.UseVisualStyleBackColor = true;
            LoginButton.Click += Login;
            // 
            // GoBackward
            // 
            GoBackward.Location = new Point(15, 48);
            GoBackward.Name = "GoBackward";
            GoBackward.Size = new Size(35, 23);
            GoBackward.TabIndex = 3;
            GoBackward.Text = "<";
            GoBackward.UseVisualStyleBackColor = true;
            GoBackward.Click += GoBackwardClick;
            // 
            // GoForward
            // 
            GoForward.Location = new Point(56, 48);
            GoForward.Name = "GoForward";
            GoForward.Size = new Size(35, 23);
            GoForward.TabIndex = 4;
            GoForward.Text = ">";
            GoForward.UseVisualStyleBackColor = true;
            GoForward.Click += GoForwardClick;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(141, 46);
            label5.Name = "label5";
            label5.Size = new Size(58, 14);
            label5.TabIndex = 9;
            label5.Text = "product_id";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(141, 95);
            label6.Name = "label6";
            label6.Size = new Size(88, 14);
            label6.TabIndex = 10;
            label6.Text = "material_type_id";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(141, 147);
            label7.Name = "label7";
            label7.Size = new Size(90, 14);
            label7.TabIndex = 11;
            label7.Text = "count_of_product";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(141, 194);
            label8.Name = "label8";
            label8.Size = new Size(79, 14);
            label8.TabIndex = 12;
            label8.Text = "count_in_stock";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(141, 243);
            label9.Name = "label9";
            label9.Size = new Size(40, 14);
            label9.TabIndex = 13;
            label9.Text = "weight";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(225, 243);
            label10.Name = "label10";
            label10.Size = new Size(38, 14);
            label10.TabIndex = 14;
            label10.Text = "height";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(GoForward);
            Controls.Add(GoBackward);
            Controls.Add(LoginButton);
            Controls.Add(TabControl);
            Controls.Add(InfoLabel);
            Name = "MainForm";
            Text = "Новые Технологии";
            TabControl.ResumeLayout(false);
            RequestPage.ResumeLayout(false);
            RequestPage.PerformLayout();
            LoginHistoryPage.ResumeLayout(false);
            LoginHistoryPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)SystemLoginTable).EndInit();
            ProductsPage.ResumeLayout(false);
            ProductsPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ProductsTable).EndInit();
            CalculatorPage.ResumeLayout(false);
            CalculatorPage.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label InfoLabel;
        private TabControl TabControl;
        private TabPage UsersManagePage;
        private TabPage RequestPage;
        private Button LoginButton;
        private TabPage LoginHistoryPage;
        private TextBox SearchLoginField;
        private DataGridView SystemLoginTable;
        private Label label1;
        private FlowLayoutPanel RequestsPanel;
        private TabPage ProductsPage;
        private DataGridView ProductsTable;
        private Label label2;
        private TextBox SearchProductField;
        private Label label3;
        private ComboBox SortByPartnerComboBox;
        private Button GoBackward;
        private Button GoForward;
        private Label LoginDontFound;
        private Label ProductDontFound;
        private Button DeleteProduct;
        private Button EditProduct;
        private Button AddProduct;
        private TabPage CalculatorPage;
        private TextBox ProductIdField;
        private TextBox MaterialIdField;
        private TextBox CountOfProductInStockField;
        private TextBox CountOfProductField;
        private TextBox WeightField;
        private TextBox HeightField;
        private Label MaterialReqared;
        private Label label4;
        private Button CalculateButton;
        private Label label6;
        private Label label5;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
    }
}
