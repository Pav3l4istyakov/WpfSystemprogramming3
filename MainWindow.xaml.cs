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

namespace WpfSystemprogramming3
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void StartProgressBarThread_Click(object sender, RoutedEventArgs e)
        {
            ProgressBarProgress.Value = 0;
            Thread progressThread = new Thread(() =>
            {
                for (int i = 0; i <= 100; i++)
                {
                    Thread.Sleep(50); 
                    Dispatcher.Invoke(() => ProgressBarProgress.Value = i); 
                }
            });
            progressThread.Start();
        }


        private void StartHighPriorityThread_Click(object sender, RoutedEventArgs e)
        {
            Thread highPriorityThread = new Thread(() =>
            {
                for (int i = 0; i < 5; i++)
                {
                    Thread.Sleep(1000);
                    if (Thread.CurrentThread.Priority == ThreadPriority.Normal)
                        Thread.CurrentThread.Priority = ThreadPriority.Highest;
                    else
                        Thread.CurrentThread.Priority = ThreadPriority.Normal;

                    Dispatcher.Invoke(() => TextCurrentPriority.Text = $"Текущий приоритет: {Thread.CurrentThread.Priority}");
                }
            });
            highPriorityThread.Start();
        }
            private void TryUpdateWithoutDispatcher_Click(object sender, RoutedEventArgs e)
            {
            Thread unsafeThread = new Thread(() =>
            {
                try
                {
                    TextDebugInfo.Text = "Обновляю UI напрямую.";
                }
                catch (InvalidOperationException ex)
                {
                    Dispatcher.Invoke(() => TextDebugInfo.Text = $"Ошибка: {ex.Message}");
                }
            });

            unsafeThread.Start();
        }
    }
}
