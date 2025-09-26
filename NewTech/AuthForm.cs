using NewTech.AuthEvents;
using NewTech.CaptchaUtil;
using NewTech.FormsUtil;
using NewTech.TableEntity;
using Timer = System.Windows.Forms.Timer;

namespace NewTech
{
    [PooledForm(typeof(AuthForm))]
    public partial class AuthForm : Form
    {
        public AuthForm()
        {
            InitializeComponent();

            CaptchaPanel.Enabled = false;
            CaptchaPanel.Visible = false;

            Auth auth = new(this);

            LoginButton.Click += auth.Login;

            auth.OnCurrentUserChange += GoToMainForm;
        }

        private void GoToMainForm(User user)
        {
            if (user.HasError)
            {
                countOfFailedAuth++;

                if (countOfFailedAuth == 2)
                {
                    int secondsLeft = 3 * 60;

                    Timer timer = new Timer();
                    timer.Interval = 1000;

                    LoginButton.Enabled = false;

                    timer.Tick += (s, e) =>
                    {
                        secondsLeft--;

                        var sec = (secondsLeft % 60).ToString().Length == 1 ? $"0{secondsLeft}" : secondsLeft.ToString();

                        TimeLeftLabel.Text = $"{secondsLeft / 60}:{sec}";

                        if (secondsLeft <= 0)
                        {
                            timer.Stop();
                            LoginButton.Enabled = true;
                        }
                    };

                    timer.Start();
                }
                else if (countOfFailedAuth == 3)
                {
                    LoginButton.Enabled = false;
                }

                ErrorLable.Text = user.Error;
                captchaPictureBox.Image = captcha.CreateImage(captchaPictureBox.Width, captchaPictureBox.Height);
                CaptchaPanel.Enabled = true;
                CaptchaPanel.Visible = true;
                return;
            }

            MainForm form = (MainForm)FormsPool.Get(typeof(MainForm));
            form.Construct(user);
            form.ShowPool();
            this.ClosePool();
        }

        private void HideOrShowPassword(object sender, EventArgs e)
        {
            PasswordField.PasswordChar = hideOrShowPasswordCheckBox.Checked ? '*' : '\0';
        }

        private void SendButtonClick(object sender, EventArgs e)
        {
            if (captcha.Check(CaptchaTextBox.Text))
            {
                CaptchaPanel.Enabled = false;
                CaptchaPanel.Visible = false;
            }
            else
            {
                ErrorLable.Text = "Капча введена не верно";
            }
        }

        private void ReGenerateCaptchaButton_Click(object sender, EventArgs e)
        {
            captchaPictureBox.Image = captcha.CreateImage(captchaPictureBox.Width, captchaPictureBox.Height);
        }

        private void LoginGuestButtonClick(object sender, EventArgs e)
        {
            GoToMainForm(new User {
                Guest = true
            });
        }

        private Captcha captcha = new();
        private int countOfFailedAuth = 0;
    }
}
