using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace CiscoSms.AgentMonitor.ViewModels   // <-- change to your namespace
{
    public sealed class AgentMonitorViewModel : INotifyPropertyChanged
    {
        // ===== Router context =====
        private string _routerName = "Router 205";
        public string RouterName
        {
            get => _routerName;
            set => Set(ref _routerName, value);
        }

        private string _routerIp = "192.168.205.1";
        public string RouterIp
        {
            get => _routerIp;
            set => Set(ref _routerIp, value);
        }

        private string _slot = "Cellular0/0/0";
        public string Slot
        {
            get => _slot;
            set => Set(ref _slot, value);
        }

        private string _agentStatus = "Running";
        public string AgentStatus
        {
            get => _agentStatus;
            set => Set(ref _agentStatus, value);
        }

        private string _routerStatus = "Online";
        public string RouterStatus
        {
            get => _routerStatus;
            set => Set(ref _routerStatus, value);
        }

        private string _queueStatus = "OK";
        public string QueueStatus
        {
            get => _queueStatus;
            set => Set(ref _queueStatus, value);
        }

        // ===== Worker stats =====
        private string _workerPid = "PID 1234";
        public string WorkerPid
        {
            get => _workerPid;
            set => Set(ref _workerPid, value);
        }

        private string _lastHeartbeat = "—";
        public string LastHeartbeat
        {
            get => _lastHeartbeat;
            set => Set(ref _lastHeartbeat, value);
        }

        private string _lastLoopDuration = "—";
        public string LastLoopDuration
        {
            get => _lastLoopDuration;
            set => Set(ref _lastLoopDuration, value);
        }

        private string _lastSshOk = "—";
        public string LastSshOk
        {
            get => _lastSshOk;
            set => Set(ref _lastSshOk, value);
        }

        private string _lastSshError = "None";
        public string LastSshError
        {
            get => _lastSshError;
            set => Set(ref _lastSshError, value);
        }

        // ===== Outbox =====
        private int _outboxPending;
        public int OutboxPending
        {
            get => _outboxPending;
            set => Set(ref _outboxPending, value);
        }

        private string _lastSentAt = "—";
        public string LastSentAt
        {
            get => _lastSentAt;
            set => Set(ref _lastSentAt, value);
        }

        private string _lastSendError = "none";
        public string LastSendError
        {
            get => _lastSendError;
            set => Set(ref _lastSendError, value);
        }

        // ===== Inbound =====
        private int _lastInboundId;
        public int LastInboundId
        {
            get => _lastInboundId;
            set => Set(ref _lastInboundId, value);
        }

        private string _lastInboundTime = "—";
        public string LastInboundTime
        {
            get => _lastInboundTime;
            set => Set(ref _lastInboundTime, value);
        }

        private int _newInboundLast10Min;
        public int NewInboundLast10Min
        {
            get => _newInboundLast10Min;
            set => Set(ref _newInboundLast10Min, value);
        }

        private string _lastParseError = "none";
        public string LastParseError
        {
            get => _lastParseError;
            set => Set(ref _lastParseError, value);
        }

        // ===== Logs =====
        public ObservableCollection<AgentLogEntry> Logs { get; } = new();

        private bool _autoScroll = true;
        public bool AutoScroll
        {
            get => _autoScroll;
            set => Set(ref _autoScroll, value);
        }

        // Commands
        public ICommand ClearLogsCommand { get; }
        public ICommand TestSshCommand { get; }
        public ICommand TestSmsViewAllCommand { get; }
        public ICommand RefreshNowCommand { get; }

        public AgentMonitorViewModel()
        {
            ClearLogsCommand = new RelayCommand(_ => Logs.Clear());
            TestSshCommand = new RelayCommand(_ => AddInfo("agent", "[TEST] SSH test triggered"));
            TestSmsViewAllCommand = new RelayCommand(_ => AddInfo("agent", "[TEST] lte sms view all triggered"));
            RefreshNowCommand = new RelayCommand(_ => AddInfo("agent", "[TEST] manual refresh"));

            // Dummy values so UI isn’t empty
            AddInfo("agent", "worker loop started");
            AddInfo("agent", "inbound sync: inserted 1 message(s)");
            LastHeartbeat = DateTime.Now.ToString("HH:mm:ss");
            LastLoopDuration = "120 ms";
            LastSshOk = DateTime.Now.ToString("HH:mm:ss");
            OutboxPending = 0;
        }

        public void AddInfo(string source, string message)
        {
            Logs.Add(new AgentLogEntry
            {
                Time = DateTime.Now.ToString("HH:mm:ss"),
                Level = "INFO",
                Source = source,
                Message = message
            });
        }

        // ===== Log model =====
        public sealed class AgentLogEntry
        {
            public string Time { get; set; } = "";
            public string Level { get; set; } = "INFO";
            public string Source { get; set; } = "agent";
            public string Message { get; set; } = "";
        }

        // ===== INotifyPropertyChanged =====
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        private bool Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
        {
            if (Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(name);
            return true;
        }
    }

    public sealed class RelayCommand : ICommand
    {
        private readonly Action<object?> _execute;
        private readonly Func<object?, bool>? _canExecute;

        public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;
        public void Execute(object? parameter) => _execute(parameter);

        public event EventHandler? CanExecuteChanged;
        public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
