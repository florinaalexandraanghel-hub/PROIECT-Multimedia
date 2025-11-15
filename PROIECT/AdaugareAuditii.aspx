<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdaugareAuditii.aspx.cs" Inherits="PROIECT.AdaugareAuditii" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Adăugare Audiție</title>
    <style>
        body {
            font-family: Arial, sans-serif;
            margin: 20px;
            background-color: #f5f5f5;
        }
        .container {
            max-width: 1200px;
            margin: 0 auto;
            background-color: white;
            padding: 20px;
            border-radius: 8px;
            box-shadow: 0 2px 4px rgba(0,0,0,0.1);
        }
        h2 {
            color: #333;
            border-bottom: 2px solid #4CAF50;
            padding-bottom: 10px;
        }
        .form-row {
            display: flex;
            gap: 30px;
            margin-top: 20px;
        }
        .left-panel {
            flex: 1;
            min-width: 400px;
        }
        .right-panel {
            flex: 1;
            min-width: 400px;
        }
        .form-group {
            margin-bottom: 20px;
        }
        .form-group label {
            display: block;
            font-weight: bold;
            margin-bottom: 5px;
            color: #555;
        }
        .form-group select,
        .form-group textarea,
        .form-group input[type="file"] {
            width: 100%;
            padding: 8px;
            border: 1px solid #ddd;
            border-radius: 4px;
            font-size: 14px;
        }
        .form-group textarea {
            resize: vertical;
            min-height: 80px;
        }
        .video-container {
            border: 2px dashed #ddd;
            border-radius: 8px;
            padding: 20px;
            text-align: center;
            background-color: #fafafa;
            min-height: 400px;
            display: flex;
            align-items: center;
            justify-content: center;
        }
        .video-container video {
            max-width: 100%;
            border-radius: 8px;
            box-shadow: 0 2px 8px rgba(0,0,0,0.2);
        }
        .video-placeholder {
            color: #999;
            font-size: 16px;
        }
        .status-section {
            margin-top: 20px;
            padding: 15px;
            background-color: #f9f9f9;
            border-radius: 6px;
            border: 1px solid #e0e0e0;
        }
        .status-section label {
            font-weight: bold;
            display: block;
            margin-bottom: 10px;
            color: #333;
        }
        .radio-group {
            display: flex;
            gap: 20px;
            margin-bottom: 15px;
        }
        .radio-group label {
            font-weight: normal;
            display: flex;
            align-items: center;
            gap: 5px;
        }
        .btn-primary {
            background-color: #4CAF50;
            color: white;
            padding: 12px 30px;
            border: none;
            border-radius: 4px;
            cursor: pointer;
            font-size: 16px;
            font-weight: bold;
            width: 100%;
            margin-top: 10px;
        }
        .btn-primary:hover {
            background-color: #45a049;
        }
        .btn-secondary {
            background-color: #2196F3;
            color: white;
            padding: 10px 20px;
            border: none;
            border-radius: 4px;
            cursor: pointer;
            font-size: 14px;
            margin-top: 10px;
        }
        .btn-secondary:hover {
            background-color: #0b7dda;
        }
        .alert {
            padding: 10px;
            margin-bottom: 15px;
            border-radius: 4px;
        }
        .alert-info {
            background-color: #e3f2fd;
            color: #1976d2;
            border: 1px solid #90caf9;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server" enctype="multipart/form-data">
        <div class="container">
            <h2> Adăugare Audiție Video</h2>
            
            <div class="form-row">
                <!-- Panoul din stânga - Formular -->
                <div class="left-panel">
                    <div class="form-group">
                        <label for="DropDownListFilme">Selectează Film:</label>
                        <asp:DropDownList ID="DropDownListFilme" runat="server" AutoPostBack="True" 
                            OnSelectedIndexChanged="DropDownListFilme_SelectedIndexChanged">
                        </asp:DropDownList>
                    </div>

                    <asp:Panel ID="PanelUploadVideo" runat="server" Visible="False">
                        <div class="form-group">
                            <label for="DropDownListActori">Selectează Actor din Echipă:</label>
                            <asp:DropDownList ID="DropDownListActori" runat="server">
                            </asp:DropDownList>
                        </div>

                        <div class="form-group">
                            <label for="FileUploadVideo">Material Video (MP4/AVI/MOV):</label>
                            <asp:FileUpload ID="FileUploadVideo" runat="server" accept="video/*" 
                                onchange="previewVideo(this);" />
                            <asp:Button ID="ButtonPreview" runat="server" Text="Preview Video" 
                                CssClass="btn-secondary" OnClick="ButtonPreview_Click" />
                        </div>

                        <div class="form-group">
                            <label for="TextBoxObservatii">Observații:</label>
                            <asp:TextBox ID="TextBoxObservatii" runat="server" TextMode="MultiLine" 
                                Rows="4" placeholder="Adaugă observații despre audiție..."></asp:TextBox>
                        </div>

                        <div class="status-section">
                            <label>Status Audiție:</label>
                            <div class="radio-group">
                                <label>
                                    <asp:RadioButton ID="RadioButtonAsteptare" runat="server" 
                                        GroupName="StatusAuditie" Checked="True" />
                                    În Așteptare
                                </label>
                                <label>
                                    <asp:RadioButton ID="RadioButtonAcceptat" runat="server" 
                                        GroupName="StatusAuditie" />
                                    Acceptat
                                </label>
                                <label>
                                    <asp:RadioButton ID="RadioButtonRespins" runat="server" 
                                        GroupName="StatusAuditie" />
                                    Respins
                                </label>
                            </div>
                        </div>

                        <asp:Button ID="ButtonSalveazaAuditie" runat="server" Text="💾 Salvează Audiția" 
                            CssClass="btn-primary" OnClick="ButtonSalveazaAuditie_Click" />
                    </asp:Panel>
                </div>

                <!-- Panoul din dreapta - Preview Video -->
                <div class="right-panel">
                    <asp:Panel ID="PanelVideo" runat="server" Visible="False">
                        <div class="video-container">
                            <asp:Literal ID="LiteralVideo" runat="server"></asp:Literal>
                        </div>
                    </asp:Panel>
                    
                    <asp:Panel ID="PanelPlaceholder" runat="server" Visible="True">
                        <div class="video-container">
                            <div class="video-placeholder">
                                <p></p>
                                <p>Video-ul va fi afișat aici</p>
                                <p style="font-size: 12px; margin-top: 10px;">
                                    Selectează un fișier video și apasă "Preview Video"
                                </p>
                            </div>
                        </div>
                    </asp:Panel>
                </div>
            </div>

            <asp:Panel ID="PanelSuccess" runat="server" Visible="False" CssClass="alert alert-info" 
                style="margin-top: 20px;">
                <asp:Label ID="LabelSuccess" runat="server"></asp:Label>
            </asp:Panel>
        </div>
    </form>

    <script type="text/javascript">
        function previewVideo(input) {
            if (input.files && input.files[0]) {
                var reader = new FileReader();
                reader.onload = function (e) {
                    // Poți adăuga preview client-side dacă vrei
                    console.log('Video selectat:', input.files[0].name);
                }
                reader.readAsDataURL(input.files[0]);
            }
        }
    </script>
</body>
</html>