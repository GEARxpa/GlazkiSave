using Microsoft.Win32;
using System;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using ГлазкиSave.img;

namespace ГлазкиSave
{
    public partial class AddEditPage : Page
    {
        private Agent CurrentAgent = new Agent();
        private ObservableCollection<ProductSale> SalesList;
        private ObservableCollection<ProductSale> FilteredSalesList;

        public AddEditPage(Agent SelectedAgent)
        {
            InitializeComponent();
            var context = YakovlevGlazkiSaveEntities.GetContext();

            if (SelectedAgent != null)
            {
                CurrentAgent = SelectedAgent;
                ComboType.SelectedIndex = CurrentAgent.AgentTypeID - 1;
                var sales = context.ProductSale
                                  .Where(ps => ps.AgentID == CurrentAgent.ID)
                                  .Include(ps => ps.Product)
                                  .ToList();
                SalesList = new ObservableCollection<ProductSale>(sales);
                FilteredSalesList = new ObservableCollection<ProductSale>(SalesList);
                AddEditPageListView.ItemsSource = FilteredSalesList;
                EnableHistoryControls(true);
            }
            else
            {
                CurrentAgent = new Agent();
                SalesList = new ObservableCollection<ProductSale>();
                FilteredSalesList = new ObservableCollection<ProductSale>();
                AddEditPageListView.ItemsSource = FilteredSalesList;


                EnableHistoryControls(false);
            }

            DataContext = CurrentAgent;
            UpdateProductList();
        }


        private void EnableHistoryControls(bool enable)
        {
            AddEditPageListView.IsEnabled = enable;
            HistoryTBox.IsEnabled = enable;
            SearchProd.IsEnabled = enable;
            AllProdCB.IsEnabled = enable;
            CountTB.IsEnabled = enable;
            AddProd.IsEnabled = enable;
        }

        private void UpdateProductList()
        {
            var context = YakovlevGlazkiSaveEntities.GetContext();
            var products = context.Product.AsQueryable();
            if (!string.IsNullOrWhiteSpace(SearchProd.Text))
                products = products.Where(p => p.Title.Contains(SearchProd.Text));
            AllProdCB.ItemsSource = products.ToList();
        }

        private void SearchProd_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateProductList();
        }

        private void HistoryTBoxSearch(object sender, TextChangedEventArgs e)
        {
            string filter = HistoryTBox.Text?.ToLower();
            if (string.IsNullOrWhiteSpace(filter))
            {
                FilteredSalesList.Clear();
                foreach (var sale in SalesList)
                    FilteredSalesList.Add(sale);
            }
            else
            {
                FilteredSalesList.Clear();
                var filtered = SalesList.Where(s => s.Product.Title.ToLower().Contains(filter));
                foreach (var sale in filtered)
                    FilteredSalesList.Add(sale);
            }
        }

        private void AddProd_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentAgent.ID == 0)
            {
                MessageBox.Show("Сначала сохраните агента, затем добавляйте продажи.",
                                "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (AllProdCB.SelectedItem == null)
            {
                MessageBox.Show("Выберите продукт.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(CountTB.Text, out int count) || count <= 0)
            {
                MessageBox.Show("Укажите положительное количество.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var product = (Product)AllProdCB.SelectedItem;
            var context = YakovlevGlazkiSaveEntities.GetContext();

            var newSale = new ProductSale
            {
                ProductID = product.ID,
                AgentID = CurrentAgent.ID,
                SaleDate = DateTime.Today,
                ProductCount = count
            };

            try
            {
                context.ProductSale.Add(newSale);
                context.SaveChanges();

                context.Entry(newSale).Reference(ps => ps.Product).Load();

                SalesList.Add(newSale);

                HistoryTBoxSearch(null, null);

                AllProdCB.SelectedIndex = -1;
                CountTB.Text = "1";
                SearchProd.Text = "";
                UpdateProductList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении продажи: {ex.InnerException?.Message ?? ex.Message}");
            }
        }

        private void DelProd_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag == null) return;

            int saleId = (int)button.Tag;
            var saleToDelete = SalesList.FirstOrDefault(ps => ps.ID == saleId);
            if (saleToDelete == null) return;

            if (MessageBox.Show("Удалить запись о продаже?", "Подтверждение",
                                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                return;

            var context = YakovlevGlazkiSaveEntities.GetContext();
            try
            {
                if (context.Entry(saleToDelete).State == System.Data.Entity.EntityState.Detached)
                    context.ProductSale.Attach(saleToDelete);

                context.ProductSale.Remove(saleToDelete);
                context.SaveChanges();

                SalesList.Remove(saleToDelete);
                HistoryTBoxSearch(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении: {ex.InnerException?.Message ?? ex.Message}");
            }
        }

        private void ChangePictureButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Image files (*.png;*.jpg)|*.png;*.jpg";

            if (dialog.ShowDialog() == true)
            {
                string sourcePath = dialog.FileName;
                string appDir = AppDomain.CurrentDomain.BaseDirectory;
                string agentsDir = System.IO.Path.Combine(appDir, "agents");
                string fileName = System.IO.Path.GetFileName(sourcePath);
                string destPath = System.IO.Path.Combine(agentsDir, fileName);
                File.Copy(sourcePath, destPath, true);
                string relativePath = "\\agents\\" + fileName;
                CurrentAgent.Logo = relativePath;
                LogoImage.Source = new BitmapImage(new Uri(destPath));
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();

            if (string.IsNullOrWhiteSpace(CurrentAgent.Title))
                errors.AppendLine("Укажите наименование агента");
            if (string.IsNullOrWhiteSpace(CurrentAgent.Address))
                errors.AppendLine("Укажите адрес агента");
            if (string.IsNullOrWhiteSpace(CurrentAgent.DirectorName))
                errors.AppendLine("Укажите ФИО директора");
            if (ComboType.SelectedItem == null)
                errors.AppendLine("Укажите тип агента");
            else
                CurrentAgent.AgentTypeID = ComboType.SelectedIndex + 1;
            if (string.IsNullOrWhiteSpace(CurrentAgent.Priority.ToString()))
                errors.AppendLine("Укажите приоритет агента");
            if (CurrentAgent.Priority <= 0)
                errors.AppendLine("Укажите положительный приоритет агента");
            if (string.IsNullOrWhiteSpace(CurrentAgent.INN))
                errors.AppendLine("Укажите ИНН агента");
            if (string.IsNullOrWhiteSpace(CurrentAgent.KPP))
                errors.AppendLine("Укажите КПП агента");
            if (string.IsNullOrWhiteSpace(CurrentAgent.Phone))
                errors.AppendLine("Укажите телефон агента");
            else
            {
                string ph = CurrentAgent.Phone.Replace("(", "").Replace("-", "").Replace("+", "");
                if (((ph[1] == '9' || ph[1] == '4' || ph[1] == '8') && ph.Length != 11)
                     || (ph[1] == '3' && ph.Length != 12))
                {
                    errors.AppendLine("Укажите правильно телефон агента");
                }
            }
            if (string.IsNullOrWhiteSpace(CurrentAgent.Email))
                errors.AppendLine("Укажите почту агента");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }

            var context = YakovlevGlazkiSaveEntities.GetContext();
            if (CurrentAgent.ID == 0)
                context.Agent.Add(CurrentAgent);

            try
            {
                context.SaveChanges();
                MessageBox.Show("Информация сохранена");
                Manager.MainFrame.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException?.ToString() ?? ex.Message);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentAgent.ID == 0)
            {
                MessageBox.Show("Невозможно удалить несохранённого агента");
                return;
            }

            var context = YakovlevGlazkiSaveEntities.GetContext();

            if (context.ProductSale.Any(ps => ps.AgentID == CurrentAgent.ID))
            {
                MessageBox.Show("Невозможно удалить агента: у него есть связанные продажи");
                return;
            }

            if (MessageBox.Show("Вы действительно хотите удалить агента?",
                                "Подтверждение", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                return;

            try
            {
                if (context.Entry(CurrentAgent).State == System.Data.Entity.EntityState.Detached)
                    context.Agent.Attach(CurrentAgent);

                context.Agent.Remove(CurrentAgent);
                context.SaveChanges();
                MessageBox.Show("Агент удалён");
                Manager.MainFrame.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при удалении: " + ex.Message);
            }
        }
    }
}