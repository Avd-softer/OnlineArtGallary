using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace OnlineArtGallery
{
    public partial class Gallery : System.Web.UI.Page
    {
        string cs = ConfigurationManager.ConnectionStrings["ArtGalleryDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadArtworks();
            }
        }

        // 🔹 Load all artists
        private void LoadArtworks()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                using (SqlCommand cmd = new SqlCommand("sp_GetAllArtists", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    rptArtworks.DataSource = dr;
                    rptArtworks.DataBind();

                    lblNoResults.Visible = !dr.HasRows;
                }
            }
        }

        // 🔹 Search button
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                using (SqlCommand cmd = new SqlCommand("sp_SearchArtists", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Search", txtSearch.Text.Trim());

                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    rptArtworks.DataSource = dr;
                    rptArtworks.DataBind();

                    lblNoResults.Visible = !dr.HasRows;
                }
            }
        }

        // 🔹 Clear button
        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            lblNoResults.Visible = false;
            LoadArtworks();
        }

        // 🔹 Edit button
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            int artistId = Convert.ToInt32(btn.CommandArgument);

            // Redirect to edit page
            Response.Redirect("EditArtist.aspx?ArtistId=" + artistId);
        }

        // 🔹 Delete button
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            int artistId = Convert.ToInt32(btn.CommandArgument);

            using (SqlConnection con = new SqlConnection(cs))
            {
                using (SqlCommand cmd = new SqlCommand("sp_DeleteArtist", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ArtistId", artistId);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            LoadArtworks(); // Refresh gallery
        }
    }
}
