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

namespace Labo1
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public int shetA = 0;
        public int shetB = 0;

        public MainWindow()
        {
            InitializeComponent();

            Shet.Items.Add("Счет А"); //0
            Shet.Items.Add("Счет Б"); //1
            Oper.Items.Add("Пополнение счета"); // 0
            Oper.Items.Add("Снятия средств"); //1
            Oper.Items.Add("Перевод средств"); //2
            Shet.SelectedIndex = 0;
            Oper.SelectedIndex = 0;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int summ = int.Parse(textboxSumm.Text);
                if (Shet.SelectedIndex == 0)
                {
                    if (Oper.SelectedIndex == 0 && summ > 0)
                    {
                        shetA += summ;
                        textboxA.Text = shetA.ToString();
                        Pre.Foreground = Brushes.Green; Post.Foreground = Brushes.Green;
                    }
                    else if (Oper.SelectedIndex == 1 && summ > 0)
                    {
                        if (summ > shetA)
                        { MessageBox.Show("Недостаточно средств"); Pre.Foreground = Brushes.Red; Post.Foreground = Brushes.Red; }
                        else
                        {
                            shetA -= summ;
                            textboxA.Text = shetA.ToString();
                            Pre.Foreground = Brushes.Green; Post.Foreground = Brushes.Green;
                        }
                    }
                    else if (summ > 0)
                    {
                        if (summ > shetA)
                        { MessageBox.Show("На счетe недостаточно средств"); Pre.Foreground = Brushes.Red; Post.Foreground = Brushes.Red; }
                        else
                        {
                            shetA -= summ;
                            shetB += summ;
                            textboxA.Text = shetA.ToString();
                            textboxB.Text = shetB.ToString();
                            Pre.Foreground = Brushes.Green; Post.Foreground = Brushes.Green;
                        }
                    }
                    else
                    { MessageBox.Show("Сумма операции меньше или равна 0"); Pre.Foreground = Brushes.Red; Post.Foreground = Brushes.Red; }
                }
                else
                {
                    if (Oper.SelectedIndex == 0 && summ > 0)
                    {
                        shetB += summ;
                        textboxB.Text = shetB.ToString();
                        Pre.Foreground = Brushes.Green; Post.Foreground = Brushes.Green;
                    }
                    else if (Oper.SelectedIndex == 1 && summ > 0)
                    {
                        if (summ > shetB)
                        { MessageBox.Show("Недостаточно средств"); Pre.Foreground = Brushes.Red; Post.Foreground = Brushes.Red; }
                        else 
                        {
                            shetB -= summ;
                            textboxB.Text = shetB.ToString();
                            Pre.Foreground = Brushes.Green; Post.Foreground = Brushes.Green;
                        }
                    }
                    else if (summ > 0)
                    {
                        if (summ > shetB)
                        { MessageBox.Show("На счетe недостаточно средств"); Pre.Foreground = Brushes.Red; Post.Foreground = Brushes.Red; }
                        else
                        {
                            shetB -= summ;
                            shetA += summ;
                            textboxA.Text = shetA.ToString();
                            textboxB.Text = shetB.ToString();
                            Pre.Foreground = Brushes.Green; Post.Foreground = Brushes.Green;
                        }
                    }
                    else
                    { MessageBox.Show("Сумма операции меньше или равна 0"); Pre.Foreground = Brushes.Red; Post.Foreground = Brushes.Red; }
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message); Pre.Foreground = Brushes.Red; Post.Foreground = Brushes.Red; }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Контракт операции Перевод средств \r\n(Pre) Предусловие \r\nБаланс счёта отправителя >= сумме перевода \r\nСумма перевода должна быть натуральным числом\r\n(Post) Постусловие\r\nБаланс счёта отправителя уменьшился на ту сумму которую он перевёл \r\nБаланс счёта получателя увеличился на ту сумму которую ему перевели\r\n\r\nКотракт операции Пополнение счёта \r\n(Pre) Предусловие\r\nСумма пополнения должна быть натуральным числом\r\n\r\n(Post) Постусловие \r\nБаланс счёта увеличится на сумму пополнения\r\nБаланс второго счета остался неизменным\r\n\r\nКонтракт операции Снятия средств\r\n(Pre) Предусловие\r\nБаланс счёта от куда будут сняты средства больше 0\r\nСумма снятия должна быть натуральным числом\r\n(Post) Постусловие\r\nБаланс счёта уменьшиться на сумму которуая была снята \r\nБаланс второго счета остается неизменным");
        }
    }
}
