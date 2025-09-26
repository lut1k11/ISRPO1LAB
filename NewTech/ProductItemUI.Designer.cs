namespace NewTech
{
    partial class ProductItemUI
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            PartnerName = new Label();
            Price = new Label();
            Address = new Label();
            PhoneNumber = new Label();
            Rating = new Label();
            TypeOfProduction = new RichTextBox();
            PartnerId = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // PartnerName
            // 
            PartnerName.AutoSize = true;
            PartnerName.Font = new Font("Bahnschrift Light SemiCondensed", 9F);
            PartnerName.ForeColor = Color.FromArgb(12, 72, 130);
            PartnerName.Location = new Point(351, 36);
            PartnerName.Name = "PartnerName";
            PartnerName.Size = new Size(130, 14);
            PartnerName.TabIndex = 1;
            PartnerName.Text = "Наименование партнера";
            // 
            // Price
            // 
            Price.AutoSize = true;
            Price.Font = new Font("Bahnschrift Light SemiCondensed", 9F);
            Price.ForeColor = Color.FromArgb(12, 72, 130);
            Price.Location = new Point(623, 36);
            Price.Name = "Price";
            Price.Size = new Size(58, 14);
            Price.TabIndex = 2;
            Price.Text = "Стоимость";
            // 
            // Address
            // 
            Address.AutoSize = true;
            Address.Font = new Font("Bahnschrift Light SemiCondensed", 9F);
            Address.ForeColor = Color.FromArgb(12, 72, 130);
            Address.Location = new Point(31, 80);
            Address.Name = "Address";
            Address.Size = new Size(106, 14);
            Address.TabIndex = 3;
            Address.Text = "Юридический адрес";
            // 
            // PhoneNumber
            // 
            PhoneNumber.AutoSize = true;
            PhoneNumber.Font = new Font("Bahnschrift Light SemiCondensed", 9F);
            PhoneNumber.ForeColor = Color.FromArgb(12, 72, 130);
            PhoneNumber.Location = new Point(31, 105);
            PhoneNumber.Name = "PhoneNumber";
            PhoneNumber.Size = new Size(92, 14);
            PhoneNumber.TabIndex = 4;
            PhoneNumber.Text = "+7 223 322 22  32";
            // 
            // Rating
            // 
            Rating.AutoSize = true;
            Rating.Font = new Font("Bahnschrift Light SemiCondensed", 9F);
            Rating.ForeColor = Color.FromArgb(12, 72, 130);
            Rating.Location = new Point(31, 130);
            Rating.Name = "Rating";
            Rating.Size = new Size(60, 14);
            Rating.TabIndex = 5;
            Rating.Text = "Рейтинг: 10";
            // 
            // TypeOfProduction
            // 
            TypeOfProduction.Font = new Font("Bahnschrift Light SemiCondensed", 9F);
            TypeOfProduction.ForeColor = Color.FromArgb(12, 72, 130);
            TypeOfProduction.Location = new Point(31, 23);
            TypeOfProduction.Name = "TypeOfProduction";
            TypeOfProduction.Size = new Size(314, 42);
            TypeOfProduction.TabIndex = 6;
            TypeOfProduction.Text = "";
            // 
            // PartnerId
            // 
            PartnerId.AutoSize = true;
            PartnerId.Font = new Font("Bahnschrift Light SemiCondensed", 9F);
            PartnerId.ForeColor = Color.FromArgb(12, 72, 130);
            PartnerId.Location = new Point(375, 51);
            PartnerId.Name = "PartnerId";
            PartnerId.Size = new Size(16, 14);
            PartnerId.TabIndex = 7;
            PartnerId.Text = "id";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Bahnschrift Light SemiCondensed", 9F);
            label1.ForeColor = Color.FromArgb(12, 72, 130);
            label1.Location = new Point(351, 51);
            label1.Name = "label1";
            label1.Size = new Size(18, 14);
            label1.TabIndex = 8;
            label1.Text = "id:";
            // 
            // ProductItemUI
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(label1);
            Controls.Add(PartnerId);
            Controls.Add(TypeOfProduction);
            Controls.Add(Rating);
            Controls.Add(PhoneNumber);
            Controls.Add(Address);
            Controls.Add(Price);
            Controls.Add(PartnerName);
            Name = "ProductItemUI";
            Size = new Size(800, 185);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        public Label PartnerName;
        public Label Price;
        public Label Address;
        public Label PhoneNumber;
        public Label Rating;
        public RichTextBox TypeOfProduction;
        public Label PartnerId;
        public Label label1;
    }
}
