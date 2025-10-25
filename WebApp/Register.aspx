<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Register.aspx.vb" Inherits="WebApp.Register" %>


<!DOCTYPE html>
<html>
<head>
    <title>Register</title>
    <!-- Bootstrap CSS -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>
      body {
            background-color:  #b87cdd;
        }

        .card {
            border-radius: 1rem;
            box-shadow: 0 4px 10px rgba(0,0,0,0.1);
        }
        .card-body {
            padding: 2rem;
        }
        .btn-purple {
            background-color: #6a0dad;  /* deep purple */
            color: white;
            border: none;
        }
        .btn-purple:hover {
            background-color: #8b2bd3;  /* lighter purple on hover */
    color: white;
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
            <div class="col-md-5">
                <div class="card">
                    <div class="card-body">
                        <h2 class="card-title mb-4 text-center">🎵Register</h2>
                        <asp:Label ID="lblMessage" runat="server" ForeColor="Red" CssClass="d-block mb-3 text-center"></asp:Label>

                        <div class="mb-3">
                            <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" Placeholder="Username"></asp:TextBox>
                        </div>
                        <div class="mb-3">
                            <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" Placeholder="Password" TextMode="Password"></asp:TextBox>
                        </div>
                        <asp:Button ID="btnRegister" runat="server" CssClass="btn btn-purple  w-100 mb-3" Text="Register" OnClick="BtnRegister_Click" />

                        <p class="mt-3 text-center">Already have an account? <a href="Login.aspx">Login</a></p>

                    </div>
                </div>
            </div>
        </div>
    </form>
     
    <footer>
        © 2025 💜Trishyyy
    </footer>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>
