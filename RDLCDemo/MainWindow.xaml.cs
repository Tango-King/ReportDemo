using Microsoft.Reporting.NETCore;
using RDLCDemo.Dao;
using System;
using System.IO;
using System.Windows;
using MessageBox = System.Windows.MessageBox;
using Path = System.IO.Path;

namespace RDLCDemo
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private LocalReport _reportViewer;
        private SalesRepository _salesRepository;

        public MainWindow()
        {
            InitializeComponent();
            InitializeReportViewer();

            // 初始化数据仓库（使用你的MySQL连接字符串）
            string connectionString = "server=localhost;database=your_db;uid=username;pwd=password;";
            _salesRepository = new SalesRepository(connectionString);
        }

        private void InitializeReportViewer()
        {
            _reportViewer = new LocalReport();
            
        }

        private void BtnLoadReport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoadSalesReport();
                txtStatus.Text = "报表加载成功";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载报表失败: {ex.Message}", "错误",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                txtStatus.Text = "加载失败";
            }
        }

        private void LoadSalesReport()
        {
            // 获取数据
            var salesData = _salesRepository.GetSalesData();

            // 配置报表路径
            string reportPath = Path.Combine(Environment.CurrentDirectory,
                                             "Reports",
                                             "SalesReport.rdlc");
            _reportViewer.ReportPath = reportPath;

            // 设置数据源
            _reportViewer.DataSources.Clear();
            var reportDataSource = new ReportDataSource("SalesDataSet", salesData);
            _reportViewer.DataSources.Add(reportDataSource);
            var userName = new ReportParameter() { Name = "UserName", Values = { "测试用户" } };
            var partm = new ReportParameter() { Name = "Partm", Values = { "测试部门" } };
            var approveDate = new ReportParameter() { Name = "AprroveDate", Values = { DateTime.Now.ToString("yyyy-MM-dd") } };
            _reportViewer.SetParameters(new ReportParameter[] { userName, partm, approveDate });

            // 刷新报表
            byte[] pdfBytes = _reportViewer.Render("PDF");
            DisplayPdf(pdfBytes);
        }

        private void BtnExportPDF_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // 渲染为PDF
                byte[] pdfBytes = _reportViewer.Render("PDF");

                // 保存文件
                string filePath = Path.Combine(Environment.CurrentDirectory, "SalesReport.pdf");
                File.WriteAllBytes(filePath, pdfBytes);

                MessageBox.Show($"PDF已导出到: {filePath}", "导出成功",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                txtStatus.Text = "PDF导出成功";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"导出失败: {ex.Message}", "错误",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnPrint_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                //_reportViewer.PrintDialog();
                txtStatus.Text = "打印对话框已打开";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"打印失败: {ex.Message}", "错误",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DisplayPdf(byte[] pdfBytes)
        {
            try
            {
                // 保存为临时文件
                string tempPdfPath = Path.GetTempFileName() + ".pdf";
                File.WriteAllBytes(tempPdfPath, pdfBytes);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"显示PDF失败: {ex.Message}", "错误",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}