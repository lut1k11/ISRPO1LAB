using Microsoft.Data.SqlClient;
using NewTech.BD;
using NewTech.FormsUtil;
using NewTech.TableEntity;
using System.Data;
using System.Diagnostics;
using System.Threading.Tasks;

namespace NewTech
{
    [PooledForm(typeof(MainForm))]
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        public async void Construct(User user)
        {
            userManagePage = UsersManagePage;
            requestPage = RequestPage;
            loginHistoryPage = LoginHistoryPage;
            productPage = ProductsPage;
            calculatorPage = CalculatorPage;

            GoForward.Enabled = false;
            GoBackward.Enabled = false;

            AddProduct.Enabled = true;
            AddProduct.Visible = true;

            EditProduct.Enabled = true;
            EditProduct.Visible = true;

            DeleteProduct.Enabled = true;
            DeleteProduct.Visible = true;

            if (user.Guest)
            {
                SetPermissionPages(user);
                return;
            }

            await DataBase.Connection.UseConnection(async (c) =>
            {
                var cmd = new SqlCommand($"SELECT user_role FROM user_roles WHERE id = {user.RoleId}", c);
                var role = await cmd.ExecuteScalarAsync();

                InfoLabel.Text = $"Пользователь: {user.Fio}\nРоль: {role}";
            });

            SetPermissionPages(user);
        }

        private void Login(object sender, EventArgs e)
        {
            FormsPool.Get(typeof(AuthForm)).ShowPool();

            if (loginHistoryDt != null)
            {
                loginHistoryDt.Dispose();
            }
            if (productsDt != null)
            {
                productsDt.Dispose();
            }

            loginHistoryDt = null;
            productsDt = null;
            userManagePage = null;
            requestPage = null;
            loginHistoryPage = null;

            this.ClosePool();
        }

        private void SetPermissionPages(User user)
        {
            foreach (TabPage page in TabControl.TabPages)
            {
                TabControl.TabPages.Remove(page);
            }

            // 1 - Админ
            // 2 - Менеджер
            // 3 - Авторизированный клиент

            switch (user.RoleId)
            {
                case 0:
                    ShowProductPage(disableButtons: true);
                    break;
                case 1:
                    ShowLoginHistoryPage();
                    ShowRequestsPage();
                    ShowProductPage();
                    ShowCalculatorPage();
                    break;
                case 2:
                    ShowRequestsPage();
                    ShowProductPage(disableButtons: true);
                    ShowCalculatorPage();
                    break;
                case 3:
                    ShowProductPage(disableButtons: true);
                    ShowCalculatorPage();
                    break;
            }

            previousPage = TabControl.SelectedTab;
        }

        private void ShowCalculatorPage()
        {
            TabControl.TabPages.Add(calculatorPage);
        }

        private async void ShowLoginHistoryPage()
        {
            TabControl.TabPages.Add(loginHistoryPage);

            await DataBase.Connection.UseConnection(async (c) =>
            {
                loginHistoryDt = new();

                using (SqlDataAdapter adapter = new("SELECT lh.time, u.login, lh.login_status FROM login_history lh JOIN users u on lh.user_id = u.id", c))
                {
                    loginHistoryDt.Clear();
                    adapter.Fill(loginHistoryDt);
                    SystemLoginTable.DataSource = loginHistoryDt;
                }
            });
        }

        private void LoginSearchTextBoxTextChanged(object sender, EventArgs e)
        {
            if (SearchLoginField.Text == "" || SearchLoginField.Text == null)
            {
                loginHistoryDt.DefaultView.RowFilter = string.Empty;

                LoginDontFound.Visible = false;
            }
            else
            {
                loginHistoryDt.DefaultView.RowFilter = $"login LIKE '%{SearchLoginField.Text}%'";

                if (loginHistoryDt.DefaultView.Count == 0)
                {
                    LoginDontFound.Visible = true;
                }
                else
                {
                    LoginDontFound.Visible = false;
                }
            }
        }

        private async void ShowRequestsPage()
        {
            await DataBase.Connection.UseConnection(async (c) =>
            {
                string q = @"SELECT
	request_id,
	partner_name,
	STRING_AGG(CONCAT(product_count, 'x', product_name), ', ') as products,
	SUM(product_count * min_price_for_partner) as price,
	partner_company_address,
	partner_phone,
	rating,
    partner_id
FROM
products p join products_request_container prc on p.id = prc.product_id join partner_products_request ppr on ppr.id = prc.request_id join partners on partners.id = ppr.partner_id
GROUP BY request_id, partner_name, partner_company_address, partner_phone, rating, partner_id
ORDER BY request_id";

                using (var cmd = new SqlCommand(q, c))
                {
                    List<ProductItemUI> items = new();

                    var reader = await cmd.ExecuteReaderAsync();

                    while (await reader.ReadAsync())
                    {
                        ProductItemUI productItemUI = new();

                        productItemUI.PartnerName.Text = $"Наименование партнера: {reader.GetString(1)}";
                        productItemUI.TypeOfProduction.Text = $"Продукция:\n{reader.GetString(2)}";
                        productItemUI.Price.Text = $"Стоимость: {reader.GetDouble(3).ToString()}";
                        productItemUI.Address.Text = $"Юридический адрес: {reader.GetString(4)}";
                        productItemUI.PhoneNumber.Text = $"Номер телефона: {reader.GetString(5)}";
                        productItemUI.Rating.Text = $"Рейтинг: {reader.GetDouble(6).ToString()}";
                        productItemUI.PartnerId.Text = $"{reader.GetInt32(7)}";

                        items.Add(productItemUI);
                    }

                    if (RequestsPanel.Controls.Count > 0)
                    {
                        RequestsPanel.Controls.Clear();
                    }

                    RequestsPanel.Controls.AddRange(items.ToArray());
                }

                TabControl.TabPages.Add(requestPage);
                SortByPartnerComboBox.SelectedIndex = 2;
            });
        }

        private void SortByPartnerComboBoxSelectedIndexChanged(object sender, EventArgs e)
        {
            List<ProductItemUI> savedItems = new();
            Size size = new Size(800, 185);

            foreach (var c in RequestsPanel.Controls)
            {
                if (c is ProductItemUI item)
                {
                    savedItems.Add(item);
                    item.Size = size;
                }
            }

            if (SortByPartnerComboBox.SelectedIndex == 0)
            {
                savedItems = savedItems.OrderByDescending(e => int.Parse(e.PartnerId.Text)).ToList();
            }
            else if (SortByPartnerComboBox.SelectedIndex == 1)
            {
                savedItems = savedItems.OrderBy(e => int.Parse(e.PartnerId.Text)).ToList();
            }
            //else if (SortByPartnerComboBox.SelectedIndex == 2)
            //{

            //}
            RequestsPanel.Controls.Clear();
            RequestsPanel.Controls.AddRange(savedItems.ToArray());
        }

        private async void ShowProductPage(bool disableButtons = false)
        {
            if (disableButtons)
            {
                AddProduct.Enabled = false;
                AddProduct.Visible = false;

                EditProduct.Enabled = false;
                EditProduct.Visible = false;

                DeleteProduct.Enabled = false;
                DeleteProduct.Visible = false;
            }

            await DataBase.Connection.UseConnection(async (c) =>
            {
                productsDt = new();

                using (SqlDataAdapter adapter = new("SELECT p.id, p.product_name, product_type, min_price_for_partner, p.in_stock, art FROM products p join product_type pt on p.product_type_id = pt.id", c))
                {
                    productsDt.Clear();
                    adapter.Fill(productsDt);
                }

                ProductsTable.DataSource = productsDt;
            });

            TabControl.TabPages.Add(productPage);
        }

        private void SearchProductFieldTextChanged(object sender, EventArgs e)
        {
            if (SearchProductField.Text == "" || SearchProductField.Text == null)
            {
                productsDt.DefaultView.RowFilter = string.Empty;

                ProductDontFound.Visible = false;
            }
            else
            {
                productsDt.DefaultView.RowFilter = $"product_name LIKE '%{SearchProductField.Text}%' OR product_type LIKE '%{SearchProductField.Text}%'";

                if (productsDt.DefaultView.Count == 0)
                {
                    ProductDontFound.Visible = true;
                }
                else
                {
                    ProductDontFound.Visible = false;
                }
            }
        }

        private void GoBackwardClick(object sender, EventArgs e)
        {
            if (previousTabPages.Count == 0)
                return;

            isBack = 1;


            TabPage currentPage = TabControl.SelectedTab;

            TabControl.SelectedTab = previousTabPages.Pop();

            nextTabPages.Push(currentPage);

            UpdateButtons();

            isBack = 2;
        }

        private void GoForwardClick(object sender, EventArgs e)
        {
            if (nextTabPages.Count == 0)
                return;

            isBack = 0;

            TabPage currentPage = TabControl.SelectedTab;

            TabControl.SelectedTab = nextTabPages.Pop();

            previousTabPages.Push(currentPage);

            UpdateButtons();

            isBack = 2;
        }

        private void TabControlSelectedIndexChanged(object sender, EventArgs e)
        {
            if (isBack == 2 && previousPage != null)
            {
                previousTabPages.Push(previousPage);

                nextTabPages.Clear();
            }

            previousPage = TabControl.SelectedTab;

            UpdateButtons();
        }

        private void UpdateButtons()
        {
            GoBackward.Enabled = previousTabPages.Count > 0;
            GoForward.Enabled = nextTabPages.Count > 0;
        }

        private void AddProductClick(object sender, EventArgs e)
        {
            ShowProductForm(ActionType.add);
        }

        private void EditProductClick(object sender, EventArgs e)
        {
            ShowProductForm(ActionType.edit);
        }

        private async void DeleteProductClick(object sender, EventArgs e)
        {
            await DataBase.Connection.UseConnection(async (c) =>
            {
                try
                {
                    var cmd = new SqlCommand("SELECT * FROM products_request_container WHERE product_id = @product_id", c);
                    cmd.Parameters.AddWithValue("@product_id", ProductsTable.SelectedRows[0].Cells[0].Value);

                    object? answer = await cmd.ExecuteScalarAsync();

                    if (answer != null)
                    {
                        throw new Exception(message: "Товар есть в заявке - его нельзя удалить!");
                    }

                    using (SqlDataAdapter adapter = new("SELECT p.id, p.product_name, product_type, min_price_for_partner, p.in_stock, art FROM products p join product_type pt on p.product_type_id = pt.id", c))
                    {
                        SqlCommandBuilder b = new SqlCommandBuilder(adapter);

                        adapter.DeleteCommand = new SqlCommand("DELETE FROM products where id = @id", c);
                        adapter.DeleteCommand.Parameters.AddWithValue("@id", ProductsTable.SelectedRows[0].Cells[0].Value);

                        var index = ProductsTable.SelectedRows[0].Index;

                        ProductsTable.Rows.RemoveAt(index);

                        adapter.Update(productsDt);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            });
        }

        private void ShowProductForm(ActionType actionType)
        {
            var form = new ProductForm(actionType, ProductsTable, productsDt);

            if (!form.IsDisposed)
            {
                form.ShowDialog();
            }
        }

        public async Task<int> GetNeedCountOfMaterial(int productId, int materialId, int countOfProduct, int countOfProductInStock, float weight, float height)
        {
            var sqare = weight * height;
            float k = 1;
            float scrapRate = 0;

            bool hasError = false;

            await DataBase.Connection.UseConnection(async (c) =>
            {
                try
                {
                    var cmd = new SqlCommand("SELECT pt.type_product_factor FROM product_type pt join products p on p.product_type_id = pt.id WHERE p.id = @id", c);
                    cmd.Parameters.AddWithValue("@id", productId);
                    var cell = await cmd.ExecuteScalarAsync();
                    k = float.Parse(cell.ToString());
                    cmd.Dispose();

                    cmd = new SqlCommand("SELECT material_scrap_rate FROM material_type WHERE id = @id", c);
                    cmd.Parameters.AddWithValue("@id", materialId);
                    cell = await cmd.ExecuteScalarAsync();
                    scrapRate = float.Parse(cell.ToString());
                    cmd.Dispose();
                }
                catch
                {
                    hasError = true;
                }
            });

            if (hasError)
            {
                return -1;
            }

            var materialPerProduct = sqare * k;

            float productNeedCount = countOfProduct - countOfProductInStock;

            if (productNeedCount > 0)
            {
                var materialCount = productNeedCount * materialPerProduct;

                int total = (int)Math.Round(materialCount + materialCount * scrapRate, 0);

                return total;
            }
            else
            {
                return 0;
            }
        }

        private async void CalculateButtonClick(object sender, EventArgs e)
        {
            string error = "Не получилось преобразовать в число поля:\n";
            bool hasError = false;

            if (!int.TryParse(ProductIdField.Text, out int productId))
            {
                error += "product_id ";
                hasError = true;
            }
            if (!int.TryParse(MaterialIdField.Text, out int materialTypeId))
            {
                error += "material_type_id ";
                hasError = true;
            }
            if (!int.TryParse(CountOfProductField.Text, out int countOfProduct))
            {
                error += "count_of_product ";
                hasError = true;
            }
            if (!int.TryParse(CountOfProductInStockField.Text, out int countOfProductInStock))
            {
                error += "count_of_product_in_stock";
                hasError = true;
            }
            if (!int.TryParse(WeightField.Text, out int weight))
            {
                error += "weight ";
                hasError = true;
            }
            if (!int.TryParse(HeightField.Text, out int height))
            {
                error += "height ";
                hasError = true;
            }

            if (hasError)
            {
                MessageBox.Show(error, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var answer = await GetNeedCountOfMaterial(productId, materialTypeId, countOfProduct, countOfProductInStock, weight, height);

            MaterialReqared.Text = answer.ToString();
        }

        private DataTable loginHistoryDt;
        private DataTable productsDt;

        private TabPage userManagePage;
        private TabPage requestPage;
        private TabPage loginHistoryPage;
        private TabPage productPage;
        private TabPage calculatorPage;

        private Stack<TabPage> previousTabPages = new();
        private Stack<TabPage> nextTabPages = new();
        private TabPage previousPage;

        private int isBack = 2;
    }
}

public enum ActionType
{
    none,
    add,
    delete,
    edit
}