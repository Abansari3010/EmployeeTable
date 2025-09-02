using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Project_MVC
{
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGrid();
            }

        }
        void BindGrid()
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;Initial Catalog=C:\USERS\ABDULLAH.ANSARI\DOCUMENTS\EMP.MDF;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=False");
            SqlCommand cmd = new SqlCommand("select *from EMP_Table", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            GridView1.DataSource=dt;
            GridView1.DataBind();

        }

            protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {


        }

            protected void chk_CheckedChanged(object sender, EventArgs e)
            {
                int rowind = ((GridViewRow)(sender as Control).NamingContainer).RowIndex;
                CheckBox cb = (CheckBox)GridView1.Rows[rowind].FindControl("chk");
                if (cb.Checked == true)
                {
                    TextBox1.Text = GridView1.Rows[rowind].Cells[1].Text;
                    TextBox2.Text = GridView1.Rows[rowind].Cells[2].Text;
                    TextBox3.Text = GridView1.Rows[rowind].Cells[3].Text;
                    TextBox4.Text = GridView1.Rows[rowind].Cells[4].Text;
                }
                else
                {
                    TextBox1.Text = "";
                    TextBox2.Text = "";
                    TextBox3.Text = "";
                    TextBox4.Text = "";
                }
            }

            protected void LinkButton1_Click(object sender, EventArgs e)
            {
                int rowind = ((GridViewRow)(sender as Control).NamingContainer).RowIndex;
                
                    TextBox1.Text = GridView1.Rows[rowind].Cells[1].Text;
                    TextBox2.Text = GridView1.Rows[rowind].Cells[2].Text;
                    TextBox3.Text = GridView1.Rows[rowind].Cells[3].Text;
                    TextBox4.Text = GridView1.Rows[rowind].Cells[4].Text;
            }

            protected void Button1_Click(object sender, EventArgs e)
            {
                SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;Initial Catalog=C:\USERS\ABDULLAH.ANSARI\DOCUMENTS\EMP.MDF;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=False");
                con.Open();
                SqlCommand cmd = new SqlCommand("Insert into EMP_Table values (@Employee_ID,@Employee_Name,@Address,@Designation) ", con);
                cmd.Parameters.AddWithValue("@Employee_ID", float.Parse(TextBox1.Text));
                cmd.Parameters.AddWithValue("@Employee_Name", TextBox2.Text);
                cmd.Parameters.AddWithValue("@Address", TextBox3.Text);
                cmd.Parameters.AddWithValue("@Designation", TextBox4.Text);
                cmd.ExecuteNonQuery();

                con.Close();
                Response.Write("Successfully Saved");

            }

            protected void Button2_Click(object sender, EventArgs e)
            {
                SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;Initial Catalog=C:\USERS\ABDULLAH.ANSARI\DOCUMENTS\EMP.MDF;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=False");
                con.Open();
                SqlCommand cmd = new SqlCommand("Update EMP_Table set Employee_Name=@Employee_Name, Address=@Address, Designation=@Designation where Employee_ID=@Employee_ID", con);
                cmd.Parameters.AddWithValue("@Employee_ID", float.Parse(TextBox1.Text));
                cmd.Parameters.AddWithValue("@Employee_Name", TextBox2.Text);
                cmd.Parameters.AddWithValue("@Address", TextBox3.Text);
                cmd.Parameters.AddWithValue("@Designation", TextBox4.Text);
                cmd.ExecuteNonQuery();

                con.Close();
                Response.Write("Successfully Updated");
            }

            protected void Button3_Click(object sender, EventArgs e)
            {
                SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;Initial Catalog=C:\USERS\ABDULLAH.ANSARI\DOCUMENTS\EMP.MDF;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=False");
                con.Open();
                SqlCommand cmd = new SqlCommand("Delete EMP_Table where Employee_ID=@Employee_ID", con);
                cmd.Parameters.AddWithValue("@Employee_ID", float.Parse(TextBox1.Text));
                cmd.ExecuteNonQuery();

                con.Close();
                Response.Write("Successfully Cleared");
            }
    

    }
        

        }