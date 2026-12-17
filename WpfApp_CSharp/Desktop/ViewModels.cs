using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using WpfApp_CSharp.Desktop.Interop;
using WpfApp_CSharp.Desktop.Services;
using WpfApp_CSharp.Desktop.Commands;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using WpfApp_CSharp.Desktop.Data;

namespace WpfApp_CSharp.Desktop.ViewModels
{
    public class SimulationViewModel : INotifyPropertyChanged
    {
        private readonly ISimulationService _simulationService;
        private CancellationTokenSource? _cts;

        private bool _isBusy;
        private int _progressValue;
        private string _statusMessage = "Ready";
        private string _resultSummary = "No results yet.";

        public SimulationViewModel() : this(new SimulationService()) { }
        public ObservableCollection<SimulationRecord> History { get; } = new();

        private SimulationRecord? _selectedSimulation;
        public SimulationRecord? SelectedSimulation
        {
            get => _selectedSimulation;
            set
            {
                if (_selectedSimulation == value) return;
                _selectedSimulation = value;
                OnPropertyChanged();
                CommandManager.InvalidateRequerySuggested();
            }
        }

        public SimulationViewModel(ISimulationService simulationService)
        {
            _simulationService = simulationService;
            RunCommand = new AsyncRelayCommand(RunSimulationAsync, () => !IsBusy);
            CancelCommand = new RelayCommand(CancelSimulation, () => IsBusy);
            DeleteCommand = new AsyncRelayCommand(DeleteSelectedAsync, () => !IsBusy && SelectedSimulation != null);
            _ = LoadHistoryAsync(); // Load saved rows from SQLite on startup
        }

        private async Task LoadHistoryAsync()
        {
            using var db = new SimulationDbContext();
            await db.Database.EnsureCreatedAsync(); // Automatically creates simulations.db & table!

            var records = await db.SimulationRecords
                .AsNoTracking() // Read-only performance optimization!
                .OrderByDescending(r => r.RunDate)
                .ToListAsync();

            History.Clear();
            foreach (var item in records)
                History.Add(item);
        }

        public bool IsBusy
        {
            get => _isBusy;
            set
            {
                if (_isBusy == value) return;
                _isBusy = value;
                OnPropertyChanged();
                CommandManager.InvalidateRequerySuggested(); // Refreshes Run/Cancel/Delete button states
            }
        }

        public int ProgressValue
        {
            get => _progressValue;
            set { _progressValue = value; OnPropertyChanged(); }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set { _statusMessage = value; OnPropertyChanged(); }
        }

        public string ResultSummary
        {
            get => _resultSummary;
            set { _resultSummary = value; OnPropertyChanged(); }
        }

        public ICommand RunCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand DeleteCommand { get; }

        private async Task DeleteSelectedAsync()
        {
            if (SelectedSimulation == null) return;

            var recordToRemove = SelectedSimulation;
            await SimulationDbContext.DeleteRecordAsync(recordToRemove.Id);

            History.Remove(recordToRemove);
            SelectedSimulation = null;
            StatusMessage = $"Deleted record #{recordToRemove.Id}.";
        }

        private async Task RunSimulationAsync()
        {
            IsBusy = true;
            ProgressValue = 0;
            StatusMessage = "Running Fortran/C++ solver...";
            _cts = new CancellationTokenSource();

            // Progress<T> captures the UI SynchronizationContext automatically!
            var progress = new Progress<int>(percent =>
            {
                ProgressValue = percent;
                StatusMessage = $"Calculating... {percent}%";
            });

            try
            {
                var input = new SimulationInput
                {
                    Iterations = 1000,
                    StepSize = 0.05,
                    InitialTemperature = 22.0
                };
                double[] nodes = new double[500];

                SimulationOutput output = await _simulationService.ExecuteAnalysisAsync(
                    input, nodes, progress, _cts.Token);
                // Save result to SQLite via Entity Framework Core
                using (var db = new SimulationDbContext())
                {
                    var record = new SimulationRecord
                    {
                        RunDate = DateTime.Now,
                        Iterations = input.Iterations,
                        PeakStress = output.PeakStress,
                        FinalTemperature = output.FinalTemperature
                    };

                    db.SimulationRecords.Add(record);
                    await db.SaveChangesAsync();

                    // Insert at top of ObservableCollection -> DataGrid updates automatically!
                    History.Insert(0, record);
                }

                // Safely back on UI thread here
                ResultSummary = $"Peak Stress: {output.PeakStress:F2} MPa | Final Temp: {output.FinalTemperature:F1} °C";
                StatusMessage = "Completed successfully.";
            }
            catch (OperationCanceledException)
            {
                StatusMessage = "Simulation canceled by user.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
                _cts.Dispose();
                _cts = null;
            }
        }

        private void CancelSimulation() => _cts?.Cancel();

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}