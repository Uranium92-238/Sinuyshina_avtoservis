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

namespace Sinuyshina_avtoservis
{
    /// <summary>
    /// Логика взаимодействия для SingUpPage.xaml
    /// </summary>

    public partial class SingUpPage : Page
    {
        private Service _currentService = new Service();
        public SingUpPage(Service SelectedService)
        {
            InitializeComponent();
            if (SelectedService != null)
            {
                this._currentService = SelectedService;
            }
            DataContext = _currentService;

            var _currentClient = Синюшина_АвтосервисEntities.GetContext().Client.ToList();
            ComboClient.ItemsSource = _currentClient;
            

        }

        private ClientService _currentClientService = new ClientService();
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();

            if (ComboClient.SelectedItem == null)
                errors.AppendLine("Укажите ФИО клиента");
            if (StartDate.SelectedDate == null)
                errors.AppendLine("Укажите дату услуги");
            if (string.IsNullOrWhiteSpace(TBStart.Text))
                errors.AppendLine("Укажите время начала услуги");
            

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }

            try
            {
                
                Client selectedClient = ComboClient.SelectedItem as Client;

                
                _currentClientService.ClientID = selectedClient.ID; 
                _currentClientService.ServiceID = _currentService.ID; 

                
                string dateStr = StartDate.SelectedDate.Value.ToString("yyyy-MM-dd");
                string timeStr = TBStart.Text;
                _currentClientService.StartTime = Convert.ToDateTime(dateStr + " " + timeStr);

                
                if (_currentClientService.ID == 0)
                {
                    Синюшина_АвтосервисEntities.GetContext().ClientService.Add(_currentClientService);
                }

                
                Синюшина_АвтосервисEntities.GetContext().SaveChanges();

                MessageBox.Show("Информация сохранена");
                Manager.MainFrame.GoBack();
            }
            catch (Exception ex)
            {
                
                MessageBox.Show("Ошибка при сохранении: " + ex.Message);
            }
           
        }

        private void TBStart_TextChanged(object sender, TextChangedEventArgs e)
        {
            
            string s = TBStart.Text;

            
            if (s.Length >= 3 && s.Contains(':'))
            {
                try
                {
                    string[] start = s.Split(':');
                    int startHour = Convert.ToInt32(start[0]) * 60;
                    int startMin = Convert.ToInt32(start[1]);

                    
                    int sum = startHour + startMin + _currentService.Duration;

                    int EndHour = sum / 60;
                    int EndMin = sum % 60;

                    TBEnd.Text = EndHour.ToString("00") + ":" + EndMin.ToString("00");
                }
                catch
                {
                    TBEnd.Text = ""; 
                }
            }
            else
            {
                TBEnd.Text = "";
            }
        }

        private void TBStart_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            string s = TBStart.Text;

            
            if (s.Length < 3 || !s.Contains(':'))
            {
                TBEnd.Text = "";
                return;
            }

            
            string[] parts = s.Split(':');

            
            if (int.TryParse(parts[0], out int startHour) && int.TryParse(parts[1], out int startMin))
            {
                
                int totalStartMinutes = (startHour * 60) + startMin;

                
                int totalEndMinutes = totalStartMinutes + _currentService.Duration;

                
                int endHour = totalEndMinutes / 60;
                int endMin = totalEndMinutes % 60;

                
                TBEnd.Text = $"{endHour:00}:{endMin:00}";
            }
            else
            {
                TBEnd.Text = "";
            }
        }
    }
}
