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
    public partial class ClassFees : System.Web.UI.Page
    {
        Commonfnx fn = new Commonfnx();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                GetClass();
                GetFees();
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

                if (string.IsNullOrWhiteSpace(txtFeeAmounts.Text) || !int.TryParse(txtFeeAmounts.Text.Trim(), out int feeAmount))
                {
                    lblMsg.Text = "Invalid fee amount.";
                    lblMsg.CssClass = "alert alert-danger";
                    return;
                }

                string classVal = ddlClass.SelectedItem.Text;
                DataTable dt = fn.Fetch("select * from Fees where Class_ID = '" + ddlClass.SelectedItem.Value + "'");

                if (dt.Rows.Count == 0)
                {
                    string query = "Insert into Fees (Class_ID, Fees_Amount) values ('" + ddlClass.SelectedItem.Value + "', '" + feeAmount + "')";
                    fn.Query(query);
                    lblMsg.Text = "Inserted successfully!";
                    lblMsg.CssClass = "alert alert-success";
                    ddlClass.SelectedIndex = 0;
                    txtFeeAmounts.Text = string.Empty;
                    GetFees();
                }
                else
                {
                    lblMsg.Text = $"Entered fees already exist for <b>'{classVal}'</b>!";
                    lblMsg.CssClass = "alert alert-danger";
                }
            }
            catch (Exception ex)
            {
                lblMsg.Text = $"Error: {ex.Message}";
                lblMsg.CssClass = "alert alert-danger";
            }
        }


        private void GetFees()
        {
            DataTable dt = fn.Fetch(@"select Row_NUMBER() over(Order by (Select 1)) as [Sr.No],f.Fees_ID,f.Class_ID,c.Class_Name,f.Fees_Amount from Fees f inner join Class c on c.class_ID=f.Class_ID");
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }


        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            GetFees(); 
        }


        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {

            try {
                int Fee_Id = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Values[0]);
                fn.Query("Delete From Fees where Fees_ID = '" + Fee_Id + "' ");

                lblMsg.Text = "Fees Deleted successfully!";
                lblMsg.CssClass = "alert  alert-success";
                GridView1.EditIndex = -1;
                GetFees();
            }
            catch (Exception ex) {
                Response.Write("<script>alert('" + ex.Message + "');</script>");
            }
        }

        protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView1.PageIndex = e.NewPageIndex;
            GetFees();
        }
        protected void ddlClass_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Add the logic for what should happen when the selection changes in ddlClass
            lblMsg.Text = "Selected Class: " + ddlClass.SelectedItem.Text;
            lblMsg.CssClass = "alert alert-info";
        }


        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex; 
            GetFees(); 
        }


        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                
                GridViewRow row = GridView1.Rows[e.RowIndex];

               
                int Fee_Id = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Values[0]);
                TextBox txtFeeAmount = (TextBox)row.FindControl("TextBox1");
                if (txtFeeAmount == null || string.IsNullOrWhiteSpace(txtFeeAmount.Text))
                {
                    lblMsg.Text = "Fee amount cannot be empty.";
                    lblMsg.CssClass = "alert alert-danger";
                    return;
                }

                if (!int.TryParse(txtFeeAmount.Text.Trim(), out int feeAmount))
                {
                    lblMsg.Text = "Invalid fee amount.";
                    lblMsg.CssClass = "alert alert-danger";
                    return;
                }


                string query = $"Update Fees set Fees_Amount = '{feeAmount}' where Fees_ID = '{Fee_Id}'";
                fn.Query(query);

                GridView1.EditIndex = -1;
                GetFees();

                lblMsg.Text = "Fees updated successfully!";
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