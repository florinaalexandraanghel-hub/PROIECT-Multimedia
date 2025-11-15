<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdaugareFilm.aspx.cs" Inherits="PROIECT.AdaugareFilm" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Adăugare Film</title>

    <style>
        body {
            font-family: Arial, sans-serif;
            background-color: #f5f5f5;
            margin: 0;
            padding: 40px 0;
        }

        .container {
            max-width: 1200px;
            margin: 0 auto;
            background: white;
            padding: 30px;
            border-radius: 8px;
            box-shadow: 0 2px 6px rgba(0,0,0,0.15);
        }

        h2 {
            color: #333;
            border-bottom: 2px solid #4CAF50;
            padding-bottom: 10px;
            margin-bottom: 25px;
        }

        .section {
            margin-bottom: 30px;
            background: #fafafa;
            padding: 15px 20px;
            border-radius: 6px;
            border: 1px solid #e0e0e0;
        }

        label {
            font-weight: bold;
            display: inline-block;
            margin-bottom: 5px;
            color: #555;
        }

        input[type="text"],
        input[type="file"],
        select,
        .aspNetDisabled {
            width: 100%;
            max-width: 400px;
            padding: 8px;
            border: 1px solid #ddd;
            border-radius: 4px;
            font-size: 14px;
        }

        .btn {
            display: inline-block;
            padding: 10px 22px;
            font-size: 15px;
            border: none;
            border-radius: 5px;
            cursor: pointer;
            margin-top: 10px;
            font-weight: bold;
        }

        #ButtonBack {
            background-color: #777;
            color: white;
            margin-bottom: 20px;
        }
        #ButtonBack:hover { background-color: #5b5b5b; }

        #ButtonCautaLocatii {
            background-color: #2196F3;
            color: white;
        }
        #ButtonCautaLocatii:hover { background-color: #0b7dda; }

        #Button1 {
            background-color: #FF9800;
            color: white;
        }
        #Button1:hover { background-color: #e08900; }

        #ButtonSalveazaFilm {
            background-color: #4CAF50;
            color: white;
        }
        #ButtonSalveazaFilm:hover { background-color: #45a049; }

        /* GALERIE POZE */
        .gallery {
    display: grid;
    grid-template-columns: repeat(auto-fill, minmax(200px, 1fr));
    gap: 20px;
    margin-top: 20px;
}

.gallery-item {
    width: 100%;
    height: 250px;
    object-fit: cover;
    border: 3px solid transparent;
    border-radius: 8px;
    cursor: pointer;
    transition: all 0.3s ease;
}

.gallery-item.selected {
    border-color: #4CAF50;
}


        .gallery-item:hover {
            transform: translateY(-5px);
            box-shadow: 0 5px 20px rgba(0,0,0,0.2);
            border-color: #2196F3;
        }

        .gallery-item.selected {
            border-color: #4CAF50;
            box-shadow: 0 0 0 3px rgba(76, 175, 80, 0.3);
        }

        .gallery-item img {
            width: 100%;
            height: 250px;
            object-fit: cover;
            display: block;
        }

        .gallery-item .info {
            padding: 10px;
            background: rgba(0,0,0,0.7);
            color: white;
            font-size: 12px;
            text-align: center;
        }

        .no-results {
            text-align: center;
            padding: 40px;
            color: #999;
            font-style: italic;
        }
    </style>
</head>

<body>
    <form id="form1" runat="server" enctype="multipart/form-data">
        <div class="container">

            <asp:Button ID="ButtonBack" runat="server" Text="<-" CssClass="btn" OnClick="ButtonBack_Click" />

            <h2>Adăugare Film</h2>

            <!-- POZA LOCAȚIE -->
            <div class="section">
                <label for="FileUploadLocatie">Poza Locație:</label><br />
                <asp:FileUpload ID="FileUploadLocatie" runat="server" />
                <br />
                <asp:Button ID="ButtonCautaLocatii" runat="server" Text="Caută Locații Similare" CssClass="btn" OnClick="ButtonCautaLocatii_Click" />

                <!-- GALERIE LOCAȚII -->
                <!-- GALERIE LOCAȚII -->
<asp:Panel ID="PanelGalerieLocatii" runat="server" Visible="false">
    <div class="gallery">
        <asp:Repeater ID="RepeaterLocatii" runat="server" OnItemCommand="RepeaterLocatii_ItemCommand">
            <ItemTemplate>
                <asp:ImageButton 
                    ID="ImageButtonLocatie" 
                    runat="server" 
                    CommandName="SelectLocatie" 
                    CommandArgument='<%# Eval("ID_LOCATIE") %>'
                    ImageUrl='<%# Eval("IMAGINE_BASE64") %>'
                    CssClass='<%# "gallery-item" + (ViewState["IdLocatieSelectata"] != null && Convert.ToInt32(ViewState["IdLocatieSelectata"]) == Convert.ToInt32(Eval("ID_LOCATIE")) ? " selected" : "") %>' />
            </ItemTemplate>
        </asp:Repeater>
    </div>
</asp:Panel>

                <br />
                <label>Zile petrecute la locație:</label><br />
                <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
            </div>

            <!-- PANEL DETALII LOCAȚIE SELECTATĂ -->
            <asp:Panel ID="PanelDetaliiLocatie" runat="server" Style="display:none;" CssClass="section">
                <label>Locație selectată:</label><br />
                <asp:Label ID="LabelDetalii" runat="server" Text=""></asp:Label>

                <br /><br />
                <label>Poza actor la locație (opțional):</label><br />
                <asp:FileUpload ID="FileUploadPoza" runat="server" />
            </asp:Panel>

            <!-- DATE ACTOR -->
            <div class="section">
                <label>Poza actor / actriță (opțional):</label><br />
                <asp:FileUpload ID="FileUpload1" runat="server" />

                <br /><br />
                <label>Culoare ochi:</label><br />
                <asp:TextBox ID="TextBox3" runat="server"></asp:TextBox>

                <br /><br />
                <label>Culoare păr:</label><br />
                <asp:TextBox ID="TextBox4" runat="server"></asp:TextBox>

                <br /><br />
                <label>Înălțime:</label><br />
                <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>

                <br /><br />
                <label>Rol:</label><br />
                <asp:TextBox ID="TextBox5" runat="server"></asp:TextBox>
                <br />
                <asp:Button ID="Button1" runat="server" Text="Persoane similare" CssClass="btn" OnClick="Button1_Click" />

                <!-- GALERIE ACTORI -->
            <asp:Panel ID="PanelGalerieActori" runat="server" Visible="false">
    <div class="gallery">
        <asp:Repeater ID="RepeaterActori" runat="server" OnItemCommand="RepeaterActori_ItemCommand">
            <ItemTemplate>
                <asp:ImageButton 
                    ID="ImageButtonActor" 
                    runat="server" 
                    CommandName="SelectActor" 
                    CommandArgument='<%# Eval("ID_ACTOR") %>'
                    ImageUrl='<%# Eval("IMAGINE_BASE64") %>'
                    CssClass='<%# "gallery-item" + (ViewState["IdActorSelectat"] != null && Convert.ToInt32(ViewState["IdActorSelectat"]) == Convert.ToInt32(Eval("ID_ACTOR")) ? " selected" : "") %>' />
            </ItemTemplate>
        </asp:Repeater>
    </div>
</asp:Panel>
            </div>

            <!-- DATE FILM -->
            <div class="section">
                <label for="TextBoxNumeFilm">Nume Film:</label><br />
                <asp:TextBox ID="TextBoxNumeFilm" runat="server"></asp:TextBox>

                <br /><br />
                <label for="TextBoxPerioada">An începere filmări:</label><br />
                <asp:TextBox ID="TextBoxPerioada" runat="server"></asp:TextBox>

                <br /><br />
                <asp:Button ID="ButtonSalveazaFilm" runat="server" Text="Salvează Film" CssClass="btn" OnClick="ButtonSalveazaFilm_Click" />
                <asp:Button ID="ButtonExportPDF" runat="server" Text="Export PDF" CssClass="btn" OnClick="ButtonExportPDF_Click" />
            </div>

        </div>
    </form>
</body>
</html>