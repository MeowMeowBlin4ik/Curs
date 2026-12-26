using System.Windows;
using Curs.ViewModels;
using Curs.Models;
using Curs.Services;
using System;

namespace Curs
{
    public partial class ReportsWindow : Window
    {
        public ReportsWindow(User currentUser)
        {
            if (!(currentUser is Admin))
                throw new InvalidOperationException("Отчётность доступна только администратору.");

            InitializeComponent();
            DataContext = new ReportsViewModel();
        }

        private void ExportPdf_Click(object sender, RoutedEventArgs e)
        {
            var viewModel = DataContext as ReportsViewModel;
            if (viewModel == null || !viewModel.FromDate.HasValue || !viewModel.ToDate.HasValue)
            {
                MessageBox.Show("Сначала сформируйте отчёт за корректный период.", "Экспорт отчёта",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                // Перед экспортом обновляем данные, чтобы PDF соответствовал выбранным датам.
                viewModel.GenerateReport();
                if (string.IsNullOrEmpty(viewModel.StatusMessage) ||
                    !viewModel.StatusMessage.StartsWith("Отчёт сформирован", StringComparison.Ordinal))
                {
                    MessageBox.Show(viewModel.StatusMessage, "Экспорт отчёта",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                PdfReportExporter.Export(viewModel);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось экспортировать отчёт в PDF: " + ex.Message,
                    "Экспорт отчёта", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
