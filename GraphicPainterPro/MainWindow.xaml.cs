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


namespace GraphicPainterPro
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void DrawButton_Click(object sender, RoutedEventArgs e)
        {
            double x1 = double.Parse(TxtX1.Text);
            double y1 = double.Parse(TxtY1.Text);
            double x2 = double.Parse(TxtX2.Text);
            double y2 = double.Parse(TxtY2.Text);

            Shape shape;
            string selectedType = (ShapeTypeCombo.SelectedItem as ComboBoxItem).Content.ToString();

            switch (selectedType)
            {
                case "Line":
                    shape = new Line { X1 = x1, Y1 = y1, X2 = x2, Y2 = y2 };
                    break;
                case "Rectangle":
                    shape = new Rectangle { Width = Math.Abs(x2 - x1), Height = Math.Abs(y2 - y1) };
                    Canvas.SetLeft(shape, Math.Min(x1, x2));
                    Canvas.SetTop(shape, Math.Min(y1, y2));
                    break;
                default:
                    shape = new Ellipse { Width = Math.Abs(x2 - x1), Height = Math.Abs(y2 - y1) };
                    Canvas.SetLeft(shape, Math.Min(x1, x2));
                    Canvas.SetTop(shape, Math.Min(y1, y2));
                    break;
            }

            shape.Stroke = Brushes.Black;
            shape.StrokeThickness = ThicknessSlider.Value;
            MainCanvas.Children.Add(shape);
        }
        private void ClearButton_Click(object sender, RoutedEventArgs e) => MainCanvas.Children.Clear();

    
        private void DrawFlower_Click(object sender, RoutedEventArgs e)
        {
            double centerX = MainCanvas.ActualWidth / 2;
            double centerY = MainCanvas.ActualHeight / 2;

     
            Line stem = new Line
            {
                X1 = centerX,
                Y1 = centerY,
                X2 = centerX,
                Y2 = centerY + 150,
                Stroke = Brushes.Green,
                StrokeThickness = 5
            };
            MainCanvas.Children.Add(stem);
            for (int i = 0; i < 6; i++)
            {
                Ellipse petal = new Ellipse { Width = 60, Height = 30, Fill = Brushes.Pink, Opacity = 0.8 };
                RotateTransform rotate = new RotateTransform(i * 60, 0, 15);
                petal.RenderTransform = rotate;

                Canvas.SetLeft(petal, centerX);
                Canvas.SetTop(petal, centerY - 15);
                MainCanvas.Children.Add(petal);
            }
            Ellipse core = new Ellipse { Width = 40, Height = 40, Fill = Brushes.Yellow };
            Canvas.SetLeft(core, centerX - 20);
            Canvas.SetTop(core, centerY - 20);
            MainCanvas.Children.Add(core);
        }
    }
}
