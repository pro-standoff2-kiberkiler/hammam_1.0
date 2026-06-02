using System;
using System.Collections.Generic;
using System.ComponentModel;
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
using System.Collections.Generic;

namespace хаммам
{
    public partial class MainWindow : Window
    {
        private int priceMargarita = 450;
        private int pricePepperoni = 550;
        private int priceHawaii = 500;
        private int priceCola = 200;
        private int priceJuice = 150;
        private int priceWater = 100;
        private int priceDelivery = 150;
        private int priceCheese = 75;
        private int priceMush = 200;
        private int pricePepper = 150;

        public MainWindow()
        {
            InitializeComponent();
        }
        private int GetPizzaPrice()
        {
            if (MargaritaRbtn.IsChecked == true)
                return priceMargarita;
            if (PepperoniRbtn.IsChecked == true)
                return pricePepperoni;
            else
                return priceHawaii;
        }

        private string GetPizzaName()
        {
            if (MargaritaRbtn.IsChecked == true)
                return "Маргарита";
            if (PepperoniRbtn.IsChecked == true)
                return "Пепперони";
            else
                return "Гавайская";
        }

        private int GetQuantity()
        {
            if (int.TryParse(QuantityTb.Text, out int quantity))
                return quantity;
            return 1;      
        }

        private int GetDrinkPrice()
        {
            if (DrinkChbx.IsChecked != true)
                return 0;

            if (ColaRbtn.IsChecked == true)
                return priceCola;
            if (JuiceRbtn.IsChecked == true)
                return priceJuice;
            else
                return priceWater;
        }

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
        

        private bool HasDiscount()
        {
            return promo.Text.ToLower() == "pizza";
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
                QuantityTb.Text = (quantity - 1).ToString();
                UpdateTotal();
            }
        }
        private void PlusBtn_Click(object sender, RoutedEventArgs e)
        {
            int quantity = GetQuantity();
            if (quantity < 10)
            {
                QuantityTb.Text = (quantity + 1).ToString();
                UpdateTotal();
            }
        }
        private void
            DrinkChbx_Click(object sender, RoutedEventArgs e)
        {
            bool isEnabled = DrinkChbx.IsChecked == true;
            DrinkPanel.IsEnabled = isEnabled;
            UpdateTotal();
        }
        
        private string GetDeliveryName()
        {
            if (Dostavka.IsChecked == true)
            {
                return "Доставка";
            }
            else
            {
                return "Самовывоз";
            }
        }
        private int GetDeliveryPrice()
        {
            if (Dostavka.IsChecked == true)
                return priceDelivery;

            return 0;
        }
        //private int GetCheesePrice()
        //{
        //    if (CheesRbtn.IsChecked == true)
        //        return priceCheese;

        //    return 0;
        //}
        private int GetExtraPrice()
        {
            int total = 0;

            if (CheesRbtn.IsChecked == true)
                total += priceCheese;

            if (MushroomsRbtn.IsChecked == true)
                total += priceMush;

            if (pepperRbtn.IsChecked == true)
                total += pricePepper;

            return total;
        }

        private string GetExtraName()
        {
            List<string> extras = new List<string>();

            if (CheesRbtn.IsChecked == true)
                extras.Add("Сыр");

            if (MushroomsRbtn.IsChecked == true)
                extras.Add("Грибы");

            if (pepperRbtn.IsChecked == true)
                extras.Add("Халапеньо");

            if (extras.Count == 0)
                return "не выбрано";

            return string.Join(", ", extras);
        }


        private void UpdateTotal()
        {
            int pizzaPrice = GetPizzaPrice();
            int quantity = GetQuantity();
            int drinkPrice = GetDrinkPrice();
            int deliveryPrice = GetDeliveryPrice();
            //int CheesePrice = GetCheesePrice();
            //int extraPrice = GetExtraPrice();
            int total = (pizzaPrice * quantity) + drinkPrice + deliveryPrice + GetExtraPrice();
            if (HasDiscount())
            {
                total = (int)(total * 0.9);
            }

            TotalTl.Text = $"ИТОГО: {total} руб.";
            if (total > 1000)
            {
                TotalTl.Foreground = Brushes.Green;
            }
            else
            {
                TotalTl.Foreground = Brushes.Red;
            }
        }

        private void OrderBtn_Click(object sender, RoutedEventArgs e)
        {
            string pizzaName = GetPizzaName();
            string extraName = GetExtraName();
            string deliveryName = GetDeliveryName();
            int quant = GetQuantity();
            string drinkName = GetDrinkName();
            int total = (GetPizzaPrice() * quant) + GetDrinkPrice() + GetDeliveryPrice() + GetExtraPrice();
            if (HasDiscount())
            {
                total = (int)(total * 0.9);
            }


            string message = "ВАШ ЗАКАЗ\n" +
                            $"Пицца: {pizzaName}, {quant} шт.\n" +
                            $"Напиток: {drinkName}\n" +
                            $"Способ получения: {deliveryName} \n" +
                            $"Доп. ингредиенты: {extraName} \n" +
                            $"Сумма: {total} руб.\n" +
                            "Спасибо за заказ";
            MessageBox.Show(message, "Заказ оформлен", MessageBoxButton.OK, MessageBoxImage.Information);
            ResetAll();
        }

        private void RessertBtn_Click(object sender, RoutedEventArgs e)
        {
            ResetAll();
        }
        private void ResetAll()
        {
            MargaritaRbtn.IsChecked = true;
            QuantityTb.Text = "1";
            DrinkChbx.IsChecked = false;
            WaterRbtn.IsChecked = true;
            DrinkPanel.IsEnabled = false;
            CheesRbtn.IsChecked = false;
            MushroomsRbtn.IsChecked = false;
            pepperRbtn.IsChecked = false;
            Dostavka.IsChecked = false;
            promo.Text = " ";
            UpdateTotal();
        }
    }
}
