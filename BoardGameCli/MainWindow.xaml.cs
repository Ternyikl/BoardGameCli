using Google.Protobuf;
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

namespace BoardGameCli
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Statisztika statisztika = new Statisztika();
        private List<BoardGame> boardgames = new List<BoardGame>();
 
        public MainWindow()
        {
            InitializeComponent();
            boardgames = statisztika.ImportData();
            LoadData();
            cb_Category.ItemsSource = statisztika.Categories(boardgames);
        }

        private void LoadData()
        {
            boardgames = statisztika.ImportData();
            lb_boardGames.ItemsSource = boardgames;
        }

        private void btn_rendeles_Click(object sender, RoutedEventArgs e)
        {
            string name = tb_Name.Text.Trim();
            string category = cb_Category.SelectedItem as string ?? "";
            string playerText = tb_PlayerCount.Text.Trim();

            if (name == "" || category == "" || playerText == "")
            {
                MessageBox.Show("Minden mezőt ki kell tölteni!");
                return;
            }

            if (!int.TryParse(playerText, out int playerCount) || playerCount <= 0)
            {
                MessageBox.Show("A játékosok száma csak pozitív egész szám lehet!");
                return;
            }

            try
            {
                statisztika.AddBoardGame(name, category, playerCount);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Nem sikerült a felvétel: {ex.Message}");
                return;
            }

            LoadData();

            tb_Name.Clear();
            tb_PlayerCount.Clear();
            cb_Category.SelectedIndex = -1;

            MessageBox.Show("A társasjáték felvétele sikeres!");
        }
    }
}