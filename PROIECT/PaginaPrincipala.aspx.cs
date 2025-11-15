using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PROIECT
{
    public partial class PaginaPrincipala : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {


        }
       

        protected void Button1_Click(object sender, EventArgs e)
        {
            Response.Redirect("AdaugareBazaDate.aspx");
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            Response.Redirect("AdaugareFilm.aspx");
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            Response.Redirect("AdaugareAuditii.aspx");
        }
    }
}
