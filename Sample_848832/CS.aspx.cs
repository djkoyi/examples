using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class CS : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindGrid();
        }
    }

    private void BindGrid()
    {
        string cns = ConfigurationManager.ConnectionStrings["ConString"].ConnectionString;
        using (SqlConnection con = new SqlConnection(cns))
        {
            SqlCommand cmd = new SqlCommand("ViewMalekInfo");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = con;
            con.Open();
            SqlDataReader rdr = cmd.ExecuteReader();
            Grdmalek.DataSource = rdr;
            Grdmalek.DataBind();
            con.Close();
        }
    }

    protected void Insert(object sender, EventArgs e)
    {
        for (int i = 0; i < Grdmalek.Rows.Count; i++)
        {
            int id = Convert.ToInt32((Grdmalek.Rows[i].FindControl("LblIdmalek") as Label).Text);
            string cns = ConfigurationManager.ConnectionStrings["ConString"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cns))
            {
                SqlCommand cmd = new SqlCommand("information_UpdateInformation");
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = con;
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }
        }

        //foreach (GridViewRow row in Grdmalek.Rows)
        //{
        //    int id = Convert.ToInt32((row.FindControl("LblIdmalek") as Label).Text);
        //    string cns = ConfigurationManager.ConnectionStrings["ConString"].ConnectionString;
        //    using (SqlConnection con = new SqlConnection(cns))
        //    {
        //        SqlCommand cmd = new SqlCommand("information_UpdateInformation");
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.Connection = con;
        //        cmd.Parameters.AddWithValue("@Id", id);
        //        con.Open();
        //        cmd.ExecuteNonQuery();
        //        con.Close();
        //    }
        //}
    }
}