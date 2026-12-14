Imports System.Security.Cryptography
Imports System.Text
Imports MySqlConnector

Namespace Services
    Public Module DatabaseConfig
        Public ReadOnly Property ConnectionString As String
            Get
                Dim envConn = Environment.GetEnvironmentVariable("KSP_MYSQL_CONN")
                If Not String.IsNullOrWhiteSpace(envConn) Then
                    Return envConn
                End If
                Return "Server=localhost;Port=3306;Database=koperasi_simpan_pinjam;User ID=root;Password=;CharSet=utf8mb4;"
            End Get
        End Property

        Public Function CreateConnection() As MySqlConnection
            Return New MySqlConnection(ConnectionString)
        End Function

        Public Function ComputeSha256(plainText As String) As String
            Using sha = SHA256.Create()
                Dim bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(If(plainText, "")))
                Dim sb As New StringBuilder(bytes.Length * 2)
                For Each b In bytes
                    sb.Append(b.ToString("x2"))
                Next
                Return sb.ToString()
            End Using
        End Function
    End Module
End Namespace
