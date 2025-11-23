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

namespace lab9
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly Manuscript _manuscript;
        private readonly PrintingHouse _printer;
        private readonly MarketingDept _marketing;

        public MainWindow()
        {
            InitializeComponent();


            _manuscript = new Manuscript();
            _printer = new PrintingHouse();
            _marketing = new MarketingDept();


            _marketing.MessageGenerated += AppendLog;
            _printer.MessageGenerated += AppendLog;
            

            _manuscript.ReadyForPublishing += OnReadyForPublishing;
            _manuscript.ReviewFailed += OnReviewFailed;


            _manuscript.PublicationActions += () =>
            {
                _marketing.MarketingDept_Event();
            };

            _manuscript.PublicationActions += async () =>
            {
                await _printer.PrintingHouse_Event();
            };
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            LogTextBox.Clear();
            var title = TitleTextBox.Text?.Trim();
            AppendLog($"Починаємо процес публікації{(string.IsNullOrEmpty(title) ? "" : $" — '{title}'")}.");

            if (AuthorCheckBox.IsChecked == true)
            {
                AppendLog("Автор: підтверджено.");
                _manuscript.ApproveAuthor();
            }
            else
            {
                AppendLog("Автор: НЕ підтверджено.");
            }

            if (EditorCheckBox.IsChecked == true)
            {
                AppendLog("Редактор: підтверджено.");
                _manuscript.ApproveEditor();
            }
            else
            {
                AppendLog("Редактор: НЕ підтверджено.");
            }

            if (AuthorCheckBox.IsChecked != true || EditorCheckBox.IsChecked != true)
            {
                _manuscript.Reject();
                AppendLog("Система: Публікацію відхилено (не всі підтвердження).");
            }
        }

        private void OnReadyForPublishing()
        {
            Dispatcher.Invoke(() => AppendLog("Система: Рукопис готовий для публікації."));
        }

        private void OnReviewFailed()
        {
            Dispatcher.Invoke(() => AppendLog("Система: Рецензія провалена (ReviewFailed)."));
        }

        private void AppendLog(string message)
        {
            var ts = DateTime.Now.ToString("HH:mm:ss");
            LogTextBox.AppendText($"[{ts}] {message}{Environment.NewLine}");
            LogTextBox.ScrollToEnd();
        }

    }
}