Public Class Dashboard
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        ' Check if user is logged in
        If Session("UserID") Is Nothing Then
            Response.Redirect("Login.aspx")
        Else
            ' Display username
            lblUsername.Text = Session("Username").ToString()
        End If
    End Sub

    ' Logout button click event
    Protected Sub btnLogout_Click(sender As Object, e As EventArgs)
        Session.Clear()             ' Clear all session variables
        Response.Redirect("Login.aspx")  ' Redirect to Login page
    End Sub
End Class
