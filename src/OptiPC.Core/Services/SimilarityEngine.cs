using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using OptiPC.Core.Models;

namespace OptiPC.Core.Services
{
    public class SimilarityEngine
    {
        // Weights as defined in Phase 6 of the Capstone Proposal:
        public const double CpuWeight = 0.35;
        public const double GpuWeight = 0.35;
        public const double RamWeight = 0.15;
        public const double StorageWeight = 0.10;
        public const double OsWeight = 0.05;

        /// <summary>
        /// Calculates the similarity score between a target system and a candidate system.
        /// </summary>
        public SimilarSystemMatch CalculateSimilarity(
            SystemEntity targetSystem, HardwareProfile targetHw, ConfigurationSnapshot targetConfig, BenchmarkRun targetBench,
            SystemEntity candidateSystem, HardwareProfile candidateHw, ConfigurationSnapshot candidateConfig, BenchmarkRun candidateBench)
        {
            double cpuSim = CalculateCpuSimilarity(targetHw, candidateHw);
            double gpuSim = CalculateGpuSimilarity(targetHw, candidateHw);
            double ramSim = CalculateRamSimilarity(targetHw, candidateHw);
            double storageSim = CalculateStorageSimilarity(targetHw, candidateHw);
            double osSim = CalculateOsSimilarity(targetSystem, candidateSystem);

            double totalSim = (CpuWeight * cpuSim) +
                              (GpuWeight * gpuSim) +
                              (RamWeight * ramSim) +
                              (StorageWeight * storageSim) +
                              (OsWeight * osSim);

            return new SimilarSystemMatch
            {
                System = candidateSystem,
                Hardware = candidateHw,
                Configuration = candidateConfig,
                Benchmark = candidateBench,
                SimilarityScore = Math.Round(Math.Clamp(totalSim, 0.0, 1.0), 4),
                CpuSimilarity = Math.Round(cpuSim, 3),
                GpuSimilarity = Math.Round(gpuSim, 3),
                RamSimilarity = Math.Round(ramSim, 3),
                StorageSimilarity = Math.Round(storageSim, 3),
                OsSimilarity = Math.Round(osSim, 3)
            };
        }

        /// <summary>
        /// Ranks candidate systems according to their similarity to the target system.
        /// </summary>
        public List<SimilarSystemMatch> RankCandidates(
            SystemEntity targetSystem, HardwareProfile targetHw, ConfigurationSnapshot targetConfig, BenchmarkRun targetBench,
            IEnumerable<(SystemEntity sys, HardwareProfile hw, ConfigurationSnapshot cfg, BenchmarkRun bench)> candidates)
        {
            var matches = new List<SimilarSystemMatch>();

            foreach (var c in candidates)
            {
                if (c.sys.SystemId == targetSystem.SystemId)
                    continue;

                var match = CalculateSimilarity(targetSystem, targetHw, targetConfig, targetBench,
                                                c.sys, c.hw, c.cfg, c.bench);
                matches.Add(match);
            }

            return matches.OrderByDescending(m => m.SimilarityScore)
                          .ThenByDescending(m => m.Benchmark.CompositeScore)
                          .ToList();
        }

        public double CalculateCpuSimilarity(HardwareProfile target, HardwareProfile candidate)
        {
            string t = target.CpuModel.Trim().ToLowerInvariant();
            string c = candidate.CpuModel.Trim().ToLowerInvariant();

            if (t == c) return 1.0;

            // Extract generation/series tokens
            bool bothIntel = t.Contains("intel") && c.Contains("intel");
            bool bothAmd = (t.Contains("amd") || t.Contains("ryzen")) && (c.Contains("amd") || c.Contains("ryzen"));

            double brandScore = (bothIntel || bothAmd) ? 0.35 : 0.0;

            // Tier matching (i3, i5, i7, i9, Ryzen 3, 5, 7, 9)
            double tierScore = 0.0;
            if (bothIntel)
            {
                bool sameTier = (t.Contains("i5") && c.Contains("i5")) ||
                                (t.Contains("i7") && c.Contains("i7")) ||
                                (t.Contains("i9") && c.Contains("i9")) ||
                                (t.Contains("i3") && c.Contains("i3"));

                bool closeTier = (t.Contains("i5") && c.Contains("i7")) || (t.Contains("i7") && c.Contains("i5")) ||
                                 (t.Contains("i7") && c.Contains("i9")) || (t.Contains("i9") && c.Contains("i7")) ||
                                 (t.Contains("i3") && c.Contains("i5")) || (t.Contains("i5") && c.Contains("i3"));

                if (sameTier) tierScore = 0.35;
                else if (closeTier) tierScore = 0.25;

                // Generation matching
                if ((t.Contains("11") && c.Contains("11")) ||
                    (t.Contains("12") && c.Contains("12")) ||
                    (t.Contains("13") && c.Contains("13")) ||
                    (t.Contains("14") && c.Contains("14")))
                {
                    tierScore += 0.20;
                }
            }
            else if (bothAmd)
            {
                bool sameTier = (t.Contains("ryzen 5") && c.Contains("ryzen 5")) ||
                                (t.Contains("ryzen 7") && c.Contains("ryzen 7")) ||
                                (t.Contains("ryzen 9") && c.Contains("ryzen 9"));

                bool closeTier = (t.Contains("ryzen 5") && c.Contains("ryzen 7")) || (t.Contains("ryzen 7") && c.Contains("ryzen 5")) ||
                                 (t.Contains("ryzen 7") && c.Contains("ryzen 9")) || (t.Contains("ryzen 9") && c.Contains("ryzen 7"));

                if (sameTier) tierScore = 0.35;
                else if (closeTier) tierScore = 0.25;
            }

            // Cores similarity
            int maxCores = Math.Max(1, Math.Max(target.CpuCores, candidate.CpuCores));
            double coreDiff = Math.Abs(target.CpuCores - candidate.CpuCores);
            double coreScore = 0.20 * (1.0 - (coreDiff / maxCores));

            return Math.Clamp(brandScore + tierScore + coreScore, 0.1, 0.90);
        }

        public double CalculateGpuSimilarity(HardwareProfile target, HardwareProfile candidate)
        {
            string t = target.GpuModel.Trim().ToLowerInvariant();
            string c = candidate.GpuModel.Trim().ToLowerInvariant();

            if (t == c) return 1.0;

            bool bothNvidia = t.Contains("nvidia") || t.Contains("geforce") || t.Contains("rtx") || t.Contains("gtx");
            bool bothCandNvidia = c.Contains("nvidia") || c.Contains("geforce") || c.Contains("rtx") || c.Contains("gtx");

            if (bothNvidia && bothCandNvidia)
            {
                // Series check
                if (t.Contains("3050") && c.Contains("3050")) return 0.95;
                if (t.Contains("3060") && c.Contains("3060")) return 0.95;
                if (t.Contains("4060") && c.Contains("4060")) return 0.95;
                if (t.Contains("3070") && c.Contains("3070")) return 0.95;
                if (t.Contains("4070") && c.Contains("4070")) return 0.95;

                // Close tier
                if ((t.Contains("3050") && c.Contains("3060")) || (t.Contains("3060") && c.Contains("3050"))) return 0.82;
                if ((t.Contains("4050") && c.Contains("3050")) || (t.Contains("3050") && c.Contains("4050"))) return 0.80;
                if (t.Contains("rtx") && c.Contains("rtx")) return 0.70;

                return 0.50;
            }

            bool tIntegrated = t.Contains("intel") || t.Contains("uhd") || t.Contains("iris") || t.Contains("vega");
            bool cIntegrated = c.Contains("intel") || c.Contains("uhd") || c.Contains("iris") || c.Contains("vega");

            if (tIntegrated && cIntegrated) return 0.80;
            if (tIntegrated != cIntegrated) return 0.20; // Discrete vs Integrated

            return 0.40;
        }

        public double CalculateRamSimilarity(HardwareProfile target, HardwareProfile candidate)
        {
            if (target.RamCapacity <= 0 || candidate.RamCapacity <= 0) return 0.5;
            if (target.RamCapacity == candidate.RamCapacity) return 1.0;

            int maxRam = Math.Max(target.RamCapacity, candidate.RamCapacity);
            double diff = Math.Abs(target.RamCapacity - candidate.RamCapacity);
            return Math.Clamp(1.0 - (diff / maxRam), 0.1, 0.9);
        }

        public double CalculateStorageSimilarity(HardwareProfile target, HardwareProfile candidate)
        {
            string t = target.StorageType.Trim().ToLowerInvariant();
            string c = candidate.StorageType.Trim().ToLowerInvariant();

            if (t == c) return 1.0;
            if (t.Contains("ssd") && c.Contains("ssd")) return 0.85; // NVMe vs SATA SSD
            if (t.Contains("hdd") || c.Contains("hdd")) return 0.30;
            return 0.70;
        }

        public double CalculateOsSimilarity(SystemEntity target, SystemEntity candidate)
        {
            double score = 0.5;
            if (target.OsEdition.Contains("11") && candidate.OsEdition.Contains("11")) score += 0.3;
            if (string.Equals(target.SystemType, candidate.SystemType, StringComparison.OrdinalIgnoreCase)) score += 0.2;
            return Math.Clamp(score, 0.0, 1.0);
        }
    }
}
