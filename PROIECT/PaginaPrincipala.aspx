<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PaginaPrincipala.aspx.cs" Inherits="PROIECT.PaginaPrincipala" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Pagina Principală</title>
    <style>
        body {
            font-family: Arial, sans-serif;
            background-color: #f5f5f5;
            margin: 0;
            padding: 40px 0;
        }

        .container {
            max-width: 900px;
            margin: 0 auto;
            background: white;
            padding: 40px;
            border-radius: 10px;
            text-align: center;
            box-shadow: 0 3px 6px rgba(0,0,0,0.15);
        }

        h1 {
            color: #333;
            border-bottom: 2px solid #4CAF50;
            padding-bottom: 10px;
            margin-bottom: 30px;
        }

        .btn-menu {
            display: block;
            width: 100%;
            padding: 15px;
            margin: 15px 0;
            border: none;
            border-radius: 6px;
            font-size: 18px;
            font-weight: bold;
            cursor: pointer;
            transition: 0.2s ease;
        }

        #Button1 {
            background-color: #4CAF50;
            color: white;
        }
        #Button1:hover {
            background-color: #45a049;
        }

        #Button2 {
            background-color: #2196F3;
            color: white;
        }
        #Button2:hover {
            background-color: #0b7dda;
        }

        #Button3 {
            background-color: #FF9800;
            color: white;
        }
        #Button3:hover {
            background-color: #e68a00;
        }
    </style>
</head>

<body>
    <form id="form1" runat="server">
        <div class="container">
            <h1>Meniu Principal</h1>

            <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Adaugă Înregistrare" CssClass="btn-menu" />
            <asp:Button ID="Button2" runat="server" OnClick="Button2_Click" Text="Adaugă Film" CssClass="btn-menu" />
            <asp:Button ID="Button3" runat="server" OnClick="Button3_Click" Text="Adaugă Audiții" CssClass="btn-menu" />
        </div>
    </form>
</body>
</html>
