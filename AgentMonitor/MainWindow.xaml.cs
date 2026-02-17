using AgentMonitor;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AgentMonitor
{
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            this.InitializeComponent();
            RootFrame.Navigate(typeof(AgentMonitorPage));
        }
    }
}