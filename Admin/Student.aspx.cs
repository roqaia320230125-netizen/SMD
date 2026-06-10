using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static School_Management_System.Models.CommonFn;

namespace ShcoolManagmentSystem.Admin
{
    public partial class Student : System.Web.UI.Page
    {
        Commonfnx fn = new Commonfnx();

        private object dt;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                GetClass();
                GetStudents();


            }
        }

        private void GetClass()
        {
            DataTable dt = fn.Fetch("Select * from Class");
            ddlClass.DataSource = dt;
            ddlClass.DataTextField = "Class_Name";
            ddlClass.DataValueField = "class_ID";
            ddlClass.DataBind();
            ddlClass.Items.Insert(0, "Select Class");
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (ddlGender.SelectedValue != "0")
                {
                    string Roll_NO = txtRoll.Text.Trim();
                    DataTable dt = fn.Fetch("SELECT * FROM Student WHERE Class_ID = '" + ddlClass.SelectedValue + "' and Roll_NO = '" + Roll_NO + "'");
                    if (dt.Rows.Count == 0)

                    {
                        string query = "Insert into Student Values('" + txtName.Text.Trim() + "','" + txtDoB.Text.Trim() + "','" + ddlGender.SelectedValue + "'" +
                             ", '" + txtMobile.Text.Trim() + "','" + txtAddress.Text.Trim() + "','" + txtRoll.Text.Trim() + "','" + ddlClass.SelectedValue + "')";
                        fn.Query(query);
                        lblMsg.Text = "Inserted successfully!";
                        lblMsg.CssClass = "alert alert-success";
                        ddlGender.SelectedIndex = 0;
                        txtDoB.Text = string.Empty;
                        txtMobile.Text = string.Empty;
                        txtRoll.Text = string.Empty;
                        txtAddress.Text = string.Empty;
                        ddlClass.SelectedIndex = 0;
                        GetStudents();
                    }
                    else
                    {
                        lblMsg.Text = "Entered Roll Number <b>'" + Roll_NO + "' </b> already exists for selected Class!";
                        lblMsg.CssClass = "alert alert-danger";
                    }
                }
                else
                {
                    lblMsg.Text = "Gender is required!";
                    lblMsg.CssClass = "alert alert-danger";
                }
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "');</script>");
            }
        }

        private void GetStudents()
        {
            DataTable dt = fn.Fetch(@"SELECT ROW_NUMBER() OVER (ORDER BY(SELECT 1)) as  [Sr.No], 
    s.Student_ID, 
    s.[Name], 
    s.Mobile, 
    s.Roll_NO, 
    s.[Address],
    c.class_ID, 
    c.Class_Name  
FROM Student s 
INNER JOIN Class c 
ON c.Class_ID = s.class_ID
 ");
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }

        protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView1.PageIndex = e.NewPageIndex;
            GetStudents();
        }

        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            GetStudents();
        }

        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            GetStudents();
        }

        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                GridViewRow row = GridView1.Rows[e.RowIndex];
                int Student_ID = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Values[0]);
                string Name = (row.FindControl("txtName") as TextBox).Text;
                string Mobile = (row.FindControl("txtMobile") as TextBox).Text;
                string Roll_NO = (row.FindControl("txtRollNO") as TextBox).Text;
                string Address = (row.FindControl("txtAddress") as TextBox).Text;
                string Class_ID = ((DropDownList)GridView1.Rows[e.RowIndex].Cells[4].FindControl("ddlClass")).SelectedValue;
                fn.Query("Update Student set Name = '" + Name.Trim() + "', Mobile='" + Mobile.Trim() + "' , Address='" + Address.Trim() +
                    "', Roll_NO='" + Roll_NO.Trim() + "' , Class_ID ='" + Class_ID + "'  where Student_ID = '" + Student_ID + "' ");
                lblMsg.Text = "Student Updated Succesffully!";
                lblMsg.CssClass = "alert  alert-success";
                GridView1.EditIndex = -1;
                GetStudents();
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "');</script>");
            }
        }

        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow && GridView1.EditIndex == e.Row.RowIndex)
            {
                DropDownList ddlClass = (DropDownList)e.Row.FindControl("ddlClass");
                DataTable dataTable = fn.Fetch("SELECT * FROM Class");
                ddlClass.DataSource = dt;
                ddlClass.DataTextField = "Class_Name";
                ddlClass.DataValueField = "class_ID";
                ddlClass.DataBind();
                ddlClass.Items.Insert(0, "SELECT Class");
                string selectedClass = DataBinder.Eval(e.Row.DataItem, "Class_Name").ToString();
                ddlClass.Items.FindByText(selectedClass).Selected = true;


            }
        }
    }
}