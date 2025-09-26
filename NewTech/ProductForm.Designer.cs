namespace NewTech
{
    partial class ProductForm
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
            IdField = new TextBox();
            ProductNameField = new TextBox();
            ArtField = new TextBox();
            MinPriceForPartnerField = new TextBox();
            InStockField = new TextBox();
            ActionButton = new Button();
            ProductTypeIdField = new ComboBox();
            label1 = new Label();
            label6 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            SuspendLayout();
            // 
            // IdField
            // 
            IdField.BackColor = Color.White;
            IdField.Location = new Point(60, 38);
            IdField.Name = "IdField";
            IdField.PlaceholderText = "id";
            IdField.Size = new Size(188, 23);
            IdField.TabIndex = 0;
            // 
            // ProductNameField
            // 
            ProductNameField.Location = new Point(60, 129);
            ProductNameField.Name = "ProductNameField";
            ProductNameField.PlaceholderText = "product_name";
            ProductNameField.Size = new Size(188, 23);
            ProductNameField.TabIndex = 9;
            // 
            // ArtField
            // 
            ArtField.Location = new Point(60, 176);
            ArtField.Name = "ArtField";
            ArtField.PlaceholderText = "art";
            ArtField.Size = new Size(188, 23);
            ArtField.TabIndex = 11;
            // 
            // MinPriceForPartnerField
            // 
            MinPriceForPartnerField.Location = new Point(60, 228);
            MinPriceForPartnerField.Name = "MinPriceForPartnerField";
            MinPriceForPartnerField.PlaceholderText = "min_price_for_partner";
            MinPriceForPartnerField.Size = new Size(188, 23);
            MinPriceForPartnerField.TabIndex = 13;
            // 
            // InStockField
            // 
            InStockField.Location = new Point(60, 286);
            InStockField.Name = "InStockField";
            InStockField.PlaceholderText = "in_stock";
            InStockField.Size = new Size(188, 23);
            InStockField.TabIndex = 15;
            // 
            // ActionButton
            // 
            ActionButton.Location = new Point(60, 328);
            ActionButton.Name = "ActionButton";
            ActionButton.Size = new Size(188, 23);
            ActionButton.TabIndex = 17;
            ActionButton.Text = "Действие";
            ActionButton.UseVisualStyleBackColor = true;
            ActionButton.Click += ActionButtonClick;
            // 
            // ProductTypeIdField
            // 
            ProductTypeIdField.DropDownStyle = ComboBoxStyle.DropDownList;
            ProductTypeIdField.FormattingEnabled = true;
            ProductTypeIdField.Location = new Point(60, 82);
            ProductTypeIdField.Name = "ProductTypeIdField";
            ProductTypeIdField.Size = new Size(188, 23);
            ProductTypeIdField.TabIndex = 18;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Bahnschrift Light SemiCondensed", 9F);
            label1.Location = new Point(60, 64);
            label1.Name = "label1";
            label1.Size = new Size(84, 14);
            label1.TabIndex = 19;
            label1.Text = "product_type_id";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Bahnschrift Light SemiCondensed", 9F);
            label6.Location = new Point(60, 20);
            label6.Name = "label6";
            label6.Size = new Size(88, 14);
            label6.TabIndex = 20;
            label6.Text = "material_type_id";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Bahnschrift Light SemiCondensed", 9F);
            label2.Location = new Point(60, 112);
            label2.Name = "label2";
            label2.Size = new Size(76, 14);
            label2.TabIndex = 21;
            label2.Text = "product_name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Bahnschrift Light SemiCondensed", 9F);
            label3.Location = new Point(60, 159);
            label3.Name = "label3";
            label3.Size = new Size(21, 14);
            label3.TabIndex = 22;
            label3.Text = "art";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Bahnschrift Light SemiCondensed", 9F);
            label4.Location = new Point(60, 211);
            label4.Name = "label4";
            label4.Size = new Size(113, 14);
            label4.TabIndex = 23;
            label4.Text = "min_price_for_partner";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Bahnschrift Light SemiCondensed", 9F);
            label5.Location = new Point(60, 269);
            label5.Name = "label5";
            label5.Size = new Size(47, 14);
            label5.TabIndex = 24;
            label5.Text = "in_stock";
            // 
            // ProductForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(313, 372);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label6);
            Controls.Add(label1);
            Controls.Add(ProductTypeIdField);
            Controls.Add(ActionButton);
            Controls.Add(InStockField);
            Controls.Add(MinPriceForPartnerField);
            Controls.Add(ArtField);
            Controls.Add(ProductNameField);
            Controls.Add(IdField);
            Name = "ProductForm";
            Text = "ProductForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox IdField;
        private TextBox ProductNameField;
        private TextBox ArtField;
        private TextBox MinPriceForPartnerField;
        private TextBox InStockField;
        private Button ActionButton;
        private ComboBox ProductTypeIdField;
        private Label label1;
        private Label label6;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
    }
}