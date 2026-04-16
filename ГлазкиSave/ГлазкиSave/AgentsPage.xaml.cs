using System;
using System.Collections.Generic;
using System.Diagnostics;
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
using ГлазкиSave.img;

namespace ГлазкиSave
{
    /// <summary>
    /// Логика взаимодействия для AgentsPage.xaml
    /// </summary>
    public partial class AgentsPage : Page
    {
        public List<Agent> CurrentAgents { get; set; } = YakovlevGlazkiSaveEntities.GetContext().Agent.ToList();
        public AgentsPage()
        {
            InitializeComponent();
            SortBox.SelectedIndex = 0;
            FiltBox.SelectedIndex = 0;
            UpdateAgents();

        }
        private void UpdateAgents()
        {
            CurrentAgents = YakovlevGlazkiSaveEntities.GetContext().Agent.ToList();

                CurrentAgents = CurrentAgents
                    .Where(a => a.AgentTypeID == FiltBox.SelectedIndex || FiltBox.SelectedIndex == 0)
                    .ToList();

                CurrentAgents = CurrentAgents.Where(a =>
                a.PhoneWithDigitsOnly.Contains(TBoxSearch.Text) ||
                a.Title.ToLower().Contains(TBoxSearch.Text.ToLower()) ||
                a.Email.ToLower().Contains(TBoxSearch.Text.ToLower())
            ).ToList();

            if (SortBox.SelectedIndex == 1)
            {
                CurrentAgents = CurrentAgents.OrderBy(a => a.Title).ToList();
            }
            if (SortBox.SelectedIndex == 2)
            {
                CurrentAgents = CurrentAgents.OrderByDescending(a => a.Title).ToList();
            }
            if (SortBox.SelectedIndex == 3)
            {
                CurrentAgents = CurrentAgents.OrderBy(a => a.Discount).ToList();
            }
            if (SortBox.SelectedIndex == 4)
            {
                CurrentAgents = CurrentAgents.OrderByDescending(a => a.Discount).ToList();
            }
            if (SortBox.SelectedIndex == 5)
            {
                CurrentAgents = CurrentAgents.OrderBy(a => a.Priority).ToList();
            }
            if (SortBox.SelectedIndex == 6)
            {
                CurrentAgents = CurrentAgents.OrderByDescending(a => a.Priority).ToList();
            }

            AgentListView.ItemsSource = CurrentAgents;

            TableList = CurrentAgents;
            ChangePage(0, 0);
        }
        public void FiltBox_SelectionChanged(object sender, RoutedEventArgs e)
        {
            UpdateAgents();
        }
        public void SortBox_SelectionChanged(object sender, RoutedEventArgs e)
        {
            UpdateAgents();
        }
        public void TBoxSearch_TextChanged(object sender, RoutedEventArgs e)
        {
            UpdateAgents();
        }
        public void AgentAddButton(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AddEditPage(null));
        }
        public void ChangeAgentButton_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AddEditPage((sender as Button).DataContext as Agent));
        }
        int CountRecords;
        int CountPage;
        int CurrentPage = 0;
        List<Agent> CurrentPageList = new List<Agent>();
        List<Agent> TableList;
        public void RightDirButtonClick(object sender, RoutedEventArgs e)
        {
            ChangePage(2, null);
        }
        private void ChangePage(int direction, int? selectedPage)
        {
            int TenPages = 10;
            CountRecords = TableList.Count;
            CountPage = (CountRecords + TenPages-1) / TenPages;
            int newPage = CurrentPage;

            if (selectedPage.HasValue)
            {
                if (selectedPage.Value < 0 || selectedPage.Value >= CountPage) return;
                newPage = selectedPage.Value;
            }
            else if (direction == 1 && CurrentPage > 0) newPage--;
            else if (direction == 2 && CurrentPage < CountPage - 1) newPage++;
            else return;

            CurrentPageList.Clear();
            CurrentPageList.AddRange(TableList.Skip(newPage * TenPages).Take(10));
            CurrentPage = newPage;

            PageListBox.Items.Clear();
            for (int i = 1; i <= CountPage; i++) PageListBox.Items.Add(i);
            PageListBox.SelectedIndex = CurrentPage;
            AgentListView.ItemsSource = CurrentPageList;
            AgentListView.Items.Refresh();
        }
        public void LeftDirButtonClick(object sender, RoutedEventArgs e)
        {
            ChangePage(1, null);
        }
        public void PageListBoxMouseUp(object sender, RoutedEventArgs e)
        {
            ChangePage(0, Convert.ToInt32(PageListBox.SelectedItem.ToString())-1);
        }
        public void AgentsPageVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            UpdateAgents();
        }
        private void AgentListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (AgentListView.SelectedItems.Count >= 2)
                ChangePriorityButton.Visibility = Visibility.Visible;
            else
                ChangePriorityButton.Visibility = Visibility.Collapsed;
        }
        private void ChangePriorityForSelected_Click(object sender, RoutedEventArgs e)
        {

                int maxPriority = 0;
            foreach (Agent agent in AgentListView.SelectedItems)
            {
                if (agent.Priority > maxPriority)
                    maxPriority = agent.Priority;
            }
            var dialog = new ChangePriorityWindow(maxPriority);
                if (dialog.ShowDialog() == true)
                {
                    int newPriority = dialog.NewPriority;
                    if (MessageBox.Show($"Установить приоритет {newPriority} для {AgentListView.SelectedItems.Count} агента(ов)?",
                                        "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                        return;

                    var context = YakovlevGlazkiSaveEntities.GetContext();

                    foreach (Agent agent in AgentListView.SelectedItems)
                    {
                        agent.Priority = newPriority;
                        if (context.Entry(agent).State == System.Data.Entity.EntityState.Detached)
                            context.Agent.Attach(agent);
                        context.Entry(agent).Property(a => a.Priority).IsModified = true;
                    }

                    try
                    {
                        context.SaveChanges();
                        MessageBox.Show("Приоритеты обновлены.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                        UpdateAgents();
                        AgentListView.SelectedItems.Clear();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
        }
    }
}