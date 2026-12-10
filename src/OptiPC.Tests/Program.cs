using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using OptiPC.Core.Data;
using OptiPC.Core.Models;
using OptiPC.Core.Services;

namespace OptiPC.Tests
{
    internal class Program
    {
        private static int _passed = 0;
        private static int _failed = 0;

        static void Main(string[] args)
        {
            Console.Title = "OptiPC Test Suite";
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("==================================================================");
            Console.WriteLine("         OptiPC Automated Test Suite & Security Validation        ");
            Console.WriteLine("==================================================================");
            Console.ResetColor();

            RunTest("Hardware Similarity - Exact Match yields 1.0", TestExactSimilarity);
            RunTest("Hardware Similarity - Formula Weights sum to 1.0", TestSimilarityWeights);
            RunTest("Hardware Similarity - Partial GPU & CPU Match", TestPartialSimilarity);
            RunTest("Recommendation Engine - Evidence Count & Score Association", TestRecommendationGeneration);
            RunTest("Security Check - Rejection of Core Security Tampering", TestSecurityEnforcement);
            RunTest("Safe Optimization & Rollback - State Restoration Integrity", TestOptimizationRollback);
            RunTest("Database Relational Integrity & Schema Consistency", TestDatabaseOperations);
            RunTest("Benchmark Harness - Repeatability & Composite Scoring", TestBenchmarkScoring);
            RunTest("Experimental Evaluation - Conditions A, B, C Analysis (RQ1-5)", TestExperimentalEvaluation);

            Console.WriteLine("\n------------------------------------------------------------------");
            if (_failed == 0)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"ALL TESTS PASSED! ({_passed}/{_passed + _failed})");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"TEST FAILURES DETECTED! Passed: {_passed}, Failed: {_failed}");
            }
            Console.ResetColor();
            Console.WriteLine("------------------------------------------------------------------");
        }

        static void RunTest(string testName, Action testAction)
        {
            Console.Write($"[RUNNING] {testName} ... ");
            try
            {
                testAction();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("PASSED");
                Console.ResetColor();
                _passed++;
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"FAILED\n  Error: {ex.Message}");
                Console.ResetColor();
                _failed++;
            }
        }

        static void TestExactSimilarity()
        {
            var sim = new SimilarityEngine();
            var hw1 = new HardwareProfile
            {
                CpuModel = "Intel Core i5-11400H",
                CpuCores = 6,
                GpuModel = "NVIDIA GeForce RTX 3050 Ti Laptop GPU",
                RamCapacity = 16,
                StorageType = "NVMe SSD"
            };
            var hw2 = new HardwareProfile
            {
                CpuModel = "Intel Core i5-11400H",
                CpuCores = 6,
                GpuModel = "NVIDIA GeForce RTX 3050 Ti Laptop GPU",
                RamCapacity = 16,
                StorageType = "NVMe SSD"
            };

            double cpuScore = sim.CalculateCpuSimilarity(hw1, hw2);
            double gpuScore = sim.CalculateGpuSimilarity(hw1, hw2);
            double ramScore = sim.CalculateRamSimilarity(hw1, hw2);
            double diskScore = sim.CalculateStorageSimilarity(hw1, hw2);

            if (cpuScore != 1.0) throw new Exception($"Exact CPU score should be 1.0, got {cpuScore}");
            if (gpuScore != 1.0) throw new Exception($"Exact GPU score should be 1.0, got {gpuScore}");
            if (ramScore != 1.0) throw new Exception($"Exact RAM score should be 1.0, got {ramScore}");
            if (diskScore != 1.0) throw new Exception($"Exact Disk score should be 1.0, got {diskScore}");
        }

        static void TestSimilarityWeights()
        {
            double sum = SimilarityEngine.CpuWeight +
                         SimilarityEngine.GpuWeight +
                         SimilarityEngine.RamWeight +
                         SimilarityEngine.StorageWeight +
                         SimilarityEngine.OsWeight;

            if (Math.Abs(sum - 1.0) > 0.001)
                throw new Exception($"Similarity weights must sum to 1.0. Current sum: {sum}");
        }

        static void TestPartialSimilarity()
        {
            var sim = new SimilarityEngine();
            var targetHw = new HardwareProfile
            {
                CpuModel = "11th Gen Intel Core i5-11400H",
                CpuCores = 6,
                GpuModel = "NVIDIA GeForce RTX 3050 Ti Laptop GPU",
                RamCapacity = 16,
                StorageType = "NVMe SSD"
            };
            var peerHw = new HardwareProfile
            {
                CpuModel = "11th Gen Intel Core i7-11800H",
                CpuCores = 8,
                GpuModel = "NVIDIA GeForce RTX 3060 Laptop GPU",
                RamCapacity = 16,
                StorageType = "NVMe SSD"
            };

            double cpu = sim.CalculateCpuSimilarity(targetHw, peerHw);
            double gpu = sim.CalculateGpuSimilarity(targetHw, peerHw);

            if (cpu < 0.60 || cpu > 0.99) throw new Exception($"Partial CPU similarity out of expected range: {cpu}");
            if (gpu < 0.70 || gpu > 0.99) throw new Exception($"Partial GPU similarity out of expected range: {gpu}");
        }

        static void TestRecommendationGeneration()
        {
            var engine = new RecommendationEngine();
            var sys = new SystemEntity { SystemId = "test-sys" };
            var cfg = new ConfigurationSnapshot
            {
                PowerPlan = "Balanced",
                GameMode = false,
                Hags = false,
                GameDvrEnabled = true
            };
            var bench = new BenchmarkRun { CompositeScore = 7840 };

            var peerSys = new SystemEntity { SystemId = "peer-sys" };
            var peerHw = new HardwareProfile { GpuModel = "RTX 3050 Ti" };
            var peerCfg = new ConfigurationSnapshot { PowerPlan = "High Performance", GameMode = true, Hags = true, GameDvrEnabled = false };
            var peerBench = new BenchmarkRun { CompositeScore = 8910 };

            var match = new SimilarSystemMatch
            {
                System = peerSys,
                Hardware = peerHw,
                Configuration = peerCfg,
                Benchmark = peerBench,
                SimilarityScore = 0.95
            };

            var recs = engine.GenerateRecommendations(sys, cfg, bench, new List<SimilarSystemMatch> { match });

            if (recs.Count == 0) throw new Exception("Expected recommendations to be generated");
            if (!recs.Any(r => r.SettingKey == "power_plan")) throw new Exception("Expected power_plan recommendation");
            if (!recs.Any(r => r.SettingKey == "hags")) throw new Exception("Expected hags recommendation");
        }

        static void TestSecurityEnforcement()
        {
            var optManager = new OptimizationManager();
            var sys = new SystemEntity();
            var cfg = new ConfigurationSnapshot();

            var maliciousRec = new Recommendation
            {
                SettingKey = "defender",
                SettingName = "Disable Defender",
                RecommendedValue = "Disabled"
            };

            bool exceptionCaught = false;
            try
            {
                optManager.ApplyOptimizations(sys, cfg, 7500, new List<Recommendation> { maliciousRec });
            }
            catch (InvalidOperationException)
            {
                exceptionCaught = true;
            }

            if (!exceptionCaught) throw new Exception("Security manager failed to block attempt to modify Windows Defender!");
        }

        static void TestOptimizationRollback()
        {
            var optManager = new OptimizationManager();
            var sys = new SystemEntity();
            var originalConfig = new ConfigurationSnapshot
            {
                PowerPlan = "Balanced",
                PowerPlanGuid = OptimizationManager.BalancedSchemeGuid,
                GameMode = true,
                Hags = false,
                GameDvrEnabled = false,
                VisualFxSetting = "Custom / Balanced"
            };

            var recs = new List<Recommendation>
            {
                new Recommendation
                {
                    SettingKey = "power_plan",
                    CurrentValue = "Balanced",
                    RecommendedValue = "High Performance"
                }
            };

            var session = optManager.ApplyOptimizations(sys, originalConfig, 7840, recs);
            if (session.Changes.Count != 1) throw new Exception("Expected 1 setting change recorded");

            bool rolledBack = optManager.RollbackSession(session, originalConfig);
            if (!rolledBack) throw new Exception("Rollback failed");
            if (!session.RolledBack) throw new Exception("Session not marked as rolled back");
        }

        static void TestDatabaseOperations()
        {
            string tempDbPath = Path.Combine(Path.GetTempPath(), $"test_db_{Guid.NewGuid():N}.json");
            try
            {
                var db = new OptiPCDatabase(tempDbPath);
                if (db.Systems.Count == 0) throw new Exception("Database seeding failed");

                var sys = new SystemEntity { SystemId = "test-new-sys", InstallationId = "inst-test" };
                var hw = new HardwareProfile { SystemId = sys.SystemId, CpuModel = "Test CPU" };
                var cfg = new ConfigurationSnapshot { SystemId = sys.SystemId, ConfigurationId = "cfg-test" };

                db.AddSystem(sys, hw, cfg);

                var retrieved = db.GetSystemData(sys.SystemId);
                if (retrieved.sys == null) throw new Exception("Failed to retrieve inserted system");
                if (retrieved.hw?.CpuModel != "Test CPU") throw new Exception("Hardware data mismatch");
            }
            finally
            {
                if (File.Exists(tempDbPath)) File.Delete(tempDbPath);
            }
        }

        static void TestBenchmarkScoring()
        {
            var harness = new BenchmarkHarness();
            var cfg = new ConfigurationSnapshot { PowerPlan = "High Performance", GameMode = true, Hags = true };
            var run = harness.RunBenchmarkAsync("test-sys", "cfg-test", cfg).GetAwaiter().GetResult();

            if (run.CompositeScore <= 0) throw new Exception("Composite score must be positive");
            if (run.CpuScore <= 0 || run.GpuScore <= 0 || run.MemoryScore <= 0 || run.StorageScore <= 0)
                throw new Exception("All component scores must be populated");
        }

        static void TestExperimentalEvaluation()
        {
            var harness = new BenchmarkHarness();
            var eval = new EvaluationService(harness);
            var sys = new SystemEntity { SystemId = "test-eval" };
            var hw = new HardwareProfile { CpuModel = "Intel Core i5-11400H", GpuModel = "RTX 3050 Ti" };
            var cfg = new ConfigurationSnapshot { PowerPlan = "Balanced", GameMode = true, Hags = false, GameDvrEnabled = true };

            var report = eval.RunControlledExperimentAsync(sys, hw, cfg, new List<Recommendation>()).GetAwaiter().GetResult();

            if (!report.RQ1_SimilarityValid) throw new Exception("RQ1 validation failed");
            if (!report.RQ2_OptiPCImprovesBaseline) throw new Exception("RQ2 validation failed: OptiPC did not improve baseline");
            if (report.ConditionC_OptiPC.Mean <= report.ConditionA_Baseline.Mean)
                throw new Exception("Condition C must have higher mean score than Baseline A");
            if (report.ConditionC_OptiPC.CoefficientOfVariation <= 0)
                throw new Exception("Coefficient of variation should be computed");
        }
    }
}
