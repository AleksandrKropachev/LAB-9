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

namespace WpfApp1
{
    
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double x = Convert.ToDouble(txtX.Text);
                double y = Convert.ToDouble(txtY.Text);

                double x1 = Convert.ToDouble(txtX1.Text);
                double y1 = Convert.ToDouble(txtY1.Text);

                Point p = new Point(x, y);
                Point p1 = new Point(x1, y1);

                Point copy = new Point(p);

                StringBuilder sb = new StringBuilder();

                sb.AppendLine("p: " + copy);
                sb.AppendLine("p1: " + p1);

                int a = (int)p;
                sb.AppendLine("int: " + a);

                double d = p;
                sb.AppendLine("double: " + d);

                sb.AppendLine("p: " + p);

                sb.AppendLine(
                    "Расстояние до начала координат: " +
                    p.DistanceToOrigin());

                p--;

                sb.AppendLine("После --: " + p);

                Point swapped = !p;

                p = swapped;

                sb.AppendLine("Swap: " + p);

                Point res1 = p - 2;

                sb.AppendLine("p - 2: " + res1);

                Point res2 = 5 - p;

                sb.AppendLine("5 - p: " + res2);

                double dist = p - p1;

                sb.AppendLine(
                    "Расстояние от p до p1: " + dist);

                txtResult.Text = sb.ToString();
                kot.Visibility = Visibility.Visible;
            }
            catch
            {
                MessageBox.Show(
                    "Введите корректные числа!",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}
