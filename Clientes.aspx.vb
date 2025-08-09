Imports System.Data.SqlClient
Imports System.Runtime.Remoting.Messaging

Public Class Clientes1
    Inherits System.Web.UI.Page
    Dim help As New DatabaseHelper()

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            If Session("ClienteId") Is Nothing Then
                Response.Redirect("login.aspx")
            End If
            CargarClientes()
            LimpiarCampos()
        End If
    End Sub

    ' Valida que el email tenga formato correcto
    Private Function EmailValido(email As String) As Boolean
        Dim pattern As String = "^[^@\s]+@[^@\s]+\.[^@\s]+$"
        Return Regex.IsMatch(email, pattern)
    End Function

    ' Limpia los campos del formulario
    Private Sub LimpiarCampos()
        TxtNombre.Text = ""
        TxtApellido.Text = ""
        TxtEmail.Text = ""
        TxtTelefono.Text = ""
        TxtPass.Text = ""
        ClienteID.Value = ""
    End Sub

    ' Carga todos los clientes desde la BD y los muestra en el GridView
    Protected Sub CargarClientes()
        Try
            Dim query As String = "SELECT ClienteId, Nombre, Apellidos, Telefono, Email FROM Clientes"
            Dim dt As DataTable = help.ExecuteQuery(query, Nothing)

            GvClientes.DataSource = dt
            GvClientes.DataBind()
        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Error", $"Swal.fire('Error al cargar clientes: {ex.Message.Replace("'", "\'")}');", True)
        End Try
    End Sub

    ' Guarda un cliente nuevo o actualiza uno existente
    Protected Sub BtnGuardar_Click(sender As Object, e As EventArgs)
        Try
            ' Validaciones básicas
            If String.IsNullOrWhiteSpace(TxtNombre.Text) OrElse
               String.IsNullOrWhiteSpace(TxtApellido.Text) OrElse
               String.IsNullOrWhiteSpace(TxtEmail.Text) OrElse
               String.IsNullOrWhiteSpace(TxtTelefono.Text) OrElse
               String.IsNullOrWhiteSpace(TxtPass.Text) Then
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "CamposVacios", "Swal.fire('Todos los campos son obligatorios.');", True)
                Return
            End If

            If Not EmailValido(TxtEmail.Text) Then
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "EmailInvalido", "Swal.fire('El email ingresado no es válido.');", True)
                Return
            End If

            Dim cliente As New Clientes With {
                .Nombre = TxtNombre.Text.Trim(),
                .Apellidos = TxtApellido.Text.Trim(),
                .Email = TxtEmail.Text.Trim(),
                .Telefono = TxtTelefono.Text.Trim(),
                .Password = TxtPass.Text.Trim()
            }

            If String.IsNullOrEmpty(ClienteID.Value) Then
                Dim query As String = "INSERT INTO Clientes (Nombre, Apellidos, Telefono, Email, Password) " &
                                      "VALUES (@Nombre, @Apellidos, @Telefono, @Email, @Password)"
                Dim parametros As New List(Of SqlParameter) From {
                    New SqlParameter("@Nombre", cliente.Nombre),
                    New SqlParameter("@Apellidos", cliente.Apellidos),
                    New SqlParameter("@Email", cliente.Email),
                    New SqlParameter("@Telefono", cliente.Telefono),
                    New SqlParameter("@Password", cliente.Password)
                }
                help.ExecuteNonQuery(query, parametros)
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Success", "Swal.fire('Cliente agregado exitosamente.');", True)
            Else
                Dim idCliente As Integer = Convert.ToInt32(ClienteID.Value)
                Dim query As String = "UPDATE Clientes SET Nombre = @Nombre, Apellidos = @Apellidos, Telefono = @Telefono, Email = @Email, Password = @Password WHERE ClienteId = @ClienteId"
                Dim parametros As New List(Of SqlParameter) From {
                    New SqlParameter("@Nombre", cliente.Nombre),
                    New SqlParameter("@Apellidos", cliente.Apellidos),
                    New SqlParameter("@Email", cliente.Email),
                    New SqlParameter("@Telefono", cliente.Telefono),
                    New SqlParameter("@Password", cliente.Password),
                    New SqlParameter("@ClienteId", idCliente)
                }
                help.ExecuteNonQuery(query, parametros)
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Success", "Swal.fire('Cliente actualizado exitosamente.');", True)
            End If

            LimpiarCampos()
            CargarClientes()
        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Error", $"Swal.fire('Error al guardar cliente: {ex.Message.Replace("'", "\'")}');", True)
        End Try
    End Sub

    Protected Sub BtnCancelar_Click(sender As Object, e As EventArgs)
        LimpiarCampos()
    End Sub

    ' Al seleccionar un cliente en el GridView, cargar sus datos en el formulario
    Protected Sub GvClientes_SelectedIndexChanged(sender As Object, e As EventArgs)
        Try
            Dim row As GridViewRow = GvClientes.SelectedRow
            ClienteID.Value = GvClientes.DataKeys(row.RowIndex).Value.ToString()

            TxtNombre.Text = row.Cells(1).Text
            TxtApellido.Text = row.Cells(2).Text
            TxtTelefono.Text = row.Cells(3).Text
            TxtEmail.Text = row.Cells(4).Text

            TxtPass.Text = ""
        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Error", $"Swal.fire('Error al cargar cliente: {ex.Message.Replace("'", "\'")}');", True)
        End Try
    End Sub

    ' Eliminar un cliente
    Protected Sub GvClientes_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)
        Try
            Dim idCliente As Integer = Convert.ToInt32(GvClientes.DataKeys(e.RowIndex).Value)
            Dim parametros As New List(Of SqlParameter) From {
                New SqlParameter("@ClienteId", idCliente)
            }
            Dim query As String = "DELETE FROM Clientes WHERE ClienteId = @ClienteId"
            help.ExecuteNonQuery(query, parametros)
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Success", "Swal.fire('Cliente eliminado exitosamente.');", True)
            CargarClientes()
        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Error", $"Swal.fire('Error al eliminar cliente: {ex.Message.Replace("'", "\'")}');", True)
        End Try
    End Sub
End Class