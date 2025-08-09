Imports System.Data.SqlClient

Public Class login
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Session("ClienteId") Is Nothing Then
            ' Si ya hay un cliente en sesión, redirige a la página principal
            Response.Redirect("Clientes.aspx")
        End If
    End Sub
    Protected Function VerifyClientes(clienteIn As Clientes) As Clientes
        Try
            Dim help As New DatabaseHelper()

            Dim parameters As New List(Of SqlParameter) From {
                New SqlParameter("@Email", clienteIn.Email),
                New SqlParameter("@Password", clienteIn.Password)
            }

            Dim query As String = "SELECT ClienteId, Nombre, Apellidos, Telefono, Email, Password FROM Clientes WHERE Email = @Email AND Password = @Password"

            Dim dt As DataTable = help.ExecuteQuery(query, parameters)

            If dt.Rows.Count > 0 Then
                ' Usar el método de instancia DtToClientes para mapear datos
                Dim clienteCompleto As Clientes = clienteIn.DtToClientes(dt)
                ' Guardar datos en sesión
                Session("ClienteId") = clienteCompleto.ClienteId
                Session("Nombre") = clienteCompleto.Nombre
                Session("Apellidos") = clienteCompleto.Apellidos
                Session("Telefono") = clienteCompleto.Telefono
                Session("Email") = clienteCompleto.Email
                Return clienteCompleto
            Else
                Return Nothing
            End If

        Catch ex As Exception
            ' Aquí puedes loguear el error si quieres
            Return Nothing
        End Try
    End Function

    Protected Sub btnLogin_Click(sender As Object, e As EventArgs)
        lblError.Visible = False

        Dim clienteIn As New Clientes With {
            .Email = txtEmail.Text.Trim(),
            .Password = txtPass.Text
        }

        If String.IsNullOrWhiteSpace(clienteIn.Email) OrElse String.IsNullOrWhiteSpace(clienteIn.Password) Then
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "CamposVacios",
                                                "Swal.fire('Por favor, ingrese email y contraseña.');", True)
            Exit Sub
        End If

        Dim clienteCompleto As Clientes = VerifyClientes(clienteIn)

        If clienteCompleto IsNot Nothing Then
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "AccesoExitoso",
                "Swal.fire('Acceso Exitoso').then(() => { window.location.href = 'Clientes.aspx'; });", True)
        Else
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "ErrorLogin",
                "Swal.fire('Usuario o contraseña incorrectos.');", True)
        End If
    End Sub
End Class