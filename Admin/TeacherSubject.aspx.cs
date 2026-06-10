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
    public partial class TeacherSubject : System.Web.UI.Page
    {
        Commonfnx fn = new Commonfnx();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                GetClass();
                GetTeacher();
                GetTeacherSubject();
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

        private void GetTeacher()
        {
            DataTable dt = fn.Fetch("Select * from Teacher");
            ddlTeacher.DataSource = dt;
            ddlTeacher.DataTextField = "Name";
            ddlTeacher.DataValueField = "Teacher_ID";
            ddlTeacher.DataBind();
            ddlTeacher.Items.Insert(0, "Select Teacher");
        }

        private void GetTeacherSubject()
        {
            DataTable dt = fn.Fetch(@"select Row_NUMBER() over(Order by (Select 1)) as [Sr.No],ts.ID,ts.Class_ID,c.Class_Name,ts.Subject_ID, s.Subject_Name,ts.Teacher_ID,t.Name FROM TeacherSubject ts inner join Class c on ts.Class_ID = c.class_ID  inner join Subject s on ts.Subject_ID = s.subject_ID inner join	Teacher t on ts.Teacher_ID = t.Teacher_ID");
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }

        protected void ddlClass_SelectedIndexChanged(object sender, EventArgs e)
        {
            string class_ID = ddlClass.SelectedValue;

            DataTable dt = fn.Fetch("Select * from Subject where Class_ID= '" + class_ID + "' ");
            ddlSubject.DataSource = dt;
            ddlSubject.DataTextField = "Subject_Name";
            ddlSubject.DataValueField = "subject_ID";
            ddlSubject.DataBind();
            ddlSubject.Items.Insert(0, "Select Subject");
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string Class_ID = ddlClass.SelectedValue;
                string Subject_ID = ddlSubject.SelectedValue;
                string Teacher_ID = ddlTeacher.SelectedValue;
                DataTable dt = fn.Fetch("select * from TeacherSubject where Class_ID = '" + Class_ID +
                    "' and Subject_ID='" + Subject_ID + "' or Teacher_ID ='" + Teacher_ID + "'");
                if (dt.Rows.Count == 0)
                {
                    string query = "Insert into TeacherSubject values ('" + Class_ID + "','" + Subject_ID + "','" + Teacher_ID + "')";
                    fn.Query(query);
                    lblMsg.Text = "Inserted Succesffully!";
                    lblMsg.CssClass = "alert  alert-success";
                    ddlClass.SelectedIndex = 0;
                    ddlSubject.SelectedIndex = 0;
                    ddlTeacher.SelectedIndex = 0;
                    GetTeacherSubject();
                }
                else
                {
                    lblMsg.Text = "Entered <b> Teacher Subject </b> already exist!";
                    lblMsg.CssClass = "alert  alert-danger";
                }
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "');</script>");
            }
        }

        protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView1.PageIndex = e.NewPageIndex;
            GetTeacherSubject();
        }

        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            GetTeacherSubject();
        }

        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {

            try
            {
                int TeacherSubjectID = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Values[0]);
                fn.Query("Delete From TeacherSubject where ID = '" + TeacherSubjectID + "' ");

                lblMsg.Text = "Teacher Subject Deleted successfully!";
                lblMsg.CssClass = "alert alert-success";
                GridView1.EditIndex = -1;
                GetTeacherSubject();
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "');</script>");
            }
        }

        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            GetTeacherSubject();
        }

        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                GridViewRow row = GridView1.Rows[e.RowIndex];
                int TeacherSubjectID = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Values[0]);
                string Class_ID = ((DropDownList)GridView1.Rows[e.RowIndex].Cells[2].FindControl("ddlClassGv")).SelectedValue;
                string Subject_ID = ((DropDownList)GridView1.Rows[e.RowIndex].Cells[2].FindControl("ddlSubjectGv")).SelectedValue;
                string Teacher_ID = ((DropDownList)GridView1.Rows[e.RowIndex].Cells[2].FindControl("ddlTeacherGv")).SelectedValue;

                fn.Query(@"Update TeacherSubject set Class_ID = '" + Class_ID + "' ,Subject_ID ='" + Subject_ID + "' , Teacher_ID ='" + Teacher_ID +
                    "' where ID = '" + TeacherSubjectID + "' ");
                lblMsg.Text = "Record Updated Succesffully!";
                lblMsg.CssClass = "alert  alert-success";
                GridView1.EditIndex = -1;
                GetTeacherSubject();
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "');</script>");
            }

        }
       

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList ddlClassSelected = (DropDownList)sender;
            GridViewRow row = (GridViewRow)ddlClassSelected.NamingContainer;
            if (row != null)
            {
                if ((row.RowState & DataControlRowState.Edit) > 0)
                {
                    DropDownList ddlSubjectGv = (DropDownList)row.FindControl("ddlSubjectGv");
                    DataTable dt = fn.Fetch("Select * from Subject where Class_ID = '" + ddlClassSelected.SelectedValue + "'");
                    ddlSubjectGv.DataSource = dt;
                    ddlSubjectGv.DataTextField = "Subject_Name";
                    ddlSubjectGv.DataValueField = "Subject_ID";
                    ddlSubjectGv.DataBind();

                }
            }
        }

        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if(e.Row.RowType == DataControlRowType.DataRow) 
            {
                if ((e.Row.RowState & DataControlRowState.Edit) > 0)
                {
                    DropDownList ddlClass = (DropDownList)e.Row.FindControl("ddlClassGv");
                    DropDownList ddlSubject = (DropDownList)e.Row.FindControl("ddlSubjectGv");
                    DataTable dt = fn.Fetch("Select * from Subject where Class_ID = '" + ddlClass.SelectedValue + "'");
                    ddlSubject.DataSource = dt;
                    ddlSubject.DataTextField = "Subject_Name";
                    ddlSubject.DataValueField = "Subject_ID";
                    ddlSubject.DataBind();
                    //ddlSubject.Items.Insert(0, " Select Subject");
                }

            }
        }
    }
}