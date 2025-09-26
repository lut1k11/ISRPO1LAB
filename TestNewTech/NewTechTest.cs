using NewTech;
using NewTech.AuthEvents;
using NewTech.CaptchaUtil;
using NewTech.FormsUtil;

namespace TestNewTech
{
    [TestClass]
    public sealed class NewTechTest
    {
        [TestMethod]
        public void AuthCurrentUserIdTest()
        {
            var authForm = (AuthForm)FormsPool.Get(typeof(AuthForm));
            authForm.LoginField.Text = "94d5ous@gmail.com";
            authForm.PasswordField.Text = "uzWC67";

            Auth auth = new(authForm);
            auth.OnCurrentUserChange += (u) =>
            {
                Assert.AreEqual(1, auth.CurrentUser.Id);
            };
            auth.Login(new object(), new EventArgs());
        }

        [TestMethod]
        public void AuthCurrentUserRoleTest()
        {
            var authForm = (AuthForm)FormsPool.Get(typeof(AuthForm));
            authForm.LoginField.Text = "94d5ous@gmail.com";
            authForm.PasswordField.Text = "uzWC67";

            Auth auth = new(authForm);
            auth.OnCurrentUserChange += (u) =>
            {
                Assert.AreEqual(1, auth.CurrentUser.RoleId);
            };
            auth.Login(new object(), new EventArgs());
        }

        [TestMethod]
        public void CaptchaTest()
        {
            Captcha captcha = new();

            captcha.CreateImage(100,100);

            Assert.IsTrue(captcha.Check(captcha.text));
        }

        [TestMethod]
        public async Task GetNeedCountOfMaterialTest()
        {
            var form = (MainForm)FormsPool.Get(typeof(MainForm));

            var answer = await form.GetNeedCountOfMaterial(1, 1, 100, 10, 1, 1);

            Assert.AreEqual(135, answer);
        }

        [TestMethod]
        public async Task GetNeedCountOfMaterialTestReturnMinusOne()
        {
            var form = (MainForm)FormsPool.Get(typeof(MainForm));

            // id - не существует
            var answer = await form.GetNeedCountOfMaterial(10, 1, 100, 10, 1, 1);

            Assert.AreEqual(135, answer);
        }
    }
}
