using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using MySql.Data.MySqlClient;
using System.Configuration;
using Mysqlx.Connection;

namespace sql_ex
{
    public partial class database_ex : System.Web.UI.Page
    {

        string cs = ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;

        public void display()
        {
            using (MySqlConnection con = new MySqlConnection(cs))
            {
                string query = "Select * from Student";

                MySqlDataAdapter da = new MySqlDataAdapter(query,con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                GridView1.DataSource = dt;
                GridView1.DataBind();
            }
        }

        public void Clear()
        {
            txtId.Text = "";
            txtName.Text = "";
            txtEmail.Text = "";
            txtCourse.Text = "";
        }




        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnInsert_Click(object sender, EventArgs e)
        {
            using (MySqlConnection con = new MySqlConnection(cs))
            {
                con.Open();

                string query = "INSERT INTO Student(Name, Email, Course) " +
                               "VALUES(@Name, @Email, @Course)";

                MySqlCommand cmd = new MySqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Name", txtName.Text);
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                cmd.Parameters.AddWithValue("@Course", txtCourse.Text);

                cmd.ExecuteNonQuery();
            }

            display();
            Clear();

        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            using (MySqlConnection con = new MySqlConnection(cs))
            {
                con.Open();

                string query = "UPDATE Student SET Name=@Name, Email=@Email , Course=@Course WHERE ID=@ID";

                MySqlCommand cmd = new MySqlCommand(query, con);

                cmd.Parameters.AddWithValue("@ID", txtId.Text);
                cmd.Parameters.AddWithValue("@Name",txtName.Text);
                cmd.Parameters.AddWithValue("@Email",txtEmail.Text);
                cmd.Parameters.AddWithValue("@Course", txtCourse.Text);

                cmd.ExecuteNonQuery();
            }

            display();
            Clear();

        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            using (MySqlConnection con = new MySqlConnection(cs))
            {
                con.Open();

                string query = "DELETE FROM Student WHERE Id=@Id";

                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", txtId.Text);

                cmd.ExecuteNonQuery();
            }

            display();
            Clear();
        }

        protected void btnDisplay_Click(object sender, EventArgs e)
        {
            display();
            Clear();
        }
    }
}