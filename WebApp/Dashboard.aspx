
<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Dashboard.aspx.vb" Inherits="WebApp.Dashboard" %>


<!DOCTYPE html>
<html>
<head>
    <title>Dashboard</title>
    <!-- Bootstrap CSS -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>
            body {
         background-color: #b87cdd;
     }
        .card {
        border-radius: 1rem;
        box-shadow: 0 4px 10px rgba(0,0,0,0.1);
        background-color: #e6ccff; /* light purple */
        color: #000; /* text color */
    }
        .card-body {
            padding: 2rem;
        }
        .btn-logout {
            width: 150px;
        }
             footer {
   
    color: black;
    text-align: center;
    padding: 10px 0;
   margin-top: 20px; 
}
    </style>
</head>
<body>
    <form id="form1" runat="server" class="container mt-5">
        <div class="row justify-content-center">
            <div class="col-md-6">
                <div class="card text-center">
                    <div class="card-body">
                        <h2 class="card-title mb-4">👋Welcome, <asp:Label ID="lblUsername" runat="server"></asp:Label>!</h2>
                        <p class="mb-4">You are now logged in.</p>
                        <asp:Button ID="btnLogout" runat="server" CssClass="btn btn-danger btn-logout" Text="Logout" OnClick="btnLogout_Click" />
                    </div>
                </div>
            </div>
        </div>
    </form>
<footer>
    © 2025 💜Trishyyy
</footer>
    <!-- Optional Bootstrap JS -->
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>
