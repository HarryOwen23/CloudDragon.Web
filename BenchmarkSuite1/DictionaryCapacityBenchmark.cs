using System.Collections.Generic;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using Microsoft.VSDiagnostics;

namespace CloudDragon.Benchmarks
{
    [CPUUsageDiagnoser]
    [MemoryDiagnoser]
    public class DictionaryCapacityBenchmark
    {
        [Benchmark]
        public Dictionary<string, int> CreateDictionaryWithoutCapacity()
        {
            // Typical pattern found in tests and some classes
            var d = new Dictionary<string, int>();
            d["STR"] = 15;
            d["DEX"] = 14;
            d["CON"] = 13;
            d["INT"] = 12;
            d["WIS"] = 10;
            d["CHA"] = 8;
            return d;
        }

        [Benchmark]
        public Dictionary<string, int> CreateDictionaryWithCapacity()
        {
            var d = new Dictionary<string, int>(6);
            d["STR"] = 15;
            d["DEX"] = 14;
            d["CON"] = 13;
            d["INT"] = 12;
            d["WIS"] = 10;
            d["CHA"] = 8;
            return d;
        }
    }
}