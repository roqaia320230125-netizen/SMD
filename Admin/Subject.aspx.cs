using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static School_Management_System.Models.CommonFn;

namespace School_Management_System.Admin
{
    public partial class Subject : System.Web.UI.Page
    {
        Commonfnx fn = new Commonfnx();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                GetClass();
                GetSubject();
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
                if (ddlClass.SelectedIndex == 0)
                {
                    lblMsg.Text = "Please select a class.";
                    lblMsg.CssClass = "alert alert-danger";
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtSubject.Text))
                {
                    lblMsg.Text = "Subject name cannot be empty.";
                    lblMsg.CssClass = "alert alert-danger";
                    return;
                }

                string classVal = ddlClass.SelectedItem.Text;
                DataTable dt = fn.Fetch("SELECT * FROM Subject WHERE Class_ID = '" + ddlClass.SelectedItem.Value +
                                        "' AND Subject_Name = '" + txtSubject.Text.Trim() + "'");

                if (dt.Rows.Count == 0)
                {
                    string query = "INSERT INTO Subject (Class_ID, Subject_Name) VALUES ('" + ddlClass.SelectedItem.Value + "', '" + txtSubject.Text.Trim() + "')";
                    fn.Query(query);

                    lblMsg.Text = "Subject added successfully!";
                    lblMsg.CssClass = "alert alert-success";

                    ddlClass.SelectedIndex = 0;
                    txtSubject.Text = string.Empty;
                    GetSubject();
                }
                else
                {
                    lblMsg.Text = $"The subject already exists for <b>'{classVal}'</b>.";
                    lblMsg.CssClass = "alert alert-danger";
                }
            }
            catch (Exception ex)
            {
                lblMsg.Text = $"Error: {ex.Message}";
                lblMsg.CssClass = "alert alert-danger";
            }
        }



        private void GetSubject()
        {
            DataTable dt = fn.Fetch(@"select Row_NUMBER() over(Order by (Select 1)) as [Sr.No],s.subject_ID,s.Class_ID,c.Class_Name,
                                    s.Subject_Name from Subject s inner join Class c on c.class_ID=s.Class_ID");
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }


        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1; 
            GetSubject(); 
        }


        

        protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView1.PageIndex = e.NewPageIndex;
            GetSubject();
        }
        protected void ddlClass_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMsg.Text = "Selected Class: " + ddlClass.SelectedItem.Text;
            lblMsg.CssClass = "alert alert-info";
        }


        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex; 
            GetSubject(); 
        }


        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
               
                GridViewRow row = GridView1.Rows[e.RowIndex];
                int subjectId = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Values[0]);

                DropDownList ddlClassEdit = (DropDownList)row.FindControl("DropDownList1");
                TextBox txtSubjectEdit = (TextBox)row.FindControl("TextBox1");

                if (ddlClassEdit == null || ddlClassEdit.SelectedIndex == 0)
                {
                    lblMsg.Text = "Please select a valid class.";
                    lblMsg.CssClass = "alert alert-danger";
                    return;
                }

                if (txtSubjectEdit == null || string.IsNullOrWhiteSpace(txtSubjectEdit.Text))
                {
                    lblMsg.Text = "Subject name cannot be empty.";
                    lblMsg.CssClass = "alert alert-danger";
                    return;
                }

                string classId = ddlClassEdit.SelectedValue;
                string subjectName = txtSubjectEdit.Text.Trim();

                DataTable dt = fn.Fetch($"SELECT * FROM Subject WHERE Class_ID = '{classId}' AND Subject_Name = '{subjectName}' AND subject_ID != '{subjectId}'");
                if (dt.Rows.Count > 0)
                {
                    lblMsg.Text = "The subject already exists for the selected class.";
                    lblMsg.CssClass = "alert alert-danger";
                    return;
                }

                string query = $"UPDATE Subject SET Class_ID = '{classId}', Subject_Name = '{subjectName}' WHERE subject_ID = '{subjectId}'";
                fn.Query(query);

                GridView1.EditIndex = -1;
                GetSubject();

                lblMsg.Text = "Subject updated successfully!";
                lblMsg.CssClass = "alert alert-success";
            }
            catch (Exception ex)
            {
                lblMsg.Text = $"Error: {ex.Message}";
                lblMsg.CssClass = "alert alert-danger";
            }
        }

    }
}