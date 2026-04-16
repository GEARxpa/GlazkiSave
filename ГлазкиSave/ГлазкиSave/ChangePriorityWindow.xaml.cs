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
using System.Windows.Shapes;
using System.Text.RegularExpressions;

namespace ГлазкиSave
{
    public partial class ChangePriorityWindow : Window
    {
        public int NewPriority { get; private set; }

        public ChangePriorityWindow(int maxPriority)
        {
            InitializeComponent();
            PriorityTextBox.Text = maxPriority.ToString();
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            string text = PriorityTextBox.Text.Trim();
            if (text.Length == 0)
            {
                MessageBox.Show("Введите значение приоритета.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            bool isNumber = true;
            for (int i = 0; i < text.Length; i++)
            {
                if (!char.IsDigit(text[i]))
                {
                    isNumber = false;
                    break;
                }
            }

            if (!isNumber)
            {
                MessageBox.Show("Введите целое положительное число.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int value = int.Parse(text);
            if (value <= 0)
            {
                MessageBox.Show("Приоритет должен быть больше нуля.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            NewPriority = value;
            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}