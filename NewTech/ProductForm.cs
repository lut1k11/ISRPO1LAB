using Microsoft.Data.SqlClient;
using NewTech.BD;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Timer = System.Windows.Forms.Timer;

namespace NewTech
{
    public partial class ProductForm : Form
    {
        public ProductForm(ActionType actionType, DataGridView productTable, DataTable productTableData)
        {
            InitializeComponent();

            Setup(actionType, productTable, productTableData);
        }

        private async void Setup(ActionType actionType, DataGridView productTable, DataTable productTableData)
        {
            this.actionType = actionType;
            this.productTable = productTable;
            this.productTableData = productTableData;

            await DataBase.Connection.UseConnection(async (c) => {
                var cmd = new SqlCommand("SELECT id FROM product_type", c);
                var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    ProductTypeIdField.Items.Add(reader.GetInt32(0));
                }

                reader.Close();
            });

            if (actionType == ActionType.add)
            {
                Text = "Добавление товара";
                ActionButton.Text = "Добавить";

                await DataBase.Connection.UseConnection(
                        async (c) =>
                        {
                            var cmd = new SqlCommand("SELECT MAX(id) FROM products", c);
                            var answer = await cmd.ExecuteScalarAsync();

                            int newId = int.Parse(answer.ToString()) + 1;

                            IdField.ReadOnly = true;
                            IdField.Text = newId.ToString();
                        }
                    );
            }
            else if (actionType == ActionType.edit)
            {
                Text = "Изменение товара";
                ActionButton.Text = "Изменить";

                object? id = null;

                try
                {
                    id = productTable.SelectedRows[0].Cells[0].Value;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Строка не выбрана", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Close();
                    return;
                }

                await DataBase.Connection.UseConnection(async (c) => {
                    var cmd = new SqlCommand("SELECT id, product_type_id, product_name, art, min_price_for_partner, in_stock FROM products WHERE id = @id", c);
                    cmd.Parameters.AddWithValue("@id", id);
                    var reader = await cmd.ExecuteReaderAsync();

                    if (await reader.ReadAsync())
                    {
                        IdField.ReadOnly = true;
                        IdField.Text = reader.GetInt32(0).ToString();

                        ProductTypeIdField.Text = reader.GetInt32(1).ToString();
                        ProductNameField.Text = reader.GetString(2);
                        ArtField.Text = reader.GetDouble(3).ToString();
                        MinPriceForPartnerField.Text = reader.GetDouble(4).ToString();
                        InStockField.Text = reader.GetInt32(5).ToString();
                    }

                    reader.Close();
                    cmd.Dispose();
                });
            }
        }

        private async void ActionButtonClick(object sender, EventArgs e)
        {
            string error = "Не получилось преобразовать:\n";
            bool hasError = false;

            if (!int.TryParse(IdField.Text, out int id) || id < 0)
            {
                IdField.BackColor = failColor;
                error += "id должен быть целочисленным и неотрицательным\n";
                hasError = true;
            }
            if (!int.TryParse(ProductTypeIdField.Text, out int productTypeId) || productTypeId < 0)
            {
                ProductTypeIdField.BackColor = failColor;
                error += "product_type_id должен быть целочисленным и неотрицательным\n";
                hasError = true;
            }
            if (!float.TryParse(ArtField.Text, out float art))
            {
                ArtField.BackColor = failColor;
                error += "art должен быть числом\n";
                hasError = true;
            }
            if (!float.TryParse(MinPriceForPartnerField.Text, out float minPriceForPartner))
            {
                MinPriceForPartnerField.BackColor = failColor;
                error += "min_price_for_partner должен быть числом\n";
                hasError = true;
            }
            if (!int.TryParse(InStockField.Text, out int inStock) || inStock < 0)
            {
                InStockField.BackColor = failColor;
                error += "in_stock должен быть целочисленным и неотрицательным\n";
                hasError = true;
            }
            if (hasError)
            {
                MessageBox.Show(error, "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (actionType == ActionType.add)
            {
                await DataBase.Connection.UseConnection(async (c) => {
                    var cmd = new SqlCommand("INSERT INTO products (product_type_id, product_name, art, min_price_for_partner, in_stock) VALUES (@product_type_id, @product_name, @art, @min_price_for_partner, @in_stock)", c);
                    cmd.Parameters.AddWithValue("@product_type_id", productTypeId);
                    cmd.Parameters.AddWithValue("@product_name", ProductNameField.Text);
                    cmd.Parameters.AddWithValue("@art", art);
                    cmd.Parameters.AddWithValue("@min_price_for_partner", minPriceForPartner);
                    cmd.Parameters.AddWithValue("@in_stock", inStock);
                    
                    try
                    {
                        await cmd.ExecuteNonQueryAsync();

                        await DataBase.Connection.UseConnection(async (c) =>
                        {
                            using (SqlDataAdapter adapter = new("SELECT p.id, p.product_name, product_type, min_price_for_partner, p.in_stock, art FROM products p join product_type pt on p.product_type_id = pt.id", c))
                            {
                                productTableData.Clear();
                                adapter.Fill(productTableData);
                            }
                            
                            productTable.DataSource = productTableData;
                        });

                        Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        cmd.Dispose();
                    }
                });
            }
            else if (actionType == ActionType.edit)
            {
                
                await DataBase.Connection.UseConnection(async (c) => {

                    var cmd = new SqlCommand("Update products set product_type_id = @product_type_id, product_name = @product_name, art = @art, min_price_for_partner = @min_price_for_partner, in_stock = @in_stock where id = @id", c);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@product_type_id", productTypeId);
                    cmd.Parameters.AddWithValue("@product_name", ProductNameField.Text);
                    cmd.Parameters.AddWithValue("@art", art);
                    cmd.Parameters.AddWithValue("@min_price_for_partner", minPriceForPartner);
                    cmd.Parameters.AddWithValue("@in_stock", inStock);

                    try
                    {
                        cmd.ExecuteNonQuery();

                        using (SqlDataAdapter adapter = new("SELECT p.id, p.product_name, product_type, min_price_for_partner, p.in_stock, art FROM products p join product_type pt on p.product_type_id = pt.id", c))
                        {
                            productTableData.Clear();
                            adapter.Fill(productTableData);
                        }

                        productTable.DataSource = productTableData;

                        Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        cmd.Dispose();
                    }
                });
            }
        }

        private Color failColor = Color.FromArgb(255, 128, 128);
        private ActionType actionType;
        private DataGridView productTable;
        private DataTable productTableData;
    }
}
