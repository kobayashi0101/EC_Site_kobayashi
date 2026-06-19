using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace EC_Site_kobayashi.Views
{
    public partial class Index : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("/Views/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadProducts();
            }
        }

        private void LoadProducts()
        {
            string keyword = txtSearch.Text.Trim();
            string sort = ddlSort.SelectedValue;

            string connectionString =
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"
                    SELECT
                        ProductId AS Id,
                        ProductName AS Name,
                        Price,
                        Description,
                        ImageUrl
                    FROM Products
                    WHERE ProductName LIKE @Keyword
                ";

                if (sort == "name")
                {
                    sql += " ORDER BY ProductName ASC";
                }
                else if (sort == "priceAsc")
                {
                    sql += " ORDER BY Price ASC";
                }
                else if (sort == "priceDesc")
                {
                    sql += " ORDER BY Price DESC";
                }
                else
                {
                    sql += " ORDER BY ProductId ASC";
                }

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Keyword", "%" + keyword + "%");

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        rptProducts.DataSource = dt;
                        rptProducts.DataBind();

                        if (dt.Rows.Count == 0)
                        {
                            lblMessage.Text = "該当する商品がありません。";
                        }
                        else
                        {
                            lblMessage.Text = "";
                        }
                    }
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadProducts();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            ddlSort.SelectedValue = "recommend";
            LoadProducts();
        }
    }
}