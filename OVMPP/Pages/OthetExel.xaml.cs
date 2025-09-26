using OVMPP.AppData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Excel = Microsoft.Office.Interop.Excel;
using Page = System.Windows.Controls.Page;
using Microsoft.Office.Interop.Excel;
using OVMPP.Properties;
using System.Security.Claims;
using System.Drawing;
using OVMPP.Pages;
namespace OVMPP.Pages
{
    /// <summary>
    /// Логика взаимодействия для OthetExel.xaml
    /// </summary>
    public partial class OthetExel : Page
    {
        public OthetExel()
        {
            InitializeComponent();
            var vizisl = Class1.context.pitan
            .ToList()
            .Select(g => new
            {
                Pit_id = g.Pit_id,
                name = g.name,
                FIO = g.FIO,
                bludo = g.bludo,
                nameP = g.nameP,
                Data_pit = g.Data_pit
            }).ToList();
            XUL.ItemsSource = vizisl;
        }

        private void OtchetBtn_Click(object sender, RoutedEventArgs e)
        {
            Excel.Application app = new Excel.Application
            {
                Visible = true,
                SheetsInNewWorkbook = 1
            };
            Excel.Workbook workBook = app.Workbooks.Add(Type.Missing);
            app.DisplayAlerts = false;
            Excel.Worksheet s = (Excel.Worksheet)app.Worksheets.get_Item(1);
            s.Name = "Отчёт на тему \"Столдовая\"";
            Excel.Range r = s.get_Range("A1");
            r.Font.Bold = true;
            r.VerticalAlignment = Excel.XlVAlign.xlVAlignCenter;
            r.HorizontalAlignment = Excel.XlVAlign.xlVAlignCenter;
            s.Cells[1, 1].Value = "Отчёт на тему\"Столовая\"";
            Range r1 = s.Cells[1, 1];
            Range r2 = s.Cells[1, 10];
            Range Vr = (Range)s.get_Range(r1, r2);
            Vr.Merge();
            Excel.Range zvan = s.get_Range("A3", "J3");
            zvan.Font.Bold = true;
            zvan.VerticalAlignment = Excel.XlVAlign.xlVAlignTop;
            zvan.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
            zvan.Rows.RowHeight = 25;
            s.Cells[3, 1].Value = "Код питающегося";
            s.Cells[3, 2].Value = "Обучающиеся";
            s.Cells[3, 3].Value = "Преподаватель";
            s.Cells[3, 4].Value = "Блюда";
            s.Cells[3, 5].Value = "Персонал";
            s.Cells[3, 6].Value = "Дата";
            int currow = 4;
            var p = Class1.context.pitan.ToList();
            foreach (var item in p)
            {
                s.Cells[currow, 1].Value = item.Pit_id;
                s.Cells[currow, 2].Value = item.name;
                s.Cells[currow, 3].Value = item.FIO;
                s.Cells[currow, 4].Value = item.bludo.ToString();
                s.Cells[currow, 5].Value = item.nameP;
                s.Cells[currow, 6].Value = item.Data_pit;
                currow++;
            }
            s.Columns.AutoFit();
            Excel.Range borderRange = s.Range["A3:I13"];
            borderRange.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
            borderRange.Borders.Weight = Excel.XlBorderWeight.xlThin;
        }

        private void NazadBtn_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.GoBack();
        }
    }
}
