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

namespace pizza
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private int priceMargarita = 450;
        private int pricePepperoni = 550;
        private int priceHawaii = 500;
        private int priceCola = 100;
        private int priceJuice = 80;
        private int priceWater = 50;
        public MainWindow()
        {
            InitializeComponent();
        }
        //получаем цену выбранной пиццы 
        private int GetPizzaPrice()
        {
            if(MargaritaRbtn.IsChecked == true)
                return priceMargarita;
            if(PepperoniRbtn.IsChecked == true)
                return pricePepperoni;
            else
                return priceHawaii;
        }

        //получаем название пиццы
        private string GetPizzaName()
        {
            
            if(MargaritaRbtn.IsChecked == true)
                return "Маргарита";
            if(PepperoniRbtn.IsChecked == true)
                return "Пепперони";
            else
                return "Гавайская";
        }

        //получаем количество
        private int GetQuantity()
        {
            if(int.TryParse(Quantitytb.Text, out int quantity))
                return quantity;
            return 1;
        }
        //получаем цену напитков
        private int GetDrinkPrice()
        {
            if (DrinkChbx.IsChecked != true)
                return 0;
            if(ColaRbtn.IsChecked == true)
                return priceCola;
            if(JuiceRbtn.IsChecked == true)
                return priceJuice;
            else
                return priceWater;
        }
        //получаем названия напитков
        private string GetDrinkName()
        {
            if (DrinkChbx.IsChecked != true)
                return "не выбран";
            if (ColaRbtn.IsChecked == true)
                return "Кола";
            if (JuiceRbtn.IsChecked == true)
                return "Сок";
            else
                return "Вода";
        }

        private void UpdateTotal()
        {
            int pizzaPrice = GetPizzaPrice();
            int quantity = GetQuantity();
            int drinkPrice = GetDrinkPrice();
            int total = (pizzaPrice * quantity) + drinkPrice;

            totalTl.Text = $"ИТОГО: {total} руб";
        }
        private void AnyParameter_Changed(object sender, RoutedEventArgs e)
        {
            UpdateTotal();
        }
        private void MinusBtn_Click(object sender, RoutedEventArgs e)
        {
            int quantity = GetQuantity();
            if (quantity > 1)
            {
                Quantitytb.Text = (quantity-1).ToString();
                UpdateTotal();
            }
        }
        private void PlusBtn_Click(object sender, RoutedEventArgs e)
        {
            int quantity = GetQuantity();
            if (quantity < 10)
            {
                Quantitytb.Text = (quantity + 1).ToString();
                UpdateTotal();
            }
        }

        private void DrinkChbx_Click(object sender, RoutedEventArgs e)
        {
            bool isEnabled = DrinkChbx.IsChecked == true;
            DrinkPanel.IsEnabled = isEnabled;
            UpdateTotal();
        }


        private void OrderBtn_Click(object sender, RoutedEventArgs e)
        {
            string pizzaName = GetPizzaName();
            int quat = GetQuantity();
            string drinkName = GetDrinkName();
            int total = (GetPizzaPrice() * quat) + GetDrinkPrice();

            string message = "ВАШ ЗАКАЗ\n" +
                            $"Пицца: {pizzaName}, {quat} шт.\n" +
                            $"Напиток: {drinkName}\n" +
                            $"Сумма {total} руб.\n" +
                            $"Спасибо за заказ";
            MessageBox.Show(message, "Заказ оформлен", MessageBoxButton.OK, MessageBoxImage.Information);
            ResetAll();

        }

        private void ReserBtn_Click(object sender, RoutedEventArgs e)
        {

        }
        private void ResetAll()
        {
            MargaritaRbtn.IsChecked = true;
            Quantitytb.Text = "1";
            DrinkChbx.IsChecked = false;
            ColaRbtn.IsChecked = true;
            DrinkPanel.IsEnabled = false;
            UpdateTotal();
        }
    }
}
