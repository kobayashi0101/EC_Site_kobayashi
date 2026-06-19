using System;
using EC_Site_kobayashi.Models;

namespace EC_Site_kobayashi.Views
{
    public partial class UserEdit : System.Web.UI.Page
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
                int userId = (int)Session["UserId"];

                User model = new User();
                User user = model.GetUserById(userId);

                if (user != null)
                {
                    txtUsername.Text = user.Username;
                    txtEmail.Text = user.Email;
                    txtPassword.Text = user.Password;
                }
                else
                {
                    lblMessage.Text = "ユーザー情報が取得できませんでした。";
                }
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            int userId = (int)Session["UserId"];

            User user = new User
            {
                UserId = userId,
                Username = txtUsername.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Password = txtPassword.Text.Trim()
            };

            User model = new User();
            model.UpdateUser(user);

            lblMessage.ForeColor = System.Drawing.Color.Green;
            lblMessage.Text = "会員情報を更新しました。";
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            int userId = (int)Session["UserId"];

            User model = new User();
            model.DeleteUser(userId);

            Session.Clear();
            Session.Abandon();

            Response.Redirect("/Views/Login.aspx");
        }
    }
}