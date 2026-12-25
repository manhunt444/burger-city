using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Speech.Synthesis;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BurgerCity
{
    public partial class MainForm : Form
    {
        Random rng = new Random();
        public MainForm()
        {
            InitializeComponent();
            KeyPreview = true;
            KeyDown += AppForm_KeyDown;
            ShowPanel(panelStart);
            clbToppings.Items.Clear();
            clbToppings.Items.AddRange(new object[] {
                "Сыр", "Соус", "Бекон", "Огурцы", "Халапеньо"
            });
        }

        private void AppForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                if (panelCheckout.Visible) ShowPanel(panelMenu);
                else if (panelMenu.Visible) ShowPanel(panelStart);
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Enter)
            {
                if (panelCheckout.Visible) btnPay_Click(sender, e);
                else if (panelMenu.Visible) btnAddToCart_Click(sender, e);
                e.Handled = true;
            }
        }

        private void ShowPanel(Panel panelToShow)
        {
            panelStart.Visible = false;
            panelMenu.Visible = false;
            panelCheckout.Visible = false;
            panelReceipt.Visible = false;

            panelToShow.Visible = true;
            panelToShow.BringToFront();
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            ShowPanel(panelMenu);
        }

        private void panelMenu_VisibleChanged(object sender, EventArgs e)
        {
            if (panelMenu.Visible)
            {
                lstMenu.Items.Clear();
                foreach (var item in DataStore.Menu)
                    lstMenu.Items.Add(item.Name);
            }
        }

        private void lstMenu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstMenu.SelectedIndex < 0) return;
            var item = DataStore.Menu[lstMenu.SelectedIndex];
            lblDescription.Text = item.Description;
            lblCalories.Text = $"Калорийность: {item.Calories} ккал";
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (lstMenu.SelectedIndex < 0) return;
            var item = DataStore.Menu[lstMenu.SelectedIndex];

            var toppings = clbToppings.CheckedItems.Cast<string>().ToList();
            decimal toppingsPrice = toppings.Sum(t => DataStore.ToppingPrices.ContainsKey(t) ? DataStore.ToppingPrices[t] : 0);

            var chosen = new Item
            {
                Name = item.Name,
                Description = item.Description,
                Calories = item.Calories,
                Price = item.Price + toppingsPrice,
                Toppings = toppings
            };
            DataStore.Cart.Add(chosen);
            MessageBox.Show($"Добавлено: {chosen.Name}");
            for (int i = 0; i < clbToppings.Items.Count; i++)
                clbToppings.SetItemChecked(i, false);
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            if (DataStore.Cart.Count == 0)
            {
                SystemSounds.Exclamation.Play();
                MessageBox.Show("Корзина пуста!");
                return;
            }

            var order = new Order
            {
                Number = DataStore.NextOrderNumber++,
                Items = new List<Item>(DataStore.Cart),
                Status = "Новый"
            };

            DataStore.Orders.Add(order);
            DataStore.Cart.Clear();

            // Показываем чек
            lblOrderNumber.Text = $"Заказ №{order.Number} оплачен!\nОжидайте.";
            ShowPanel(panelReceipt);

            SystemSounds.Exclamation.Play();
            StartCollectAnimation();
        }

        private void btnContinue_Click(object sender, EventArgs e)
        {
            ShowPanel(panelMenu);
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            ShowPanel(panelStart);
        }
        private void UpdateCartView()
        {
            rtbCart.Clear();
            rtbCart.SelectionFont = new Font(rtbCart.Font, FontStyle.Bold);
            rtbCart.AppendText("=== ВАШ ЗАКАЗ ===\n\n");
            rtbCart.SelectionFont = new Font(rtbCart.Font, FontStyle.Regular);

            if (DataStore.Cart.Count == 0)
            {
                rtbCart.AppendText("Корзина пуста.\n");
                lblTotal.Text = "Итого: 0 ₽";
                return;
            }

            decimal total = 0;
            int index = 1;

            foreach (var item in DataStore.Cart)
            {
                rtbCart.SelectionFont = new Font(rtbCart.Font, FontStyle.Bold);
                rtbCart.AppendText($"{index}. {item.Name}\n");
                rtbCart.SelectionFont = new Font(rtbCart.Font, FontStyle.Regular);

                rtbCart.AppendText($"   Состав: {item.Description}\n");
                rtbCart.AppendText($"   Калорийность: {item.Calories} ккал\n");

                if (item.Toppings != null && item.Toppings.Count > 0)
                    rtbCart.AppendText($"   Добавки: {string.Join(", ", item.Toppings)}\n");

                rtbCart.AppendText($"   Цена: {item.Price} ₽\n\n");

                total += item.Price;
                index++;
            }

            lblTotal.Text = $"Итого: {total} ₽";
        }

        private void panelCheckout_VisibleChanged(object sender, EventArgs e)
        {
            if (panelCheckout.Visible)
                UpdateCartView();
        }

        private void btnOpenCart_Click(object sender, EventArgs e)
        {
            if (DataStore.Cart.Count == 0)
            {
                MessageBox.Show("Корзина пуста! Добавьте блюда.");
                return;
            }
            UpdateCartView();
            ShowPanel(panelCheckout);
        }
        private void StartCollectAnimation()
        {
            progressCollect.Value = 0;
            timerCollect.Start();
        }

        private void timerCollect_Tick(object sender, EventArgs e)
        {
            if (progressCollect.Value <= 90) progressCollect.Value += rng.Next(1, 7);
            if (progressCollect.Value >= 90 && progressCollect.Value < 100) progressCollect.Value += 1;
            if (progressCollect.Value >= 100)
            {
                timerCollect.Stop();
                PlayOrderSound(DataStore.Orders.Last().Number);
                MessageBox.Show($"Заказ №{DataStore.Orders.Last().Number} Готов! Приятного аппетита!");
                ShowPanel(panelStart);
            }
        }
        private void PlayOrderSound(int number)
        {
            var synth = new SpeechSynthesizer();
            synth.SpeakAsync($"Заказ номер {number} готов. Приятного аппетита.");
        }
    }
}

