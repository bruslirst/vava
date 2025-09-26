using System;
using System.Collections.Generic;
using System.Linq;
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
using OVMPP.AppData;


namespace OVMPP.Pages
{
    /// <summary>
    /// Логика взаимодействия для AddEditpitan.xaml
    /// </summary>
    public partial class AddEditpitan : Page
    {
        pitan Table;
        bool checkNew;
        public AddEditpitan(pitan c)
        {
            InitializeComponent();
            if (c == null)
            {
                Table = new pitan ();
                checkNew = true;
            }
            else
                checkNew = false;
            DataContext = Table = c;
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (checkNew)
            {
                Class1.context.pitan.Add(Table);
            }
            try
            {
                Class1.context.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            Nav.MainFrame.GoBack();
        }

        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.GoBack();
        }
    }
}
