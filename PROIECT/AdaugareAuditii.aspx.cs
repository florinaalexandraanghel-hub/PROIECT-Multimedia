using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PROIECT
{
    public partial class AdaugareAuditii : System.Web.UI.Page
    {
        private string cons = "User ID=STUD_ANGHELF; Password=student; Data Source=(DESCRIPTION=" +
             "(ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST=37.120.249.41)(PORT=1521)))" +
             "(CONNECT_DATA=(SERVER=DEDICATED)(SERVICE_NAME=orcls)));";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                IncarcaFilme();
            }
        }

        private void IncarcaFilme()
        {
            using (OracleConnection conn = new OracleConnection(cons))
            {
                conn.Open();
                OracleCommand cmd = new OracleCommand(
                    "SELECT id_film, denumire_film FROM FILME ORDER BY denumire_film", conn);

                OracleDataAdapter da = new OracleDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                DropDownListFilme.DataSource = dt;
                DropDownListFilme.DataTextField = "DENUMIRE_FILM";
                DropDownListFilme.DataValueField = "ID_FILM";
                DropDownListFilme.DataBind();

                DropDownListFilme.Items.Insert(0, new ListItem("-- Selectează Film --", "0"));
            }
        }

        protected void DropDownListFilme_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (DropDownListFilme.SelectedValue != "0")
            {
                int idFilm = Convert.ToInt32(DropDownListFilme.SelectedValue);
                IncarcaActoriFilm(idFilm);
                PanelUploadVideo.Visible = true;
                PanelVideo.Visible = false;
                PanelPlaceholder.Visible = true;
                PanelSuccess.Visible = false;
            }
            else
            {
                PanelUploadVideo.Visible = false;
                PanelVideo.Visible = false;
                PanelPlaceholder.Visible = true;
            }
        }

        private void IncarcaActoriFilm(int idFilm)
        {
            using (OracleConnection conn = new OracleConnection(cons))
            {
                conn.Open();
                OracleCommand cmd = new OracleCommand(@"
                    SELECT ea.id_actor, a.nume || ' - ' || ea.rol AS nume_rol
                    FROM ECHIPA_ACTORI ea
                    JOIN ACTORI a ON ea.id_actor = a.id_actor
                    WHERE ea.id_film = :id_film
                    ORDER BY a.nume", conn);

                cmd.Parameters.Add("id_film", OracleDbType.Int32).Value = idFilm;

                OracleDataAdapter da = new OracleDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                DropDownListActori.DataSource = dt;
                DropDownListActori.DataTextField = "NUME_ROL";
                DropDownListActori.DataValueField = "ID_ACTOR";
                DropDownListActori.DataBind();

                DropDownListActori.Items.Insert(0, new ListItem("-- Selectează Actor --", "0"));
            }
        }

        protected void ButtonPreview_Click(object sender, EventArgs e)
        {
            if (!FileUploadVideo.HasFile)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert",
                    "alert('Selectați un fișier video pentru preview!');", true);
                return;
            }

            try
            {
                byte[] videoBytes = FileUploadVideo.FileBytes;
                string base64Video = Convert.ToBase64String(videoBytes);

                string videoHtml = $@"
                    <video width='100%' height='auto' controls>
                        <source src='data:video/mp4;base64,{base64Video}' type='video/mp4'>
                        Browser-ul tău nu suportă tag-ul video.
                    </video>";

                LiteralVideo.Text = videoHtml;
                PanelVideo.Visible = true;
                PanelPlaceholder.Visible = false;
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert",
                    $"alert('Eroare la preview: {ex.Message}');", true);
            }
        }

        protected void ButtonSalveazaAuditie_Click(object sender, EventArgs e)
        {
            if (DropDownListFilme.SelectedValue == "0" || DropDownListActori.SelectedValue == "0")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert",
                    "alert('Selectați filmul și actorul!');", true);
                return;
            }

            if (!FileUploadVideo.HasFile)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert",
                    "alert('Selectați un fișier video!');", true);
                return;
            }

            // Verifică extensia fișierului
            string extension = System.IO.Path.GetExtension(FileUploadVideo.FileName).ToLower();
            if (extension != ".mp4" && extension != ".avi" && extension != ".mov")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert",
                    "alert('Doar fișiere MP4, AVI sau MOV sunt acceptate!');", true);
                return;
            }

            int idFilm = Convert.ToInt32(DropDownListFilme.SelectedValue);
            int idActor = Convert.ToInt32(DropDownListActori.SelectedValue);
            byte[] videoData = FileUploadVideo.FileBytes;
            string observatii = TextBoxObservatii.Text.Trim();

            // Determină statusul selectat
            string status = "IN_ASTEPTARE";
            if (RadioButtonAcceptat.Checked)
                status = "ACCEPTAT";
            else if (RadioButtonRespins.Checked)
                status = "RESPINS";

            try
            {
                using (OracleConnection conn = new OracleConnection(cons))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand("ps_adauga_auditie_cu_status", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("p_id_film", OracleDbType.Int32).Value = idFilm;
                        cmd.Parameters.Add("p_id_actor", OracleDbType.Int32).Value = idActor;
                        cmd.Parameters.Add("p_video", OracleDbType.Blob).Value = videoData;
                        cmd.Parameters.Add("p_observatii", OracleDbType.Varchar2).Value =
                            string.IsNullOrEmpty(observatii) ? (object)DBNull.Value : observatii;
                        cmd.Parameters.Add("p_status", OracleDbType.Varchar2).Value = status;

                        OracleParameter paramIdAuditie = new OracleParameter("p_id_auditie", OracleDbType.Int32);
                        paramIdAuditie.Direction = ParameterDirection.Output;
                        cmd.Parameters.Add(paramIdAuditie);

                        cmd.ExecuteNonQuery();

                        int idAuditie = Convert.ToInt32(paramIdAuditie.Value.ToString());

                        // Afișează mesaj de succes
                        PanelSuccess.Visible = true;
                        LabelSuccess.Text = $" Audiție salvată cu succes! ID: {idAuditie} | Status: {status}";

                        // Resetează formularul
                        TextBoxObservatii.Text = "";
                        RadioButtonAsteptare.Checked = true;
                        DropDownListActori.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert",
                    $"alert('Eroare: {ex.Message}');", true);
            }
        }
    }
}