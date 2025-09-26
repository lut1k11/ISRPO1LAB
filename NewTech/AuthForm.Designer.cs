namespace NewTech
{
    partial class AuthForm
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
            LoginField = new TextBox();
            PasswordField = new TextBox();
            LoginButton = new Button();
            ErrorLable = new Label();
            hideOrShowPasswordCheckBox = new CheckBox();
            CaptchaPanel = new Panel();
            captchaPictureBox = new PictureBox();
            ReGenerateCaptchaButton = new Button();
            CaptchaTextBox = new TextBox();
            SendButton = new Button();
            TimeLeftLabel = new Label();
            LoginGuestButton = new Button();
            CaptchaPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)captchaPictureBox).BeginInit();
            SuspendLayout();
            // 
            // LoginField
            // 
            LoginField.Location = new Point(103, 69);
            LoginField.Name = "LoginField";
            LoginField.PlaceholderText = "Логин";
            LoginField.Size = new Size(173, 23);
            LoginField.TabIndex = 0;
            // 
            // PasswordField
            // 
            PasswordField.Location = new Point(103, 98);
            PasswordField.Name = "PasswordField";
            PasswordField.PasswordChar = '*';
            PasswordField.PlaceholderText = "Пароль";
            PasswordField.Size = new Size(173, 23);
            PasswordField.TabIndex = 1;
            // 
            // LoginButton
            // 
            LoginButton.Font = new Font("Bahnschrift Light SemiCondensed", 14.25F);
            LoginButton.Location = new Point(103, 156);
            LoginButton.Name = "LoginButton";
            LoginButton.Size = new Size(173, 35);
            LoginButton.TabIndex = 2;
            LoginButton.Text = "Войти";
            LoginButton.UseVisualStyleBackColor = true;
            // 
            // ErrorLable
            // 
            ErrorLable.Font = new Font("Bahnschrift Light SemiCondensed", 11F);
            ErrorLable.Location = new Point(91, 144);
            ErrorLable.Name = "ErrorLable";
            ErrorLable.Size = new Size(197, 20);
            ErrorLable.TabIndex = 3;
            // 
            // hideOrShowPasswordCheckBox
            // 
            hideOrShowPasswordCheckBox.AutoSize = true;
            hideOrShowPasswordCheckBox.Checked = true;
            hideOrShowPasswordCheckBox.CheckState = CheckState.Checked;
            hideOrShowPasswordCheckBox.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            hideOrShowPasswordCheckBox.Location = new Point(282, 98);
            hideOrShowPasswordCheckBox.Name = "hideOrShowPasswordCheckBox";
            hideOrShowPasswordCheckBox.Size = new Size(52, 29);
            hideOrShowPasswordCheckBox.TabIndex = 4;
            hideOrShowPasswordCheckBox.Text = "👁";
            hideOrShowPasswordCheckBox.UseVisualStyleBackColor = true;
            hideOrShowPasswordCheckBox.CheckedChanged += HideOrShowPassword;
            // 
            // CaptchaPanel
            // 
            CaptchaPanel.BackColor = Color.FromArgb(187, 220, 250);
            CaptchaPanel.Controls.Add(captchaPictureBox);
            CaptchaPanel.Controls.Add(ReGenerateCaptchaButton);
            CaptchaPanel.Controls.Add(CaptchaTextBox);
            CaptchaPanel.Controls.Add(SendButton);
            CaptchaPanel.Controls.Add(ErrorLable);
            CaptchaPanel.Location = new Point(12, 12);
            CaptchaPanel.Name = "CaptchaPanel";
            CaptchaPanel.Size = new Size(384, 217);
            CaptchaPanel.TabIndex = 5;
            // 
            // captchaPictureBox
            // 
            captchaPictureBox.Location = new Point(91, 21);
            captchaPictureBox.Name = "captchaPictureBox";
            captchaPictureBox.Size = new Size(197, 88);
            captchaPictureBox.TabIndex = 0;
            captchaPictureBox.TabStop = false;
            // 
            // ReGenerateCaptchaButton
            // 
            ReGenerateCaptchaButton.Font = new Font("Bahnschrift Light SemiCondensed", 14.25F);
            ReGenerateCaptchaButton.ForeColor = Color.FromArgb(12, 72, 130);
            ReGenerateCaptchaButton.Location = new Point(239, 167);
            ReGenerateCaptchaButton.Name = "ReGenerateCaptchaButton";
            ReGenerateCaptchaButton.Size = new Size(49, 33);
            ReGenerateCaptchaButton.TabIndex = 4;
            ReGenerateCaptchaButton.Text = "🔁";
            ReGenerateCaptchaButton.UseVisualStyleBackColor = true;
            ReGenerateCaptchaButton.Click += ReGenerateCaptchaButton_Click;
            // 
            // CaptchaTextBox
            // 
            CaptchaTextBox.Font = new Font("Bahnschrift Light SemiCondensed", 9F);
            CaptchaTextBox.Location = new Point(91, 115);
            CaptchaTextBox.Name = "CaptchaTextBox";
            CaptchaTextBox.Size = new Size(197, 22);
            CaptchaTextBox.TabIndex = 2;
            // 
            // SendButton
            // 
            SendButton.Font = new Font("Bahnschrift Light SemiCondensed", 14.25F);
            SendButton.ForeColor = Color.FromArgb(12, 72, 130);
            SendButton.Location = new Point(91, 167);
            SendButton.Name = "SendButton";
            SendButton.Size = new Size(134, 33);
            SendButton.TabIndex = 1;
            SendButton.Text = "Отправить";
            SendButton.UseVisualStyleBackColor = true;
            SendButton.Click += SendButtonClick;
            // 
            // TimeLeftLabel
            // 
            TimeLeftLabel.Font = new Font("Bahnschrift Light SemiCondensed", 11F);
            TimeLeftLabel.Location = new Point(103, 130);
            TimeLeftLabel.Name = "TimeLeftLabel";
            TimeLeftLabel.Size = new Size(173, 23);
            TimeLeftLabel.TabIndex = 5;
            // 
            // LoginGuestButton
            // 
            LoginGuestButton.Font = new Font("Bahnschrift Light SemiCondensed", 9F);
            LoginGuestButton.Location = new Point(103, 197);
            LoginGuestButton.Name = "LoginGuestButton";
            LoginGuestButton.Size = new Size(173, 23);
            LoginGuestButton.TabIndex = 5;
            LoginGuestButton.Text = "Продолжить без входа";
            LoginGuestButton.UseVisualStyleBackColor = true;
            LoginGuestButton.Click += LoginGuestButtonClick;
            // 
            // AuthForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(408, 241);
            Controls.Add(CaptchaPanel);
            Controls.Add(TimeLeftLabel);
            Controls.Add(hideOrShowPasswordCheckBox);
            Controls.Add(LoginButton);
            Controls.Add(PasswordField);
            Controls.Add(LoginField);
            Controls.Add(LoginGuestButton);
            Name = "AuthForm";
            Text = "Вход";
            CaptchaPanel.ResumeLayout(false);
            CaptchaPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)captchaPictureBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        public TextBox LoginField;
        public TextBox PasswordField;
        public Button LoginButton;
        private Label ErrorLable;
        private CheckBox hideOrShowPasswordCheckBox;
        private Panel CaptchaPanel;
        private TextBox CaptchaTextBox;
        private Button SendButton;
        private PictureBox captchaPictureBox;
        private Button ReGenerateCaptchaButton;
        private Label TimeLeftLabel;
        private Button LoginGuestButton;
    }
}