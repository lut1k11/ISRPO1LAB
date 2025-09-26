using Microsoft.Data.SqlClient;
using NewTech.BD;
using NewTech.TableEntity;
using System.Diagnostics;
using System.Threading.Tasks;

namespace NewTech.AuthEvents
{
    public class Auth
    {
        public Auth(AuthForm form)
        {
            this.form = form;
        }

        public async void Login(object? s, EventArgs e)
        {
            await DataBase.Connection.UseConnection(async (c) => {

                var cmd = new SqlCommand("SELECT * FROM users WHERE login = @login and password = @password", c);
                cmd.Parameters.AddWithValue("@login", form.LoginField.Text);
                cmd.Parameters.AddWithValue("@password", form.PasswordField.Text);

                Debug.WriteLine(c.State);

                User user = new();

                using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        user.Id = reader.GetInt32(0);
                        user.RoleId = reader.GetInt32(1);
                        user.Fio = reader.GetString(2);
                        user.Login = reader.GetString(3);
                        user.Password = reader.GetString(4);
                    }
                    else
                    {
                        user.Error = "Логин или пароль не верны";
                    }
                }

                CurrentUser = user;

                var timeQCmd = new SqlCommand("SELECT GETDATE()", c);

                var addRowInHistory = $"INSERT INTO login_history (user_id, time, login_status) VALUES (@user_id, @time, @login_status)";
                var addRowInHistoryCmd = new SqlCommand(addRowInHistory, c);

                addRowInHistoryCmd.Parameters.AddWithValue("@user_id", user.Id);
                addRowInHistoryCmd.Parameters.AddWithValue("@time", await timeQCmd.ExecuteScalarAsync());
                addRowInHistoryCmd.Parameters.AddWithValue("@login_status", !user.HasError);

                await addRowInHistoryCmd.ExecuteNonQueryAsync();

                Debug.WriteLine(CurrentUser.Fio);

                cmd.Dispose();
                timeQCmd.Dispose();
                addRowInHistoryCmd.Dispose();
            });
        }

        private AuthForm form;

        public Action<User> OnCurrentUserChange;

        public User CurrentUser
        {
            get
            {
                return currentUser;
            }

            set
            {
                currentUser = value;

                OnCurrentUserChange?.Invoke(value);
            }
        }
        private User currentUser;
    }
}
