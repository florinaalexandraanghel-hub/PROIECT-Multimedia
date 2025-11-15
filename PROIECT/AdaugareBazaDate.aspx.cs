using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PROIECT
{
    public partial class AdaugareBazaDate : System.Web.UI.Page
    {
        string cons = "User ID=STUD_ANGHELF; Password=student; Data Source=(DESCRIPTION=" +

           "(ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST=37.120.249.41)(PORT=1521)))" +

           "(CONNECT_DATA=(SERVER=DEDICATED)(SERVICE_NAME=orcls)));";

        protected void Page_Load(object sender, EventArgs e)
        {

        }


        protected void ButonPagPrincipala1_Click(object sender, EventArgs e)
        {
            Response.Redirect("PaginaPrincipala.aspx");
        }

        protected void ButonLocatii_Click(object sender, EventArgs e)
        {
            PanelLocatii.Visible = true;
            PanelActori.Visible = false;
        }

        protected void ButonActori_Click(object sender, EventArgs e)
        {
            PanelLocatii.Visible = false;
            PanelActori.Visible = true;
        }

        protected void ButonSalvareLocatie_Click(object sender, EventArgs e)
        {
            if (FileUploadLocatii.HasFile)
            {
                try
                {
                    // Citește fișierul încărcat ca array de bytes
                    byte[] pozaBytes = FileUploadLocatii.FileBytes;

                    // Preia valorile din TextBox-uri
                    string denumire = TextBoxDenumireLocatie.Text.Trim();
                    string localitate = TextBoxLocalitate.Text.Trim();
                    string tara = TextBoxTara.Text.Trim();

                    // Folosim Oracle.ManagedDataAccess
                    using (OracleConnection conn = new OracleConnection(cons))
                    {
                        conn.Open();

                        using (OracleCommand cmd = new OracleCommand("ps_adauga_locatie", conn))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;

                            // Parametrii procedurii folosind OracleDbType
                            cmd.Parameters.Add("p_denumire", OracleDbType.Varchar2).Value = denumire;
                            cmd.Parameters.Add("p_localitate", OracleDbType.Varchar2).Value = localitate;
                            cmd.Parameters.Add("p_tara", OracleDbType.Varchar2).Value = tara;
                            cmd.Parameters.Add("p_poza", OracleDbType.Blob).Value = pozaBytes;

                            // Parametru OUT pentru ID_LOCATIE
                            OracleParameter paramId = new OracleParameter("p_id_locatie", OracleDbType.Int32);
                            paramId.Direction = ParameterDirection.Output;
                            cmd.Parameters.Add(paramId);

                            cmd.ExecuteNonQuery();

                            int idLocatieNoua = Convert.ToInt32(paramId.Value.ToString());
                            Response.Write("Locația a fost adăugată cu ID-ul: " + idLocatieNoua);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Response.Write("Eroare: " + ex.Message);
                }
            }
            else
            {
                Response.Write("Vă rugăm să selectați un fișier pentru încărcare.");
            }

        }

        protected void ButonSalvareActor_Click(object sender, EventArgs e)
        {
            if (FileUploadActor.HasFile)
            {
                try
                {
                    // Citește fișierul încărcat
                    byte[] pozaBActor = FileUploadActor.FileBytes;

                    // Preia valorile din TextBox-uri
                    string nume = TextBoxNumeActor.Text.Trim();
                    string etnie = TextBoxEtinie.Text.Trim();
                    string debut = TextBoxAnDebut.Text.Trim();
                    string culoareOchi= tbOchi.Text.Trim();
                    string culoarePar=tbPar.Text.Trim();
                    string inaltime=tbInaltime.Text.Trim(); 

                    // Convertim data nasterii în DateTime
                    DateTime dataNastere;
                    if (!DateTime.TryParse(TextBoxDataNastere.Text.Trim(), out dataNastere))
                    {
                        Response.Write("Data nasterii nu este validă!");
                        return;
                    }
                    // Convertim inaltimea din textbox în double
                    double inaltimeVal;
                    if (!double.TryParse(tbInaltime.Text.Trim(), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out inaltimeVal))
                    {
                        Response.Write("Înălțimea nu este validă!");
                        return;
                    }


                    using (OracleConnection conn = new OracleConnection(cons))
                    {
                        conn.Open();

                        using (OracleCommand cmd = new OracleCommand("ps_adauga_actor", conn))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;

                            // Parametrii procedurii
                            cmd.Parameters.Add("p_nume", OracleDbType.Varchar2).Value = nume;
                            cmd.Parameters.Add("p_data_nastere", OracleDbType.Date).Value = dataNastere;
                            cmd.Parameters.Add("p_etnie", OracleDbType.Varchar2).Value = etnie;
                            cmd.Parameters.Add("p_an_debut", OracleDbType.Int32).Value = Convert.ToInt32(debut);
                            cmd.Parameters.Add("p_poza", OracleDbType.Blob).Value = pozaBActor;
                            cmd.Parameters.Add("p_culoare_ochi", OracleDbType.Varchar2).Value = culoareOchi;
                            cmd.Parameters.Add("p_culoare_par",OracleDbType.Varchar2).Value = culoarePar;
                            cmd.Parameters.Add("p_inaltime", OracleDbType.Decimal).Value = inaltime;
                            

                            // Parametru OUT pentru ID_ACTOR
                            OracleParameter paramIdActor = new OracleParameter("p_id_actor", OracleDbType.Int32);
                            paramIdActor.Direction = ParameterDirection.Output;
                            cmd.Parameters.Add(paramIdActor);

                            cmd.ExecuteNonQuery();

                            int idActorNou = Convert.ToInt32(paramIdActor.Value.ToString());
                            Response.Write("Actorul a fost adăugat cu ID-ul: " + idActorNou);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Response.Write("Eroare: " + ex.Message);
                }
            }
            else
            {
                Response.Write("Vă rugăm să selectați o fotografie pentru actor.");
            }
        }


    }
}