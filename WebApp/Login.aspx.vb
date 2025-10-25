Imports MySql.Data.MySqlClient
Imports System.Security.Cryptography
Imports System.Text

Public Class Login
    Inherits System.Web.UI.Page

    Protected Sub BtnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim username As String = txtUser.Text.Trim()
        Dim password As String = txtPassword.Text

        ' Connection string from Web.config
        Dim connStr As String = System.Configuration.ConfigurationManager.ConnectionStrings("MyConn").ConnectionString

        Using conn As New MySqlConnection(connStr)
            conn.Open()
            ' Select user by username
            Dim sql As String = "SELECT * FROM users WHERE username=@Username"
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@Username", username)

                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        Dim storedPassword As String = reader("password").ToString()
                        ' Compare hashed password
                        If VerifyHash(password, storedPassword) Then
                            ' Save session
                            Session("UserID") = reader("id")
                            Session("Username") = reader("username")
                            Response.Redirect("Dashboard.aspx")
                        Else
                            lblError.Text = "Invalid password."
                        End If
                    Else
                        lblError.Text = "Username not found."
                    End If
                End Using
            End Using
        End Using
    End Sub

    ' Hash function (must match the one used in registration)
    Private Function VerifyHash(password As String, storedHash As String) As Boolean
        Using sha As SHA256 = SHA256.Create()
            Dim bytes As Byte() = Encoding.UTF8.GetBytes(password)
            Dim hash As Byte() = sha.ComputeHash(bytes)
            Return Convert.ToBase64String(hash) = storedHash
        End Using
    End Function
End Class
