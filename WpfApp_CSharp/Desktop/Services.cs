using System;
using System.Threading;
using System.Threading.Tasks;
using WpfApp_CSharp.Desktop.Interop;

namespace WpfApp_CSharp.Desktop.Services
{
    public interface ISimulationService
    {
        Task<SimulationOutput> ExecuteAnalysisAsync(
            SimulationInput input,
            double[] gridNodes,
            IProgress<int>? progress = null,
            CancellationToken cancellationToken = default);
    }

    public class SimulationService : ISimulationService
    {
        public Task<SimulationOutput> ExecuteAnalysisAsync(
            SimulationInput input,
            double[] gridNodes,
            IProgress<int>? progress = null,
            CancellationToken cancellationToken = default)
        {
            // Offload heavy native calculation to a ThreadPool thread so WPF UI stays responsive
            return Task.Run(() =>
            {
                cancellationToken.ThrowIfCancellationRequested();
                progress?.Report(10);

                // --- Production call to your live C++ MathEngine.dll ---
                int code = NativeSimulationMethods.RunThermalAnalysis(
                    ref input,
                    gridNodes,
                    gridNodes.Length,
                    out var result);

                progress?.Report(100);

                if (code != 0 || result.StatusCode != 0)
                {
                    throw new InvalidOperationException(
                        $"Native solver returned error code {code} (Status: {result.StatusCode})");
                }

                return result;
            }, cancellationToken);
        }
    }
}
