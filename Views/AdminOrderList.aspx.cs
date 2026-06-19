using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace EC_Site_kobayashi.Views
{
    public partial class AdminOrderList : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["AdminId"] == null)
            {
                Response.Redirect("/Views/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadOrders();
            }
        }

        private void LoadOrders()
        {
            string connectionString =
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"
                    SELECT
                        o.OrderId,
                        o.CustomerName,
                        o.CustomerPhone,
                        o.CustomerEmail,
                        d.ProductName,
                        d.Price,
                        d.Quantity,
                        d.Subtotal,
                        o.TotalAmount,
                        o.OrderDate
                    FROM Orders o
                    JOIN OrderDetails d
                    ON o.OrderId = d.OrderId
                    ORDER BY o.OrderDate DESC
                ";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        gvOrders.DataSource = dt;
                        gvOrders.DataBind();

                        if (dt.Rows.Count == 0)
                        {
                            lblMessage.Text = "購入された商品はまだありません。";
                        }
                        else
                        {
                            lblMessage.Text = "";
                        }
                    }
                }
            }
        }
    }
}