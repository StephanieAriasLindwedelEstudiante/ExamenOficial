Imports System.Data.SqlClient
Imports System.Runtime.Remoting.Messaging

Public Class Registrar
    Inherits System.Web.UI.Page
    Dim helper As New DatabaseHelper()
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub
    Private Sub LimpiarCampos()
        txtNombre.Text = ""
        txtApellido.Text = ""
        txtEmail.Text = ""
        txtPass.Text = ""
        txtTelefono.Text = ""
    End Sub
    Protected Function RegistrarCliente(cliente As Clientes) As Boolean
        Try
            Dim query As String = "INSERT INTO Clientes (Nombre, Apellidos, Telefono, Email, Password) " &
                                  "VALUES (@Nombre, @Apellidos, @Telefono, @Email, @Password);"

            Dim parametros As New List(Of SqlParameter) From {
                New SqlParameter("@Nombre", cliente.Nombre),
                New SqlParameter("@Apellidos", cliente.Apellidos),
                New SqlParameter("@Telefono", cliente.Telefono),
                New SqlParameter("@Email", cliente.Email),
                New SqlParameter("@Password", cliente.Password)
            }

            Return helper.ExecuteNonQuery(query, parametros)
        Catch ex As Exception
            ' Aquí podrías loguear el error
            Return False
        End Try
    End Function

    Protected Sub btnRegistrar_Click(sender As Object, e As EventArgs)
        ' Validar campos obligatorios
        If String.IsNullOrWhiteSpace(txtNombre.Text) OrElse
           String.IsNullOrWhiteSpace(txtApellido.Text) OrElse
           String.IsNullOrWhiteSpace(txtEmail.Text) OrElse
           String.IsNullOrWhiteSpace(txtPass.Text) OrElse
           String.IsNullOrWhiteSpace(txtTelefono.Text) Then

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "CamposObligatorios", "Swal.fire('Por favor complete todos los campos obligatorios.');", True)
            Return
        End If

        ' Crear objeto Clientes (hereda de Persona)
        Dim nuevoCliente As New Clientes With {
            .Nombre = txtNombre.Text.Trim(),
            .Apellidos = txtApellido.Text.Trim(),
            .Email = txtEmail.Text.Trim(),
            .Password = txtPass.Text.Trim(),
            .Telefono = txtTelefono.Text.Trim()
        }

        ' Registrar cliente
        If RegistrarCliente(nuevoCliente) Then
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Exito", "Swal.fire('Registro exitoso');", True)
            LimpiarCampos()
        Else
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Error", "Swal.fire('Error al registrar el cliente');", True)
            LimpiarCampos()
        End If
    End Sub
End Class