using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.InteropServices;

namespace WpfApp_CSharp.Desktop.Interop
{
    // Matches a C++ struct or Fortran derived type (TYPE)
    [StructLayout(LayoutKind.Sequential)]
    public struct SimulationInput
    {
        public int Iterations;
        public double StepSize;
        public double InitialTemperature;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct SimulationOutput
    {
        public double PeakStress;
        public double FinalTemperature;
        public int StatusCode;
    }

    internal static class NativeSimulationMethods
    {
        // Note: Use CallingConvention.Cdecl for standard C/C++ or StdCall/Cdecl depending on your Fortran compiler
        [DllImport("MathEngine.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int RunThermalAnalysis(
            ref SimulationInput input,
            double[] nodeTemperatures,   // Marshaled automatically as double*
            int nodeCount,
            out SimulationOutput output);
    }

}
