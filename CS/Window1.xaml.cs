using Microsoft.Win32;
using System;
using System.Windows;

namespace DXGrid_PrintGrid {
    public partial class Window1 : Window {
        public Window1() {
            InitializeComponent();
            grid.ItemsSource = IssueList.GetIssues();
        }
        void PreviewGrid(object sender, RoutedEventArgs e) {
            view.ShowPrintPreviewDialog(this);
        }
        void ExportToXls(object sender, RoutedEventArgs e) {
            ExportToFile("Excel Workbook (*.xlsx)|*.xlsx", ".xlsx", view.ExportToXlsx);
        }
        void ExportToCsv(object sender, RoutedEventArgs e) {
            ExportToFile("CSV File (*.csv)|*.csv", ".csv", view.ExportToCsv);
        }
        void ExportToPng(object sender, RoutedEventArgs e) {
            ExportToFile("PNG Image (*.png)|*.png", ".png", view.ExportToImage);
        }
        void ExportToFile(string filter, string extension, Action<string> export) {
            var dialog = new SaveFileDialog() { FileName = "grid_export" + extension, DefaultExt = extension, Filter = filter };
            if(dialog.ShowDialog(this) == true)
                export(dialog.FileName);
        }
    }
}
