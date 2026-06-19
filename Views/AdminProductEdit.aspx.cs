using System;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;

namespace EC_Site_kobayashi.Views
{
    public partial class AdminProductEdit : System.Web.UI.Page
    {
        private int ProductId
        {
            get
            {
                int id;
                if (int.TryParse(Request.QueryString["id"], out id))
                {
                    return id;
                }
                return 0;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["AdminId"] == null)
            {
                Response.Redirect("/Views/Login.aspx");
                return;
            }

            if (ProductId == 0)
            {
                lblMessage.Text = "商品IDが取得できませんでした。";
                btnUpdate.Visible = false;
                return;
            }

            if (!IsPostBack)
            {
                LoadProduct();
            }
        }

        private void LoadProduct()
        {
            string connectionString =
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"
                    SELECT
                        ProductName,
                        Price,
                        Stock,
                        Description,
                        ImageUrl
                    FROM Products
                    WHERE ProductId = @ProductId
                ";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ProductId", ProductId);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtProductName.Text = reader["ProductName"].ToString();
                            txtPrice.Text = reader["Price"].ToString();
                            txtStock.Text = reader["Stock"].ToString();
                            txtDescription.Text = reader["Description"].ToString();

                            string imageUrl = reader["ImageUrl"].ToString();
                            hfImageUrl.Value = imageUrl;
                            imgCurrent.ImageUrl = imageUrl;
                        }
                        else
                        {
                            lblMessage.Text = "商品が見つかりませんでした。";
                            btnUpdate.Visible = false;
                        }
                    }
                }
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text) ||
                string.IsNullOrWhiteSpace(txtPrice.Text) ||
                string.IsNullOrWhiteSpace(txtStock.Text))
            {
                lblMessage.Text = "商品名、価格、在庫を入力してください。";
                return;
            }

            int price;
            int stock;

            if (!int.TryParse(txtPrice.Text, out price))
            {
                lblMessage.Text = "価格は数値で入力してください。";
                return;
            }

            if (!int.TryParse(txtStock.Text, out stock))
            {
                lblMessage.Text = "在庫は数値で入力してください。";
                return;
            }

            string imageUrl = hfImageUrl.Value;

            if (fuImage.HasFile)
            {
                string extension = Path.GetExtension(fuImage.FileName).ToLower();

                if (extension != ".jpg" && extension != ".jpeg" && extension != ".png" && extension != ".gif")
                {
                    lblMessage.Text = "画像ファイルは jpg、jpeg、png、gif のみ登録できます。";
                    return;
                }

                string fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + Path.GetFileName(fuImage.FileName);
                string savePath = Server.MapPath("~/Image/" + fileName);

                fuImage.SaveAs(savePath);

                imageUrl = "/Image/" + fileName;
            }

            string connectionString =
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"
                    UPDATE Products
                    SET
                        ProductName = @ProductName,
                        Price = @Price,
                        Stock = @Stock,
                        Description = @Description,
                        ImageUrl = @ImageUrl
                    WHERE ProductId = @ProductId
                ";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ProductName", txtProductName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Price", price);
                    cmd.Parameters.AddWithValue("@Stock", stock);
                    cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());
                    cmd.Parameters.AddWithValue("@ImageUrl", imageUrl);
                    cmd.Parameters.AddWithValue("@ProductId", ProductId);

                    cmd.ExecuteNonQuery();
                }
            }

            Response.Redirect("/Views/AdminProductList.aspx");
        }
    }
}