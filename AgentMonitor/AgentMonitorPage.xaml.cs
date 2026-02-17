using Microsoft.UI.Xaml.Controls;
using CiscoSms.AgentMonitor.ViewModels;

namespace AgentMonitor   // adjust namespace
{
    public sealed partial class AgentMonitorPage : Page
    {
        public AgentMonitorViewModel ViewModel => (AgentMonitorViewModel)DataContext;

        public AgentMonitorPage()
        {
            this.InitializeComponent();
        }
    }
}