using Microsoft.Data.SqlClient;
using Newtonsoft.Json.Linq;
using System.Diagnostics;
using NewTech;

namespace NewTech.BD
{
    internal class DataBase
    {
        internal static class Connection
        {
            public static string? ConnectionString;
            public static string jsonPath = @"..\..\..\BD\data.json";

            // H:\УП 15.09.25\4-6l\NewTech\NewTech\BD\data.json
            // C:\Users\Sloww\Desktop\NewTech\NewTech\BD\data.json
            // ..\..\..\BD\data.json

            public static async Task UseConnection(Func<SqlConnection, Task> func)
            {
                if (ConnectionString == null)
                {
                    string jsonString = File.ReadAllText(jsonPath);

                    JObject obj = JObject.Parse(jsonString);

                    ConnectionString = (string)obj["ConnectionString"];

                    if (ConnectionString == null)
                    {
                        throw new NullReferenceException("ConnectionString is NULL");
                    }

                    Debug.WriteLine(ConnectionString);
                }

                SqlConnection sqlConnection = new(ConnectionString);
                
                if (sqlConnection.State != System.Data.ConnectionState.Open)
                     await TryOpenConnection(sqlConnection);

                await func(sqlConnection);

                await sqlConnection.CloseAsync();
            }

            private static async Task TryOpenConnection(SqlConnection sqlConnection)
            {
                try
                {
                    await sqlConnection.OpenAsync();
                }
                catch (Exception ex)
                {
                    var d = MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);

                    if (d == DialogResult.Retry)
                    {
                        await TryOpenConnection(sqlConnection);
                    }
                    else if (d == DialogResult.Cancel)
                    {
                        Application.Exit();
                    }
                }
            }
        }
    }
}
