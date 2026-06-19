using System;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;

namespace EC_Site_kobayashi.Views
{
    public partial class AdminProductAdd : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["AdminId"] == null)
            {
                Response.Redirect("/Views/Login.aspx");
                return;
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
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

            string imageUrl = "";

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
                    INSERT INTO Products
                    (
                        ProductName,
                        Price,
                        Stock,
                        Description,
                        ImageUrl
                    )
                    VALUES
                    (
                        @ProductName,
                        @Price,
                        @Stock,
                        @Description,
                        @ImageUrl
                    )
                ";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ProductName", txtProductName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Price", price);
                    cmd.Parameters.AddWithValue("@Stock", stock);
                    cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());
                    cmd.Parameters.AddWithValue("@ImageUrl", imageUrl);

                    cmd.ExecuteNonQuery();
                }
            }

            Response.Redirect("/Views/AdminProductList.aspx");
        }
    }
}