Public Class Clientes
    Inherits Persona
    Public Property ClienteId As Integer

    Public Sub New()
    End Sub
    Public Function DtToClientes(dt As DataTable) As Clientes
        If dt Is Nothing OrElse dt.Rows.Count = 0 Then
            Return Nothing
        End If
        Dim row As DataRow = dt.Rows(0)
        Dim cliente As New Clientes() With {
            .ClienteId = Convert.ToInt32(row("ClienteId")),
            .Nombre = Convert.ToString(row("Nombre")),
            .Apellidos = Convert.ToString(row("Apellidos")),
            .Telefono = Convert.ToString(row("Telefono")),
            .Email = Convert.ToString(row("Email")),
            .Password = Convert.ToString(row("Password"))
        }
        Return cliente
    End Function
End Class
