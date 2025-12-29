Imports System.Collections.Generic
Imports System.Data
Imports System.Net
Imports System.Net.NetworkInformation
Imports System.Threading

Partial Class VB
    Inherits System.Web.UI.Page
    Protected Sub Save(ByVal sender As Object, ByVal e As EventArgs)
        Dim pingResults As DataTable = New DataTable()
        pingResults.Columns.AddRange(New DataColumn() {
                                     New DataColumn("Date", GetType(DateTime)),
                                     New DataColumn("IP", GetType(String)),
                                     New DataColumn("MacAddress", GetType(String)),
                                     New DataColumn("MachineName", GetType(String)),
                                     New DataColumn("Message", GetType(String))})
        Try
            pingResults.Clear()
            Dim ipAddress As List(Of String) = New List(Of String)()
            ipAddress.Add("192.168.0.1")
            ipAddress.Add("192.168.0.2")
            ipAddress.Add("192.168.0.3")
            For i As Integer = 0 To ipAddress.Count - 1
                Dim ping As Ping = New Ping()
                Dim pingReply As PingReply = ping.Send(ipAddress(i).ToString())
                Dim message As String = If((pingReply.Status = IPStatus.Success), "On", "Off")
                SyncLock pingResults.Rows.SyncRoot
                    pingResults.Rows.Add(DateTime.Now, ipAddress(i), GetMacAddress(ipAddress(i)), GetMachineName(ipAddress(i)), message)
                End SyncLock
                Thread.Sleep(1000)
            Next
            GridView1.DataSource = pingResults
            GridView1.DataBind()
        Catch ex As Exception
        End Try
    End Sub

    Public Function GetMacAddress(ByVal ipAddress As String) As String
        Dim macAddress As String = String.Empty
        Dim pProcess As System.Diagnostics.Process = New System.Diagnostics.Process()
        pProcess.StartInfo.FileName = "arp"
        pProcess.StartInfo.Arguments = "-a " & ipAddress
        pProcess.StartInfo.UseShellExecute = False
        pProcess.StartInfo.RedirectStandardOutput = True
        pProcess.StartInfo.CreateNoWindow = True
        pProcess.Start()
        Dim strOutput As String = pProcess.StandardOutput.ReadToEnd()
        Dim substrings As String() = strOutput.Split("-"c)
        If substrings.Length >= 8 Then
            macAddress = substrings(3).Substring(Math.Max(0, substrings(3).Length - 2)) & "-" & substrings(4) & "-" & substrings(5) & "-" & substrings(6) & "-" & substrings(7) & "-" & substrings(8).Substring(0, 2)
            Return macAddress
        Else
            Return "not found"
        End If
    End Function

    Private Function GetMachineName(ByVal ipAdress As String) As String
        Dim machineName As String = String.Empty
        Try
            Dim hostEntry As IPHostEntry = Dns.GetHostEntry(ipAdress)
            machineName = hostEntry.HostName
        Catch ex As Exception
        End Try
        Return machineName
    End Function
End Class