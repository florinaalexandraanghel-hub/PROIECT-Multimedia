using iTextSharp.text;
using iTextSharp.text.pdf;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PROIECT
{
    public partial class AdaugareFilm : System.Web.UI.Page
    {
        private string cons = "User ID=STUD_ANGHELF; Password=student; Data Source=(DESCRIPTION=" +
            "(ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST=37.120.249.41)(PORT=1521)))" +
            "(CONNECT_DATA=(SERVER=DEDICATED)(SERVICE_NAME=orcls)));";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                PanelDetaliiLocatie.Visible = false;
            }
        }

        protected void ButtonBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("PaginaPrincipala.aspx");
        }

        // ========== LOCAȚII ==========
        protected void ButtonCautaLocatii_Click(object sender, EventArgs e)
        {
            if (!FileUploadLocatie.HasFile)
            {
                Response.Write("<script>alert('Selectați o imagine pentru a căuta locații similare.');</script>");
                return;
            }

            byte[] imgData = FileUploadLocatie.FileBytes;

            using (OracleConnection conn = new OracleConnection(cons))
            {
                conn.Open();

                OracleCommand cmd = new OracleCommand("ps_top_locatii_similare", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("fis", OracleDbType.Blob).Value = imgData;
                cmd.Parameters.Add("cculoare", OracleDbType.Decimal).Value = 1;
                cmd.Parameters.Add("ctextura", OracleDbType.Decimal).Value = 1;
                cmd.Parameters.Add("cforma", OracleDbType.Decimal).Value = 1;
                cmd.Parameters.Add("clocatie", OracleDbType.Decimal).Value = 1;

                OracleParameter p_cursor = new OracleParameter("p_cursor", OracleDbType.RefCursor);
                p_cursor.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(p_cursor);

                OracleDataAdapter da = new OracleDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    dt.Columns.Add("IMAGINE_BASE64", typeof(string));

                    foreach (DataRow row in dt.Rows)
                    {
                        int idLocatie = Convert.ToInt32(row["ID_LOCATIE"]);
                        string base64Image = GetLocatieImageBase64(idLocatie);
                        row["IMAGINE_BASE64"] = base64Image;
                    }

                    // ✅ Păstrează DataTable-ul în ViewState
                    ViewState["LocatiiDT"] = dt;

                    RepeaterLocatii.DataSource = dt;
                    RepeaterLocatii.DataBind();

                    PanelGalerieLocatii.Visible = true;
                }
                else
                {
                    Response.Write("<script>alert('Nu s-au găsit locații similare.');</script>");
                }
            }
        }

        protected void RepeaterLocatii_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "SelectLocatie")
            {
                int idLocatie = Convert.ToInt32(e.CommandArgument);
                ViewState["IdLocatieSelectata"] = idLocatie;

                using (OracleConnection conn = new OracleConnection(cons))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand("ps_get_locatie", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("p_id_locatie", OracleDbType.Int32).Value = idLocatie;

                        OracleParameter cursorParam = new OracleParameter("p_cursor", OracleDbType.RefCursor);
                        cursorParam.Direction = ParameterDirection.Output;
                        cmd.Parameters.Add(cursorParam);

                        OracleDataAdapter da = new OracleDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        if (dt.Rows.Count > 0)
                        {
                            DataRow row = dt.Rows[0];
                            PanelDetaliiLocatie.Visible = true;
                            LabelDetalii.Text = $"<strong>Locație: {row["DENUMIRE_LOCATIE"]}</strong><br />" +
                                                $"Localitate: {row["LOCALITATE"]}<br />" +
                                                $"Țara: {row["TARA"]}";
                        }
                    }
                }

                // ✅ Nu mai apela ButtonCautaLocatii_Click aici
                // În schimb, rebind repeater folosind DataTable-ul păstrat în ViewState
                if (ViewState["LocatiiDT"] != null)
                {
                    RepeaterLocatii.DataSource = ViewState["LocatiiDT"];
                    RepeaterLocatii.DataBind();
                }
            }
        }

        // ========== ACTORI ==========
        protected void Button1_Click(object sender, EventArgs e)
        {
            string culoareOchi = TextBox3.Text.Trim();
            string culoarePar = TextBox4.Text.Trim();
            double inaltimeVal;

            if (!double.TryParse(TextBox2.Text.Trim(), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out inaltimeVal))
            {
                Response.Write("<script>alert('Înălțimea nu este validă!');</script>");
                return;
            }

            using (OracleConnection conn = new OracleConnection(cons))
            {
                conn.Open();
                using (OracleCommand cmd = new OracleCommand("ps_actori_similari", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("p_culoare_ochi", OracleDbType.Varchar2).Value = string.IsNullOrEmpty(culoareOchi) ? (object)DBNull.Value : culoareOchi;
                    cmd.Parameters.Add("p_culoare_par", OracleDbType.Varchar2).Value = string.IsNullOrEmpty(culoarePar) ? (object)DBNull.Value : culoarePar;
                    cmd.Parameters.Add("p_inaltime", OracleDbType.Decimal).Value = inaltimeVal;

                    OracleParameter cursorParam = new OracleParameter("p_cursor", OracleDbType.RefCursor);
                    cursorParam.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(cursorParam);

                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        // Adaugă coloana pentru imaginea Base64
                        dt.Columns.Add("IMAGINE_BASE64", typeof(string));

                        foreach (DataRow row in dt.Rows)
                        {
                            int idActor = Convert.ToInt32(row["ID_ACTOR"]);
                            string base64Image = GetActorImageBase64(idActor);
                            row["IMAGINE_BASE64"] = base64Image;
                        }

                        RepeaterActori.DataSource = dt;
                        RepeaterActori.DataBind();

                        // PANEL GALERIE ACTORI DEVINE VIZIBIL
                        PanelGalerieActori.Visible = true;
                    }
                    else
                    {
                        Response.Write("<script>alert('Nu s-au găsit actori similari!');</script>");
                        PanelGalerieActori.Visible = false;
                    }
                }
            }
        }


        protected void RepeaterActori_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "SelectActor")
            {
                int idActor = Convert.ToInt32(e.CommandArgument);
                ViewState["IdActorSelectat"] = idActor;

                using (OracleConnection conn = new OracleConnection(cons))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(
                        "SELECT NUME, DATA_NASTERE, ETNIE, AN_DEBUT, CULOARE_OCHI, CULOARE_PAR, INALTIME " +
                        "FROM ACTORI WHERE ID_ACTOR = :id", conn))
                    {
                        cmd.Parameters.Add("id", OracleDbType.Int32).Value = idActor;

                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                PanelDetaliiLocatie.Visible = true;
                                LabelDetalii.Text = $"<strong>Actor: {reader["NUME"]}</strong><br />" +
                                                  $"Data nașterii: {reader["DATA_NASTERE"]}<br />" +
                                                  $"Etnie: {reader["ETNIE"]}<br />" +
                                                  $"An debut: {reader["AN_DEBUT"]}<br />" +
                                                  $"Culoare ochi: {reader["CULOARE_OCHI"]}<br />" +
                                                  $"Culoare păr: {reader["CULOARE_PAR"]}<br />" +
                                                  $"Înălțime: {reader["INALTIME"]} cm";
                            }
                        }
                    }
                }

                // Re-bind pentru a arăta selecția vizuală
                Button1_Click(null, null);
            }
        }

        // ========== FUNCȚII PENTRU IMAGINI BASE64 ==========
        private string GetLocatieImageBase64(int idLocatie)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(cons))
                {
                    conn.Open();
                    OracleCommand cmd = new OracleCommand("ps_afisare_locatie", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("vid", OracleDbType.Int32).Value = idLocatie;
                    OracleParameter blobParam = new OracleParameter("flux", OracleDbType.Blob);
                    blobParam.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(blobParam);

                    cmd.ExecuteScalar();

                    if (blobParam.Value != DBNull.Value)
                    {
                        byte[] blob = new byte[((OracleBlob)blobParam.Value).Length];
                        ((OracleBlob)blobParam.Value).Read(blob, 0, blob.Length);
                        string myimg = Convert.ToBase64String(blob, 0, blob.Length);
                        return "data:image/jpeg;base64," + myimg;
                    }
                }
            }
            catch (Exception ex)
            {
                // Log error
                System.Diagnostics.Debug.WriteLine("Eroare la încărcarea imaginii locație: " + ex.Message);
            }
            return "data:image/gif;base64,R0lGODlhAQABAIAAAAAAAP///yH5BAEAAAAALAAAAAABAAEAAAIBRAA7"; // pixel transparent
        }

        private string GetActorImageBase64(int idActor)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(cons))
                {
                    conn.Open();
                    OracleCommand cmd = new OracleCommand("ps_afisare_actor", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("vid", OracleDbType.Int32).Value = idActor;
                    OracleParameter blobParam = new OracleParameter("flux", OracleDbType.Blob);
                    blobParam.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(blobParam);

                    cmd.ExecuteScalar();

                    if (blobParam.Value != DBNull.Value)
                    {
                        byte[] blob = new byte[((OracleBlob)blobParam.Value).Length];
                        ((OracleBlob)blobParam.Value).Read(blob, 0, blob.Length);
                        string myimg = Convert.ToBase64String(blob, 0, blob.Length);
                        return "data:image/jpeg;base64," + myimg;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Eroare la încărcarea imaginii actor: " + ex.Message);
            }
            return "data:image/gif;base64,R0lGODlhAQABAIAAAAAAAP///yH5BAEAAAAALAAAAAABAAEAAAIBRAA7"; // pixel transparent
        }

        // ========== SALVARE FILM ==========
        protected void ButtonSalveazaFilm_Click(object sender, EventArgs e)
        {
            if (ViewState["IdLocatieSelectata"] == null)
            {
                Response.Write("<script>alert('Selectați o locație pentru film!');</script>");
                return;
            }

            if (ViewState["IdActorSelectat"] == null)
            {
                Response.Write("<script>alert('Selectați un actor pentru film!');</script>");
                return;
            }

            int idLocatie = Convert.ToInt32(ViewState["IdLocatieSelectata"]);
            int idActor = Convert.ToInt32(ViewState["IdActorSelectat"]);

            string denumireFilm = TextBoxNumeFilm.Text.Trim();
            string perioada = TextBox1.Text.Trim();
            string rol = TextBox5.Text.Trim();

            int anIncepere;
            if (!int.TryParse(TextBoxPerioada.Text.Trim(), out anIncepere))
            {
                Response.Write("<script>alert('Anul de începere nu este valid!');</script>");
                return;
            }

            if (string.IsNullOrEmpty(denumireFilm))
            {
                Response.Write("<script>alert('Introduceți numele filmului!');</script>");
                return;
            }

            try
            {
                using (OracleConnection conn = new OracleConnection(cons))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand("ps_creeaza_film", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("p_denumire", OracleDbType.Varchar2).Value = denumireFilm;
                        cmd.Parameters.Add("p_an_incepere", OracleDbType.Int32).Value = anIncepere;
                        cmd.Parameters.Add("p_id_actor", OracleDbType.Int32).Value = idActor;
                        cmd.Parameters.Add("p_rol", OracleDbType.Varchar2).Value = rol;
                        cmd.Parameters.Add("p_id_locatie", OracleDbType.Int32).Value = idLocatie;
                        cmd.Parameters.Add("p_perioada", OracleDbType.Varchar2).Value = perioada;

                        OracleParameter paramIdFilm = new OracleParameter("p_id_film", OracleDbType.Int32);
                        paramIdFilm.Direction = ParameterDirection.Output;
                        cmd.Parameters.Add(paramIdFilm);

                        cmd.ExecuteNonQuery();

                        int idFilm = Convert.ToInt32(paramIdFilm.Value.ToString());
                        Response.Write($"<script>alert('Film creat cu succes! ID: {idFilm}');</script>");

                        ViewState["IdActorSelectat"] = null;
                        ViewState["IdLocatieSelectata"] = null;
                    }
                }
            }
            catch (Exception ex)
            {
                Response.Write($"<script>alert('Eroare: {ex.Message}');</script>");
            }
        }

        // ========== EXPORT PDF ==========
        protected void ButtonExportPDF_Click(object sender, EventArgs e)
        {
            try
            {
                if (ViewState["IdLocatieSelectata"] == null)
                {
                    Response.Write("<script>alert('Selectați mai întâi o locație.');</script>");
                    return;
                }

                if (ViewState["IdActorSelectat"] == null)
                {
                    Response.Write("<script>alert('Selectați mai întâi un actor.');</script>");
                    return;
                }

                // Preluăm detalii locație din DataTable stocat în ViewState
                string locatieText = "";
                if (ViewState["LocatiiDT"] != null)
                {
                    DataTable dt = (DataTable)ViewState["LocatiiDT"];
                    int idLocatie = Convert.ToInt32(ViewState["IdLocatieSelectata"]);
                    DataRow[] rows = dt.Select("ID_LOCATIE = " + idLocatie);
                    if (rows.Length > 0)
                    {
                        DataRow row = rows[0];
                        locatieText = $"Locație: {row["DENUMIRE_LOCATIE"]}\n" +
                                      $"Localitate: {row["LOCALITATE"]}\n" +
                                      $"Tara: {row["TARA"]}";
                    }
                }

                // Detalii actor
                string actorText = "";
                if (ViewState["IdActorSelectat"] != null)
                {
                    int idActor = Convert.ToInt32(ViewState["IdActorSelectat"]);
                    using (OracleConnection conn = new OracleConnection(cons))
                    {
                        conn.Open();
                        using (OracleCommand cmd = new OracleCommand(
                            "SELECT NUME, DATA_NASTERE, ETNIE, AN_DEBUT, CULOARE_OCHI, CULOARE_PAR, INALTIME " +
                            "FROM ACTORI WHERE ID_ACTOR = :id", conn))
                        {
                            cmd.Parameters.Add("id", OracleDbType.Int32).Value = idActor;
                            using (OracleDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    actorText = $"Actor: {reader["NUME"]}\n" +
                                                $"Data nasterii: {reader["DATA_NASTERE"]}\n" +
                                                $"Etnie: {reader["ETNIE"]}\n" +
                                                $"An debut: {reader["AN_DEBUT"]}\n" +
                                                $"Culoare ochi: {reader["CULOARE_OCHI"]}\n" +
                                                $"Culoare par: {reader["CULOARE_PAR"]}\n" +
                                                $"Înaltime: {reader["INALTIME"]} cm";
                                }
                            }
                        }
                    }
                }

                string numeFilm = TextBoxNumeFilm.Text.Trim();
                string perioada = TextBoxPerioada.Text.Trim();

                using (MemoryStream ms = new MemoryStream())
                {
                    Document doc = new Document(PageSize.A4, 36, 36, 36, 36);
                    PdfWriter.GetInstance(doc, ms);
                    doc.Open();

                    var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
                    var sectionFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12);
                    var normalFont = FontFactory.GetFont(FontFactory.HELVETICA, 11);

                    doc.Add(new Paragraph("DETALII FILM", titleFont) { Alignment = Element.ALIGN_CENTER });
                    doc.Add(new Paragraph(" "));

                    doc.Add(new Paragraph("FILM", sectionFont));
                    doc.Add(new Paragraph($"Nume Film: {numeFilm}", normalFont));
                    doc.Add(new Paragraph($"An începere filmări: {perioada}", normalFont));
                    doc.Add(new Paragraph(" "));

                    doc.Add(new Paragraph("DETALII LOCAȚIE", sectionFont));
                    doc.Add(new Paragraph(locatieText, normalFont));
                    doc.Add(new Paragraph(" "));

                    doc.Add(new Paragraph("DETALII ACTOR", sectionFont));
                    doc.Add(new Paragraph(actorText, normalFont));

                    doc.Close();

                    byte[] bytes = ms.ToArray();
                    Response.Clear();
                    Response.ContentType = "application/pdf";
                    Response.AddHeader("Content-Disposition", "attachment; filename=DetaliiFilm.pdf");
                    Response.OutputStream.Write(bytes, 0, bytes.Length);
                    Response.Flush();
                    Response.End();
                }
            }
            catch (ThreadAbortException)
            {
                // Ignorăm
            }
            catch (Exception ex)
            {
                Response.Write($"<script>alert('Eroare la generare PDF: {HttpUtility.JavaScriptStringEncode(ex.Message)}');</script>");
            }
        }

    }
}