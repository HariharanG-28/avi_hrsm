Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim conn As New Microsoft.Data.SqlClient.SqlConnection
        Dim custtype As String = ""
        conn.ConnectionString = "server= KAVIHARI\HARIHARAN;database=AVI_HRSM;integrated security=SSPI;Trustservercertificate=true"
        Dim cmd As New Microsoft.Data.SqlClient.SqlCommand("attence_sp", conn)
        cmd.CommandType = CommandType.StoredProcedure
        conn.Open()
        cmd.Parameters.Add("@empid", SqlDbType.Text).Value = ComboBox1.SelectedItem.ToString()
        cmd.Parameters.Add("@logintime", SqlDbType.DateTime).Value =
             If(String.IsNullOrWhiteSpace(Txtin.Text), DBNull.Value, DateTime.Parse(Txtin.Text))
        cmd.Parameters.Add("@logouttime", SqlDbType.DateTime).Value =
             If(String.IsNullOrWhiteSpace(Txtout.Text), DBNull.Value, DateTime.Parse(Txtout.Text))
        cmd.ExecuteNonQuery()
        MsgBox("created successfully")
        conn.Close()
        Txtin.ReadOnly = True
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        ComboBox1.Items.Clear()
        ComboBox2.Items.Clear()
        Txtin.Clear()
        Txtout.Clear()
    End Sub


    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Txtin.Text = Format(Now, "yyyy-MM-dd hh:mm:ss")
        Txtout.Text = Format(Now, "yyyy-MM-dd hh:mm:ss")
        Dim conn As New Microsoft.Data.SqlClient.SqlConnection
        conn.ConnectionString = "server=KAVIHARI\HARIHARAN;database=AVI_HRSM;integrated security=SSPI;TrustServerCertificate=true"

        conn.Open()
        Dim cmd As New Microsoft.Data.SqlClient.SqlCommand("EMPLOYEE", conn)
        cmd.CommandType = CommandType.StoredProcedure
        Dim reader As Microsoft.Data.SqlClient.SqlDataReader = cmd.ExecuteReader()
        ComboBox1.Items.Clear()

        While reader.Read()
            ComboBox1.Items.Add(reader("empid").ToString())
            ComboBox2.Items.Add(reader("empname").ToString())

        End While
        reader.Close()
        conn.Close()

        ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList

        conn.Close()
    End Sub


    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        Dim conn As New Microsoft.Data.SqlClient.SqlConnection
        conn.ConnectionString = "server=KAVIHARI\HARIHARAN;Database=AVI_HRSM;Integrated Security=SSPI;TrustServerCertificate=true"

        Dim query As String = "SELECT EMPNAME FROM employee_info WHERE EMPID = @EMPID"

        Dim cmd As New Microsoft.Data.SqlClient.SqlCommand(query, conn)
        cmd.Parameters.Add("@EMPID", SqlDbType.VarChar).Value = ComboBox1.Text.ToString()
        conn.Open()
        Dim reader As Microsoft.Data.SqlClient.SqlDataReader = cmd.ExecuteReader()
        If reader.Read() Then
            ComboBox2.Text = reader("EMPNAME").ToString()

        Else

        End If

        reader.Close()
        conn.Close()
    End Sub
End Class
