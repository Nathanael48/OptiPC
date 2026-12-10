using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using OptiPC.Core.Models;
using OptiPC.Core.Services;

namespace OptiPC.Core.Data
{
    public class DatabaseContainer
    {
        public List<Installation> Installations { get; set; } = new();
        public List<SystemEntity> Systems { get; set; } = new();
        public List<HardwareProfile> HardwareProfiles { get; set; } = new();
        public List<ConfigurationSnapshot> Configurations { get; set; } = new();
        public List<BenchmarkRun> BenchmarkRuns { get; set; } = new();
        public List<Recommendation> Recommendations { get; set; } = new();
        public List<OptimizationSession> OptimizationSessions { get; set; } = new();
        public List<SettingChange> SettingChanges { get; set; } = new();
    }

    public class OptiPCDatabase
    {
        private static readonly object _lock = new();
        private DatabaseContainer _container = new();
        private readonly string _storageFilePath;

        public OptiPCDatabase(string? customPath = null)
        {
            if (string.IsNullOrEmpty(customPath))
            {
                string appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                string optiDir = Path.Combine(appData, "OptiPC");
                Directory.CreateDirectory(optiDir);
                _storageFilePath = Path.Combine(optiDir, "optipc_database.json");
            }
            else
            {
                _storageFilePath = customPath;
            }

            LoadOrCreate();
        }

        public string StoragePath => _storageFilePath;

        private void LoadOrCreate()
        {
            lock (_lock)
            {
                if (File.Exists(_storageFilePath))
                {
                    try
                    {
                        string json = File.ReadAllText(_storageFilePath);
                        var loaded = JsonSerializer.Deserialize<DatabaseContainer>(json);
                        if (loaded != null && loaded.Systems.Count > 0)
                        {
                            _container = loaded;
                            return;
                        }
                    }
                    catch { }
                }

                // If file doesn't exist or is empty, seed with the Capstone dataset
                SeedDefaultData();
                Save();
            }
        }

        public void Save()
        {
            lock (_lock)
            {
                try
                {
                    var options = new JsonSerializerOptions { WriteIndented = true };
                    string json = JsonSerializer.Serialize(_container, options);
                    File.WriteAllText(_storageFilePath, json);
                }
                catch { }
            }
        }

        #region Table Accessors

        public IReadOnlyList<Installation> Installations => _container.Installations;
        public IReadOnlyList<SystemEntity> Systems => _container.Systems;
        public IReadOnlyList<HardwareProfile> HardwareProfiles => _container.HardwareProfiles;
        public IReadOnlyList<ConfigurationSnapshot> Configurations => _container.Configurations;
        public IReadOnlyList<BenchmarkRun> BenchmarkRuns => _container.BenchmarkRuns;
        public IReadOnlyList<Recommendation> Recommendations => _container.Recommendations;
        public IReadOnlyList<OptimizationSession> OptimizationSessions => _container.OptimizationSessions;
        public IReadOnlyList<SettingChange> SettingChanges => _container.SettingChanges;

        #endregion

        #region Insert / Upsert Operations

        public void AddInstallation(Installation inst)
        {
            lock (_lock)
            {
                _container.Installations.RemoveAll(x => x.InstallationId == inst.InstallationId);
                _container.Installations.Add(inst);
                Save();
            }
        }

        public void AddSystem(SystemEntity sys, HardwareProfile hw, ConfigurationSnapshot config)
        {
            lock (_lock)
            {
                _container.Systems.RemoveAll(x => x.SystemId == sys.SystemId);
                _container.Systems.Add(sys);

                _container.HardwareProfiles.RemoveAll(x => x.SystemId == sys.SystemId);
                _container.HardwareProfiles.Add(hw);

                _container.Configurations.RemoveAll(x => x.ConfigurationId == config.ConfigurationId);
                _container.Configurations.Add(config);
                Save();
            }
        }

        public void AddBenchmarkRun(BenchmarkRun run)
        {
            lock (_lock)
            {
                _container.BenchmarkRuns.RemoveAll(x => x.BenchmarkId == run.BenchmarkId);
                _container.BenchmarkRuns.Add(run);
                Save();
            }
        }

        public void AddRecommendations(IEnumerable<Recommendation> recs)
        {
            lock (_lock)
            {
                _container.Recommendations.AddRange(recs);
                Save();
            }
        }

        public void AddOptimizationSession(OptimizationSession session)
        {
            lock (_lock)
            {
                _container.OptimizationSessions.RemoveAll(x => x.SessionId == session.SessionId);
                _container.OptimizationSessions.Add(session);

                foreach (var c in session.Changes)
                {
                    _container.SettingChanges.RemoveAll(x => x.ChangeId == c.ChangeId);
                    _container.SettingChanges.Add(c);
                }
                Save();
            }
        }

        public void UpdateOptimizationSession(OptimizationSession session)
        {
            lock (_lock)
            {
                var existing = _container.OptimizationSessions.FirstOrDefault(x => x.SessionId == session.SessionId);
                if (existing != null)
                {
                    existing.OptimizedScore = session.OptimizedScore;
                    existing.PercentChange = session.PercentChange;
                    existing.RolledBack = session.RolledBack;
                }
                Save();
            }
        }

        #endregion

        #region Query Helpers

        public (SystemEntity? sys, HardwareProfile? hw, ConfigurationSnapshot? cfg, BenchmarkRun? bench) GetSystemData(string systemId)
        {
            lock (_lock)
            {
                var sys = _container.Systems.FirstOrDefault(s => s.SystemId == systemId);
                var hw = _container.HardwareProfiles.FirstOrDefault(h => h.SystemId == systemId);
                var cfg = _container.Configurations.OrderByDescending(c => c.CapturedAt).FirstOrDefault(c => c.SystemId == systemId);
                var bench = _container.BenchmarkRuns.OrderByDescending(b => b.CreatedAt).FirstOrDefault(b => b.SystemId == systemId);
                return (sys, hw, cfg, bench);
            }
        }

        public List<(SystemEntity sys, HardwareProfile hw, ConfigurationSnapshot cfg, BenchmarkRun bench)> GetAllCandidateSystems()
        {
            lock (_lock)
            {
                var list = new List<(SystemEntity, HardwareProfile, ConfigurationSnapshot, BenchmarkRun)>();
                foreach (var sys in _container.Systems)
                {
                    var hw = _container.HardwareProfiles.FirstOrDefault(h => h.SystemId == sys.SystemId);
                    var cfg = _container.Configurations.OrderByDescending(c => c.CapturedAt).FirstOrDefault(c => c.SystemId == sys.SystemId);
                    var bench = _container.BenchmarkRuns.OrderByDescending(b => b.CreatedAt).FirstOrDefault(b => b.SystemId == sys.SystemId);

                    if (hw != null && cfg != null && bench != null)
                    {
                        list.Add((sys, hw, cfg, bench));
                    }
                }
                return list;
            }
        }

        #endregion

        #region Seed Data Generation

        private void SeedDefaultData()
        {
            var instId = "inst-smsu-capstone-default";
            _container.Installations.Add(new Installation
            {
                InstallationId = instId,
                ClientVersion = "1.0.0",
                ConsentVersion = "1.0",
                CreatedAt = DateTime.UtcNow.AddDays(-14)
            });

            // 1. System A (Slide 5: Intel Core i5-11400H, RTX 3050 Ti, 16GB, Score 8,120)
            AddCandidateRecord(
                systemId: "sys-peer-a",
                instId: instId,
                name: "System A (Comparable Laptop)",
                osEdition: "Windows 11 Home 64-bit",
                osBuild: "22631",
                systemType: "Laptop",
                cpuModel: "11th Gen Intel(R) Core(TM) i5-11400H @ 2.70GHz",
                cpuCores: 6,
                gpuModel: "NVIDIA GeForce RTX 3050 Ti Laptop GPU",
                gpuVram: "4 GB GDDR6",
                ramGb: 16,
                storageType: "NVMe SSD",
                storageCap: 512,
                powerPlan: "Balanced",
                gameMode: true,
                hags: false,
                gameDvr: true,
                visualFx: "Custom / Balanced",
                startupCount: 7,
                compositeScore: 8120.0,
                cpuScore: 8100.0,
                gpuScore: 8150.0,
                memScore: 8080.0,
                diskScore: 8140.0
            );

            // 2. System B (Slide 5: Score 8,540)
            AddCandidateRecord(
                systemId: "sys-peer-b",
                instId: instId,
                name: "System B (Optimized Services)",
                osEdition: "Windows 11 Home 64-bit",
                osBuild: "22631",
                systemType: "Laptop",
                cpuModel: "11th Gen Intel(R) Core(TM) i5-11400H @ 2.70GHz",
                cpuCores: 6,
                gpuModel: "NVIDIA GeForce RTX 3050 Ti Laptop GPU",
                gpuVram: "4 GB GDDR6",
                ramGb: 16,
                storageType: "NVMe SSD",
                storageCap: 512,
                powerPlan: "High Performance",
                gameMode: true,
                hags: false,
                gameDvr: false,
                visualFx: "Best Performance",
                startupCount: 4,
                compositeScore: 8540.0,
                cpuScore: 8590.0,
                gpuScore: 8480.0,
                memScore: 8520.0,
                diskScore: 8560.0
            );

            // 3. System C (Slide 5: Score 8,910 - Best Matching Configuration!)
            AddCandidateRecord(
                systemId: "sys-peer-c",
                instId: instId,
                name: "System C (Fully Tuned - Best Match)",
                osEdition: "Windows 11 Pro 64-bit",
                osBuild: "26100",
                systemType: "Laptop",
                cpuModel: "11th Gen Intel(R) Core(TM) i5-11400H @ 2.70GHz",
                cpuCores: 6,
                gpuModel: "NVIDIA GeForce RTX 3050 Ti Laptop GPU",
                gpuVram: "4 GB GDDR6",
                ramGb: 16,
                storageType: "NVMe SSD",
                storageCap: 512,
                powerPlan: "High Performance",
                gameMode: true,
                hags: true,
                gameDvr: false,
                visualFx: "Best Performance",
                startupCount: 3,
                compositeScore: 8910.0,
                cpuScore: 8960.0,
                gpuScore: 8890.0,
                memScore: 8870.0,
                diskScore: 8920.0
            );

            // 4. System D (Close Tier Laptop: i7-11800H, RTX 3060, 16GB)
            AddCandidateRecord(
                systemId: "sys-peer-d",
                instId: instId,
                name: "System D (Laptop i7-11800H)",
                osEdition: "Windows 11 Home 64-bit",
                osBuild: "22631",
                systemType: "Laptop",
                cpuModel: "11th Gen Intel(R) Core(TM) i7-11800H @ 2.30GHz",
                cpuCores: 8,
                gpuModel: "NVIDIA GeForce RTX 3060 Laptop GPU",
                gpuVram: "6 GB GDDR6",
                ramGb: 16,
                storageType: "NVMe SSD",
                storageCap: 1024,
                powerPlan: "High Performance",
                gameMode: true,
                hags: true,
                gameDvr: false,
                visualFx: "Best Performance",
                startupCount: 4,
                compositeScore: 9280.0,
                cpuScore: 9340.0,
                gpuScore: 9250.0,
                memScore: 9200.0,
                diskScore: 9310.0
            );

            // 5. System E (Desktop AMD Ryzen 7 5800X, RTX 3070, 32GB)
            AddCandidateRecord(
                systemId: "sys-peer-e",
                instId: instId,
                name: "System E (Desktop Workstation)",
                osEdition: "Windows 11 Pro 64-bit",
                osBuild: "26100",
                systemType: "Desktop",
                cpuModel: "AMD Ryzen 7 5800X 8-Core Processor",
                cpuCores: 8,
                gpuModel: "NVIDIA GeForce RTX 3070",
                gpuVram: "8 GB GDDR6",
                ramGb: 32,
                storageType: "NVMe SSD",
                storageCap: 2048,
                powerPlan: "Ultimate Performance",
                gameMode: true,
                hags: true,
                gameDvr: false,
                visualFx: "Best Performance",
                startupCount: 2,
                compositeScore: 10450.0,
                cpuScore: 10500.0,
                gpuScore: 10600.0,
                memScore: 10200.0,
                diskScore: 10400.0
            );
        }

        private void AddCandidateRecord(
            string systemId, string instId, string name,
            string osEdition, string osBuild, string systemType,
            string cpuModel, int cpuCores, string gpuModel, string gpuVram, int ramGb,
            string storageType, int storageCap,
            string powerPlan, bool gameMode, bool hags, bool gameDvr, string visualFx, int startupCount,
            double compositeScore, double cpuScore, double gpuScore, double memScore, double diskScore)
        {
            var sys = new SystemEntity
            {
                SystemId = systemId,
                InstallationId = instId,
                OsEdition = osEdition,
                OsBuild = osBuild,
                SystemType = systemType,
                CreatedAt = DateTime.UtcNow.AddDays(-10)
            };

            var hw = new HardwareProfile
            {
                HardwareProfileId = $"hw-{systemId}",
                SystemId = systemId,
                CpuModel = cpuModel,
                CpuCores = cpuCores,
                CpuLogicalCores = cpuCores * 2,
                GpuModel = gpuModel,
                GpuVram = gpuVram,
                RamCapacity = ramGb,
                StorageType = storageType,
                StorageCapacityGb = storageCap,
                StorageModel = $"{storageType} {storageCap}GB"
            };

            var cfg = new ConfigurationSnapshot
            {
                ConfigurationId = $"cfg-{systemId}",
                SystemId = systemId,
                PowerPlan = powerPlan,
                GameMode = gameMode,
                Hags = hags,
                GameDvrEnabled = gameDvr,
                VisualFxSetting = visualFx,
                StartupCount = startupCount,
                SelectedServiceProfile = "Optimized",
                CapturedAt = DateTime.UtcNow.AddDays(-10)
            };
            cfg.SettingsMap["name"] = name;
            cfg.SettingsMap["power_plan"] = powerPlan;
            cfg.SettingsMap["game_mode"] = gameMode ? "Enabled" : "Disabled";
            cfg.SettingsMap["hags"] = hags ? "Enabled" : "Disabled";
            cfg.SettingsMap["game_dvr_enabled"] = gameDvr ? "Enabled" : "Disabled";

            var bench = new BenchmarkRun
            {
                BenchmarkId = $"bench-{systemId}",
                SystemId = systemId,
                ConfigurationId = cfg.ConfigurationId,
                BenchmarkVersion = BenchmarkHarness.CurrentVersion,
                CompositeScore = compositeScore,
                CpuScore = cpuScore,
                GpuScore = gpuScore,
                MemoryScore = memScore,
                StorageScore = diskScore,
                LatencyMs = 0.22,
                RunTime = 6.2,
                TestConditions = "AC power, baseline idle",
                CreatedAt = DateTime.UtcNow.AddDays(-10)
            };

            _container.Systems.Add(sys);
            _container.HardwareProfiles.Add(hw);
            _container.Configurations.Add(cfg);
            _container.BenchmarkRuns.Add(bench);
        }

        #endregion
    }
}
