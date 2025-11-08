using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace RPM_9
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<int> mas1 = new List<int>();
        List<int> mas2 = new List<int>();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btn_Output_Click(object sender, RoutedEventArgs e)
        {
            if (mas1.Count != 0 && mas2.Count != 0)
            {
                Dictionary<int, int> output = new Dictionary<int, int>();
                if (mas1.Count >= mas2.Count)
                {
                    for (int i = 0; i < mas2.Count; i++)
                    {
                        if (mas1[i] > mas2[i]) output.Add(i, mas1[i]);
                    }
                }
                else
                {
                    for (int i = 0; i < mas1.Count; i++)
                    {
                        if (mas1[i] > mas2[i]) output.Add(i, mas1[i]);
                    }
                }

                string text = "";

                int count = output.Count;

                foreach (var item in output)
                {
                    text += $"{item.Key}-й: {item.Value}\n";
                }
                text += $"\nВсего: {count}";

                MessageBox.Show(text, "Результат");
            }
            else MessageBox.Show("Заполните оба массива хотя бы одним элементом", "Предупреждение");
        }

        private void btn_Info_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Заданы два массива. Проверить, сколько элементов первого массива превосходят соответствующие элементы второго массива.", "О программе");
        }

        private void btn_Exit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btn_Add_Click(object sender, RoutedEventArgs e)
        {
            if (cb_Mas.SelectedIndex != -1)
            {
                if (!string.IsNullOrEmpty(tb_Value.Text))
                {
                    int value = Convert.ToInt32(tb_Value.Text);
                    switch (cb_Mas.SelectedIndex)
                    {
                        case 0:
                            mas1.Add(value);
                            lbox_mas1.ItemsSource = null;
                            lbox_mas1.ItemsSource = mas1;
                            break;

                        case 1:
                            mas2.Add(value);
                            lbox_mas2.ItemsSource = null;
                            lbox_mas2.ItemsSource = mas2;
                            break;
                    }
                }
                else MessageBox.Show("Заполните поле!", "Предупреждение");
            }
            else MessageBox.Show("Выберите массив!", "Предупреждение");
        }

        private void btn_Remove_Click(object sender, RoutedEventArgs e)
        {
            if (lbox_mas1.SelectedIndex != -1)
            {
                mas1.RemoveAt(lbox_mas1.SelectedIndex);
                lbox_mas1.ItemsSource = null;
                lbox_mas1.ItemsSource = mas1;
            }
            else if (lbox_mas2.SelectedIndex != -1)
            {
                mas2.RemoveAt(lbox_mas2.SelectedIndex);
                lbox_mas2.ItemsSource = null;
                lbox_mas2.ItemsSource = mas2;
            }
            else MessageBox.Show("Выберите элемент", "Предупреждение");
        }

        private void PreviewTextInput_InputTB(object sender, TextCompositionEventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            string newText = textBox.Text.Insert(textBox.SelectionStart, e.Text);

            if (e.Text == "-")
            {
                if (textBox.SelectionStart != 0 || textBox.Text.Contains("-"))
                {
                    e.Handled = true;
                    return;
                }
            }

            if (textBox.Text.Contains("-") && textBox.SelectionStart > 0 && e.Text == "-") e.Handled = true;
        }

        private void PreviewKeyDown_InputTB(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Back || e.Key == Key.OemMinus || (e.Key >= Key.D0 && e.Key <= Key.D9)) return;
            else e.Handled = true;
        }
    }
}