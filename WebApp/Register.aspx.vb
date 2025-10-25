Imports MySql.Data.MySqlClient
Imports System.Security.Cryptography
Imports System.Text

Public Class Register
    Inherits System.Web.UI.Page

    Protected Sub BtnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
        Dim username As String = txtUsername.Text.Trim()
        Dim password As String = txtPassword.Text

        ' Validation
        If username.Length < 3 Or password.Length < 6 Then
            lblMessage.Text = "Username >= 3 chars, password >= 6 chars."
            Return
        End If

        ' Hash the password (optional, depends on how her DB stores password)
        Dim passwordHash As String = GetHash(password)
        Dim connStr As String = System.Configuration.ConfigurationManager.ConnectionStrings("MyConn").ConnectionString

        Using conn As New MySqlConnection(connStr)
            conn.Open()
            ' Insert only username and password
            Dim sql As String = "INSERT INTO users (username, password) VALUES (@Username, @Password)"
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@Username", username)
                cmd.Parameters.AddWithValue("@Password", passwordHash) ' store hash

                Try
                    cmd.ExecuteNonQuery()
                    lblMessage.ForeColor = System.Drawing.Color.Green
                    lblMessage.Text = "Registration successful. You can now login."
                Catch ex As MySqlException
                    If ex.Number = 1062 Then ' Duplicate entry
                        lblMessage.Text = "Username already exists."
                    Else
                        lblMessage.Text = "Error: " & ex.Message
                    End If
                End Try
            End Using
        End Using
    End Sub

    ' Hash function
    Private Function GetHash(password As String) As String
        Using sha As SHA256 = SHA256.Create()
            Dim bytes As Byte() = Encoding.UTF8.GetBytes(password)
            Dim hash As Byte() = sha.ComputeHash(bytes)
            Return Convert.ToBase64String(hash)
        End Using
    End Function
End Class
