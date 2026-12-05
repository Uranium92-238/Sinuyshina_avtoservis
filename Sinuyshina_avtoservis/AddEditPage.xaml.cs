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
    /// Логика взаимодействия для AddEditPage.xaml
    /// </summary>
    public partial class AddEditPage : Page
    {
        //добавим новое поле, которое будет хранить в себе экземпляр добавляемого сервиса
        private Service _currentService = new Service();
        public AddEditPage(Service SelectedService)
        {
            InitializeComponent();

            if (SelectedService != null)
                _currentService = SelectedService;
            //При инициализации установим DataContext страницы — этот созданный объект.
            DataContext = _currentService;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();

            if (string.IsNullOrWhiteSpace(_currentService.Title))
                errors.AppendLine("Укажите название услуги");
            if (_currentService.Cost == 0)
                errors.AppendLine("Укажите стоимость услуги");
            if (_currentService.Discount == null)
                errors.AppendLine("Укажите скидку");
            if (_currentService.Duration==0)//string.IsNullOrWhiteSpace(_currentServise.Duration))
                errors.AppendLine("Укажите длительность услуги");
            if (_currentService.Duration > 240 || _currentService.Duration <= 0)
                errors.AppendLine("Длительность не может быть больше 240 минут и меньше либо равна 0 минут");
            if (_currentService.Discount < 0 || _currentService.Discount > 100 )
                errors.AppendLine("Укажите скиддку от 0 до 100");
            if(errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }

            // Создаем ОДИН контекст базы данных для всего метода
            var context = Синюшина_АвтосервисEntities.GetContext();
            var allServices = context.Service.ToList();

            // Проверка на дубликаты (не учитываем саму себя при редактировании)
            var duplicate = allServices.FirstOrDefault(p => p.Title == _currentService.Title && p.ID != _currentService.ID);

            if (duplicate != null)
            {
                MessageBox.Show("Уже существует такая услуга");
                return;
            }

            // Если это новая услуга - добавляем
            if (_currentService.ID == 0)
            {
                context.Service.Add(_currentService);
            }

            try
            {
                context.SaveChanges(); // Сохраняем в БД через тот же контекст
                MessageBox.Show("Информация сохранена");
                Manager.MainFrame.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка БД: " + ex.Message.ToString());
            }

            //            var allServices = Синюшина_АвтосервисEntities.GetContext().Service.ToList();
            //            allServices = allServices.Where(p => p.Title == _currentService.Title).ToList();

            //            if (allServices.Count == 0)
            //            {

            //                if (_currentService.ID == 0) Синюшина_АвтосервисEntities.GetContext().Service.Add(_currentService);
            //                try 
            //                { Синюшина_АвтосервисEntities.GetContext().SaveChanges();
            //                    MessageBox.Show("Информация сохранена");
            //                    Manager.MainFrame.GoBack();
            //                }
            //                catch (Exception ex)
            //                {
            //                    MessageBox.Show(ex.Message.ToString());
            //                }
            //}
            //            else
            //            {
            //                MessageBox.Show("Уже существует такая услуга");
            //            }

            //if (_currentService.ID == 0)
            //    Синюшина_АвтосервисEntities.GetContext().Service.Add(_currentService);//


            //try
            //{
            //    Синюшина_АвтосервисEntities.GetContext().SaveChanges();
            //    MessageBox.Show("информация сохранена");
            //    Manager.MainFrame.GoBack();
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message.ToString());
            //}
        }
    }
}
