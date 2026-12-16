//#include "pch.h" // Remove this line if you turned off Precompiled Headers
//#include <algorithm>
//
//#pragma pack(push, 8)
//struct SimulationInput
//{
//    int Iterations;
//    double StepSize;
//    double InitialTemperature;
//};
//
//struct SimulationOutput
//{
//    double PeakStress;
//    double FinalTemperature;
//    int StatusCode;
//};
//#pragma pack(pop)
//
//extern "C" __declspec(dllexport) int __cdecl RunThermalAnalysis(
//    SimulationInput* input,
//    double* nodeTemperatures,
//    int nodeCount,
//    SimulationOutput* output)
//{
//    if (!input || !nodeTemperatures || !output || nodeCount <= 0)
//        return -1;
//
//    double maxTemp = input->InitialTemperature;
//
//    for (int i = 0; i < nodeCount; ++i)
//    {
//        nodeTemperatures[i] = input->InitialTemperature + (i * input->StepSize * input->Iterations);
//        maxTemp = (std::max)(maxTemp, nodeTemperatures[i]);
//    }
//
//    output->FinalTemperature = maxTemp;
//    output->PeakStress = maxTemp * 1.25;
//    output->StatusCode = 0;
//
//    return 0;
//}

// Inside dllmain.cpp
#include "pch.h"
#include <algorithm>
#include <thread>
#include <chrono>

#pragma pack(push, 8)
struct SimulationInput
{
    int Iterations;
    double StepSize;
    double InitialTemperature;
};

struct SimulationOutput
{
    double PeakStress;
    double FinalTemperature;
    int StatusCode;
};
#pragma pack(pop)

extern "C" __declspec(dllexport) int __cdecl RunThermalAnalysis(
    SimulationInput* input,
    double* nodeTemperatures,
    int nodeCount,
    SimulationOutput* output)
{
    if (!input || !nodeTemperatures || !output || nodeCount < 3)
        return -1;

    // 1. Set left boundary heat source (100°C) and interior to InitialTemperature
    nodeTemperatures[0] = 100.0;
    for (int i = 1; i < nodeCount; ++i)
        nodeTemperatures[i] = input->InitialTemperature;

    const double alpha = 0.25;
    double* nextTemps = new double[nodeCount];
    nextTemps[0] = nodeTemperatures[0];
    nextTemps[nodeCount - 1] = nodeTemperatures[nodeCount - 1];

    // 2. Run finite-difference heat conduction across Iterations
    for (int step = 0; step < input->Iterations; ++step)
    {
        for (int i = 1; i < nodeCount - 1; ++i)
        {
            nextTemps[i] = nodeTemperatures[i] +
                alpha * input->StepSize * (nodeTemperatures[i - 1] - 2.0 * nodeTemperatures[i] + nodeTemperatures[i + 1]);
        }
        for (int i = 1; i < nodeCount - 1; ++i)
            nodeTemperatures[i] = nextTemps[i];
    }

    delete[] nextTemps;

    // 3. Calculate PeakStress from the actual temperature gradient across the nodes
    double maxTemp = nodeTemperatures[0];
    double minTemp = nodeTemperatures[0];
    for (int i = 1; i < nodeCount; ++i)
    {
        if (nodeTemperatures[i] > maxTemp) maxTemp = nodeTemperatures[i];
        if (nodeTemperatures[i] < minTemp) minTemp = nodeTemperatures[i];
    }

    // Notice how PeakStress and FinalTemperature now react dynamically to your UI inputs!
    output->FinalTemperature = nodeTemperatures[nodeCount / 2]; // Center node temperature
    output->PeakStress = (maxTemp - minTemp) * 3.14159;         // Dynamic thermal stress
    output->StatusCode = 0;

    return 0;
}