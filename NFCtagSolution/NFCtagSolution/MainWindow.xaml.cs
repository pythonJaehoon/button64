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

namespace NFCtagSolution
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private const int Rows = 8;
        private const int Cols = 8;
        private bool[,] buttonStates = new bool[Rows, Cols];

        public MainWindow()
        {
            InitializeComponent();
            CreateButtonGrid();
        }

        private void CreateButtonGrid()
        {
            // Grid 행/열 정의
            for (int i = 0; i < Rows; i++)
                MainGrid.RowDefinitions.Add(new RowDefinition());

            for (int j = 0; j < Cols; j++)
                MainGrid.ColumnDefinitions.Add(new ColumnDefinition());

            // 버튼 생성
            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Cols; j++)
                {
                    Button btn = new Button
                    {
                        Content = $"{i},{j}",
                        Tag = (i, j)
                    };
                    btn.Click += Button_Click;

                    Grid.SetRow(btn, i);
                    Grid.SetColumn(btn, j);
                    MainGrid.Children.Add(btn);
                }
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is ValueTuple<int, int> pos)
            {
                int row = pos.Item1;
                int col = pos.Item2;

                // 상태 토글
                buttonStates[row, col] = !buttonStates[row, col];

                // 콘솔 출력
                Console.WriteLine($"Button[{row},{col}] 선택됨: {buttonStates[row, col]}");

                // 버튼 색상 변경
                btn.Background = buttonStates[row, col] ? System.Windows.Media.Brushes.LightBlue : null;
            }
        }
    }

}