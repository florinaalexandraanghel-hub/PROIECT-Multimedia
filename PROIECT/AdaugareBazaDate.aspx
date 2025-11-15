<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdaugareBazaDate.aspx.cs" Inherits="PROIECT.AdaugareBazaDate" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Adăugare Date</title>
    <style>
        body {
            font-family: Arial, sans-serif;
            background-color: #f5f5f5;
            margin: 20px;
        }
        .top-buttons {
            display: flex;
            gap: 10px;
            margin-bottom: 20px;
        }
        .top-buttons asp:Button {
            padding: 10px 20px;
            border-radius: 5px;
            border: none;
            font-weight: bold;
            cursor: pointer;
        }
        .panel {
            background-color: #fff;
            border-radius: 8px;
            box-shadow: 0 2px 5px rgba(0,0,0,0.1);
            padding: 20px;
            margin-bottom: 20px;
        }
        .panel h3 {
            margin-top: 0;
            color: #333;
            border-bottom: 2px solid #4CAF50;
            padding-bottom: 5px;
        }
        .form-group {
            margin-bottom: 15px;
        }
        .form-group label {
            font-weight: bold;
            display: block;
            margin-bottom: 5px;
        }
        .form-group input[type="text"], .form-group input[type="file"], .form-group asp:TextBox {
            width: 100%;
            padding: 8px;
            border-radius: 4px;
            border: 1px solid #ccc;
            font-size: 14px;
        }
        .btn {
            background-color: #4CAF50;
            color: white !important;
            padding: 10px 20px;
            border: none;
            border-radius: 5px;
            font-weight: bold;
            cursor: pointer;
        }
        .btn:hover {
            background-color: #45a049;
        }
        .section {
            margin-bottom: 20px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="top-buttons">
            <asp:Button ID="ButonPagPrincipala1" runat="server" OnClick="ButonPagPrincipala1_Click" Text="&lt;-" CssClass="btn"/>
            <asp:Button ID="ButonLocatii" runat="server" OnClick="ButonLocatii_Click" Text="Locatii" CssClass="btn"/>
            <asp:Button ID="ButonActori" runat="server" OnClick="ButonActori_Click" Text="Actori" CssClass="btn"/>
        </div>

        <!-- Panel Locatii -->
        <asp:Panel ID="PanelLocatii" runat="server" Visible="false" CssClass="panel">
            <h3>Locații</h3>
            <div class="form-group">
                <label for="FileUploadLocatii">Încarcă Fotografie</label>
                <asp:FileUpload ID="FileUploadLocatii" runat="server" onchange="previewLocatie(this);" />
                <asp:Image ID="ImagePreviewLocatie" runat="server" Width="150px" Height="150px" />
            </div>
            <div class="form-group">
                <label for="TextBoxDenumireLocatie">Locație</label>
                <asp:TextBox ID="TextBoxDenumireLocatie" runat="server"></asp:TextBox>
            </div>
            <div class="form-group">
                <label for="TextBoxLocalitate">Localitate</label>
                <asp:TextBox ID="TextBoxLocalitate" runat="server"></asp:TextBox>
            </div>
            <div class="form-group">
                <label for="TextBoxTara">Țară</label>
                <asp:TextBox ID="TextBoxTara" runat="server"></asp:TextBox>
            </div>
            <asp:Button ID="ButonSalvareLocatie" runat="server" OnClick="ButonSalvareLocatie_Click" Text="Salvează Locație" CssClass="btn"/>
        </asp:Panel>

        <!-- Panel Actori -->
        <asp:Panel ID="PanelActori" runat="server" Visible="false" CssClass="panel">
            <h3>Actori</h3>
            <div class="form-group">
                <label for="TextBoxNumeActor">Nume Actor</label>
                <asp:TextBox ID="TextBoxNumeActor" runat="server"></asp:TextBox>
            </div>
            <div class="form-group">
                <label for="TextBoxDataNastere">Data naștere</label>
                <asp:TextBox ID="TextBoxDataNastere" runat="server"></asp:TextBox>
            </div>
            <div class="form-group">
                <label for="TextBoxEtinie">Etnie</label>
                <asp:TextBox ID="TextBoxEtinie" runat="server"></asp:TextBox>
            </div>
            <div class="form-group">
                <label for="TextBoxAnDebut">An debut</label>
                <asp:TextBox ID="TextBoxAnDebut" runat="server"></asp:TextBox>
            </div>
            <div class="form-group">
                <label>Caracteristici fizice</label>
                <div class="form-group">
                    <label for="tbOchi">Culoare ochi</label>
                    <asp:TextBox ID="tbOchi" runat="server"></asp:TextBox>
                </div>
                <div class="form-group">
                    <label for="tbPar">Culoare păr</label>
                    <asp:TextBox ID="tbPar" runat="server"></asp:TextBox>
                </div>
                <div class="form-group">
                    <label for="tbInaltime">Înălțime</label>
                    <asp:TextBox ID="tbInaltime" runat="server"></asp:TextBox>
                </div>
                <div class="form-group">
                    <label for="FileUploadActor">Încarcă Fotografie</label>
                    <asp:FileUpload ID="FileUploadActor" runat="server" onchange="previewActor(this);" />
                    <asp:Image ID="ImagePreviewActor" runat="server" Width="150px" Height="150px" />
                </div>
                <asp:Button ID="ButonSalvareActor" runat="server" OnClick="ButonSalvareActor_Click" Text="Salvează Actor" CssClass="btn"/>
            </div>
        </asp:Panel>
    </form>

    <script type="text/javascript">
        function previewActor(input) {
            if (input.files && input.files[0]) {
                var reader = new FileReader();
                reader.onload = function (e) {
                    document.getElementById('<%= ImagePreviewActor.ClientID %>').src = e.target.result;
                }
                reader.readAsDataURL(input.files[0]);
            }
        }

        function previewLocatie(input) {
            if (input.files && input.files[0]) {
                var reader = new FileReader();
                reader.onload = function (e) {
                    document.getElementById('<%= ImagePreviewLocatie.ClientID %>').src = e.target.result;
                }
                reader.readAsDataURL(input.files[0]);
            }
        }
    </script>
</body>
</html>
