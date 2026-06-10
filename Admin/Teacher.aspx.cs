using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static School_Management_System.Models.CommonFn;

namespace School_Management_System.Admin
{
    public partial class Teacher : System.Web.UI.Page
    { Commonfnx fn = new Commonfnx();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                GetTeachers();

            }
        }

        private void GetTeachers()
        {
            DataTable dt = fn.Fetch(@"SELECT ROW_NUMBER() OVER (ORDER BY(SELECT 1)) as  [Sr.No], Teacher_ID, [Name], DOB, Gender, Mobile, 
                         Email,[Address], [Password] from Teacher");
            GridView1.DataSource = dt;  
            GridView1.DataBind();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        { 
            try
            {
                if(ddlGender.SelectedValue != "0")
                {
                 string email = txtEmail.Text.Trim();
                 DataTable dt = fn.Fetch("SELECT * FROM Teacher WHERE Email = '" + email + "'");
                    if(dt.Rows.Count == 0)

                    {
                        string query = "Insert into Teacher Values('" + txtName.Text.Trim() + "','" + txtDoB.Text.Trim() + "','" + ddlGender.SelectedValue + "'" +
                             ", '" + txtMobile.Text.Trim() + "','" + txtAddress.Text.Trim() + "','" + txtEmail.Text.Trim() + "','" + txtPassword.Text.Trim() + "')";
                        fn.Query(query);
                        lblMsg.Text = "Inserted successfully!";
                        lblMsg.CssClass = "alert alert-success";
                        ddlGender.SelectedIndex = 0;
                        txtDoB.Text = string.Empty;
                        txtMobile.Text = string.Empty;
                        txtEmail.Text = string.Empty;
                        txtAddress.Text = string.Empty;
                        txtPassword.Text = string.Empty;
                        GetTeachers();
                    }
                    else
                    {
                        lblMsg.Text = "Entered <b>'" + email+"' <\b> already exists!";
                        lblMsg.CssClass = "alert alert-danger";
                    }
                }
                else
                {
                    lblMsg.Text = "Gender is required!";
                    lblMsg.CssClass = "alert alert-danger";
                }
            }
            catch(Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "');</script>");
            }

        }

        protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView1.PageIndex = e.NewPageIndex;
            GetTeachers() ;
        }

        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            GetTeachers() ;
        }

        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {

            try
            {
                int Teacher_ID = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Values[0]);
                fn.Query("Delete from Teacher where Teacher_ID = '" + Teacher_ID + "' ");
                lblMsg.Text = "Teacher Deleted Succesffully!";
                lblMsg.CssClass = "alert  alert-success";
                GridView1.EditIndex = -1;
                GetTeachers();
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "');</script>");
            }
        }

        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            GetTeachers() ; 
        }

        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                GridViewRow row = GridView1.Rows[e.RowIndex];
                int Teacher_ID = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Values[0]);
                string Name = (row.FindControl("txtName") as TextBox).Text;
                string Mobile = (row.FindControl("txtMobile") as TextBox).Text;
                string Password = (row.FindControl("txtPassword") as TextBox).Text;
                string Address = (row.FindControl("txtAddress") as TextBox).Text;
                fn.Query("Update Teacher set Name = '" + Name.Trim() + "', Mobile='" + Mobile.Trim() + "' , Address='" + Address.Trim() +
                    "', Password='" + Password.Trim() + "'   where Teacher_ID = '" + Teacher_ID + "' ");
                lblMsg.Text = "Teacher Updated Succesffully!";
                lblMsg.CssClass = "alert  alert-success";
                GridView1.EditIndex = -1;
                GetTeachers();
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "');</script>");
            }
        }
    }
 }
