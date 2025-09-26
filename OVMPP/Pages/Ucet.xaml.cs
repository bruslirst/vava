using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
    /// Логика взаимодействия для Ucet.xaml
    /// </summary>
    public partial class Ucet : Page
    {
        public Ucet()
        {
            InitializeComponent();
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new AddEditpitan(null));
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            var delpitann = UX.SelectedItems.Cast<pitan>().ToList();
            foreach (var delpitan in delpitann)
                if (Class1.context.pitan.Any(x => x.Pit_id == delpitan.Pit_id))
                {
                    MessageBox.Show("Error 404", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            if (MessageBox.Show($"Удалить {delpitann.Count} записей", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                Class1.context.pitan.RemoveRange(delpitann);
            try
            {
                Class1.context.SaveChanges();
                UX.ItemsSource = Class1.context.pitan.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.GoBack();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            UX.ItemsSource = Class1.context.pitan.ToList();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new AddEditpitan((sender as Button).DataContext as pitan));
        }
    }
}
