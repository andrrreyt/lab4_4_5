using System;
using System.Windows;

namespace SeriesCalculatorApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {

                double x = double.Parse(XValueTextBox.Text);
                int n = int.Parse(NTermsTextBox.Text);

                if (n <= 0)
                {
                    MessageBox.Show("Количество членов должно быть больше 0!", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }


                double sum = 0;
                for (int k = 0; k <= n; k++)
                {
                    double denominator = (2 * k - 1);
                    if (denominator == 0)
                    {
                        continue;
                    }

                    sum += Math.Cos(k / 4.0) / denominator * Math.Pow(x, 4);
                }

                ResultTextBox.Text = sum.ToString("F6");
            }
            catch (FormatException)
            {
                MessageBox.Show("Пожалуйста, введите корректные числовые значения!", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}