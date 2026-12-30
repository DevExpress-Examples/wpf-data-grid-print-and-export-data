Imports Microsoft.Win32
Imports System
Imports System.Windows

Namespace DXGrid_PrintGrid

    Public Partial Class Window1
        Inherits System.Windows.Window

        Public Sub New()
            Me.InitializeComponent()
            Me.grid.ItemsSource = DXGrid_PrintGrid.IssueList.GetIssues()
        End Sub

        Private Sub PreviewGrid(ByVal sender As Object, ByVal e As System.Windows.RoutedEventArgs)
            Me.view.ShowPrintPreviewDialog(Me)
        End Sub

        Private Sub ExportToXls(ByVal sender As Object, ByVal e As System.Windows.RoutedEventArgs)
            Me.ExportToFile("Excel Workbook (*.xlsx)|*.xlsx", ".xlsx", New Global.System.Action(Of System.String)(AddressOf Me.view.ExportToXlsx))
        End Sub

        Private Sub ExportToCsv(ByVal sender As Object, ByVal e As System.Windows.RoutedEventArgs)
            Me.ExportToFile("CSV File (*.csv)|*.csv", ".csv", New Global.System.Action(Of System.String)(AddressOf Me.view.ExportToCsv))
        End Sub

        Private Sub ExportToPng(ByVal sender As Object, ByVal e As System.Windows.RoutedEventArgs)
            Me.ExportToFile("PNG Image (*.png)|*.png", ".png", New Global.System.Action(Of System.String)(AddressOf Me.view.ExportToImage))
        End Sub

        Private Sub ExportToFile(ByVal filter As String, ByVal extension As String, ByVal export As System.Action(Of String))
            Dim dialog = New Microsoft.Win32.SaveFileDialog() With {.FileName = "grid_export" & extension, .DefaultExt = extension, .Filter = filter}
            If dialog.ShowDialog(Me) = True Then export(dialog.FileName)
        End Sub
    End Class
End Namespace
