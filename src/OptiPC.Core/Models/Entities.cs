using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace OptiPC.Core.Models
{
    /// <summary>
    /// Represents a pseudonymous application installation conforming to NIST Privacy Framework.
    /// </summary>
    public class Installation
    {
        [JsonPropertyName("installation_id")]
        public string InstallationId { get; set; } = Guid.NewGuid().ToString();

        [JsonPropertyName("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [JsonPropertyName("client_version")]
        public string ClientVersion { get; set; } = "1.0.0";

        [JsonPropertyName("consent_version")]
        public string ConsentVersion { get; set; } = "1.0";
    }

    /// <summary>
    /// Represents a specific computer associated with an installation.
    /// </summary>
    public class SystemEntity
    {
        [JsonPropertyName("system_id")]
        public string SystemId { get; set; } = Guid.NewGuid().ToString();

        [JsonPropertyName("installation_id")]
        public string InstallationId { get; set; } = string.Empty;

        [JsonPropertyName("os_edition")]
        public string OsEdition { get; set; } = string.Empty;

        [JsonPropertyName("os_build")]
        public string OsBuild { get; set; } = string.Empty;

        [JsonPropertyName("system_type")]
        public string SystemType { get; set; } = "Desktop"; // Desktop or Laptop

        [JsonPropertyName("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    /// <summary>
    /// Stores normalized hardware characteristics used by the matching algorithm.
    /// </summary>
    public class HardwareProfile
    {
        [JsonPropertyName("hardware_profile_id")]
        public string HardwareProfileId { get; set; } = Guid.NewGuid().ToString();

        [JsonPropertyName("system_id")]
        public string SystemId { get; set; } = string.Empty;

        [JsonPropertyName("cpu_model")]
        public string CpuModel { get; set; } = string.Empty;

        [JsonPropertyName("cpu_cores")]
        public int CpuCores { get; set; }

        [JsonPropertyName("cpu_logical_cores")]
        public int CpuLogicalCores { get; set; }

        [JsonPropertyName("gpu_model")]
        public string GpuModel { get; set; } = string.Empty;

        [JsonPropertyName("gpu_vram")]
        public string GpuVram { get; set; } = string.Empty;

        [JsonPropertyName("gpu_driver_version")]
        public string GpuDriverVersion { get; set; } = string.Empty;

        [JsonPropertyName("ram_capacity")]
        public int RamCapacity { get; set; } // in GB

        [JsonPropertyName("storage_type")]
        public string StorageType { get; set; } = "NVMe SSD"; // NVMe SSD, SATA SSD, HDD

        [JsonPropertyName("storage_model")]
        public string StorageModel { get; set; } = string.Empty;

        [JsonPropertyName("storage_capacity_gb")]
        public int StorageCapacityGb { get; set; }
    }

    /// <summary>
    /// Represents a snapshot of relevant system configuration at a specific point in time.
    /// </summary>
    public class ConfigurationSnapshot
    {
        [JsonPropertyName("configuration_id")]
        public string ConfigurationId { get; set; } = Guid.NewGuid().ToString();

        [JsonPropertyName("system_id")]
        public string SystemId { get; set; } = string.Empty;

        [JsonPropertyName("captured_at")]
        public DateTime CapturedAt { get; set; } = DateTime.UtcNow;

        [JsonPropertyName("power_plan")]
        public string PowerPlan { get; set; } = "Balanced";

        [JsonPropertyName("power_plan_guid")]
        public string PowerPlanGuid { get; set; } = string.Empty;

        [JsonPropertyName("game_mode")]
        public bool GameMode { get; set; } = true;

        [JsonPropertyName("hags")]
        public bool Hags { get; set; } = false; // Hardware-Accelerated GPU Scheduling

        [JsonPropertyName("game_dvr_enabled")]
        public bool GameDvrEnabled { get; set; } = false;

        [JsonPropertyName("visual_fx_setting")]
        public string VisualFxSetting { get; set; } = "Custom";

        [JsonPropertyName("startup_count")]
        public int StartupCount { get; set; }

        [JsonPropertyName("selected_service_profile")]
        public string SelectedServiceProfile { get; set; } = "Standard";

        [JsonPropertyName("settings_map")]
        public Dictionary<string, string> SettingsMap { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Associates measured benchmark results with the exact configuration used during the run.
    /// </summary>
    public class BenchmarkRun
    {
        [JsonPropertyName("benchmark_id")]
        public string BenchmarkId { get; set; } = Guid.NewGuid().ToString();

        [JsonPropertyName("system_id")]
        public string SystemId { get; set; } = string.Empty;

        [JsonPropertyName("configuration_id")]
        public string ConfigurationId { get; set; } = string.Empty;

        [JsonPropertyName("benchmark_version")]
        public string BenchmarkVersion { get; set; } = "OptiPC-Bench-1.0";

        [JsonPropertyName("cpu_score")]
        public double CpuScore { get; set; }

        [JsonPropertyName("gpu_score")]
        public double GpuScore { get; set; }

        [JsonPropertyName("memory_score")]
        public double MemoryScore { get; set; }

        [JsonPropertyName("storage_score")]
        public double StorageScore { get; set; }

        [JsonPropertyName("composite_score")]
        public double CompositeScore { get; set; }

        [JsonPropertyName("latency_ms")]
        public double LatencyMs { get; set; }

        [JsonPropertyName("run_time")]
        public double RunTime { get; set; } // execution time in seconds

        [JsonPropertyName("test_conditions")]
        public string TestConditions { get; set; } = "Normal idle, AC power";

        [JsonPropertyName("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    /// <summary>
    /// Stores generated recommendations and the evidence level available when produced.
    /// </summary>
    public class Recommendation
    {
        [JsonPropertyName("recommendation_id")]
        public string RecommendationId { get; set; } = Guid.NewGuid().ToString();

        [JsonPropertyName("system_id")]
        public string SystemId { get; set; } = string.Empty;

        [JsonPropertyName("setting_key")]
        public string SettingKey { get; set; } = string.Empty;

        [JsonPropertyName("setting_name")]
        public string SettingName { get; set; } = string.Empty;

        [JsonPropertyName("category")]
        public string Category { get; set; } = "General";

        [JsonPropertyName("current_value")]
        public string CurrentValue { get; set; } = string.Empty;

        [JsonPropertyName("recommended_value")]
        public string RecommendedValue { get; set; } = string.Empty;

        [JsonPropertyName("confidence")]
        public string Confidence { get; set; } = "Medium"; // High, Medium, Low

        [JsonPropertyName("evidence_count")]
        public int EvidenceCount { get; set; }

        [JsonPropertyName("avg_performance_gain")]
        public double AvgPerformanceGain { get; set; } // e.g. 8.5%

        [JsonPropertyName("requires_restart")]
        public bool RequiresRestart { get; set; } = false;

        [JsonPropertyName("rationale")]
        public string Rationale { get; set; } = string.Empty;

        [JsonPropertyName("generated_at")]
        public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;

        [JsonPropertyName("is_selected")]
        public bool IsSelected { get; set; } = true;
    }

    /// <summary>
    /// Records an optimization experiment and its measured outcome.
    /// </summary>
    public class OptimizationSession
    {
        [JsonPropertyName("session_id")]
        public string SessionId { get; set; } = Guid.NewGuid().ToString();

        [JsonPropertyName("system_id")]
        public string SystemId { get; set; } = string.Empty;

        [JsonPropertyName("original_configuration_id")]
        public string OriginalConfigurationId { get; set; } = string.Empty;

        [JsonPropertyName("optimized_configuration_id")]
        public string OptimizedConfigurationId { get; set; } = string.Empty;

        [JsonPropertyName("baseline_score")]
        public double BaselineScore { get; set; }

        [JsonPropertyName("optimized_score")]
        public double OptimizedScore { get; set; }

        [JsonPropertyName("percent_change")]
        public double PercentChange { get; set; }

        [JsonPropertyName("rolled_back")]
        public bool RolledBack { get; set; } = false;

        [JsonPropertyName("session_time")]
        public DateTime SessionTime { get; set; } = DateTime.UtcNow;

        [JsonPropertyName("changes")]
        public List<SettingChange> Changes { get; set; } = new();
    }

    /// <summary>
    /// Stores each individual setting modified during an optimization session.
    /// </summary>
    public class SettingChange
    {
        [JsonPropertyName("change_id")]
        public string ChangeId { get; set; } = Guid.NewGuid().ToString();

        [JsonPropertyName("session_id")]
        public string SessionId { get; set; } = string.Empty;

        [JsonPropertyName("setting_key")]
        public string SettingKey { get; set; } = string.Empty;

        [JsonPropertyName("old_value")]
        public string OldValue { get; set; } = string.Empty;

        [JsonPropertyName("new_value")]
        public string NewValue { get; set; } = string.Empty;

        [JsonPropertyName("apply_status")]
        public string ApplyStatus { get; set; } = "Applied"; // Applied, Failed, Skipped

        [JsonPropertyName("rollback_status")]
        public string RollbackStatus { get; set; } = "NotRolledBack"; // NotRolledBack, Restored, Failed
    }

    /// <summary>
    /// Candidate system representation for similarity matching ranking.
    /// </summary>
    public class SimilarSystemMatch
    {
        public SystemEntity System { get; set; } = new();
        public HardwareProfile Hardware { get; set; } = new();
        public ConfigurationSnapshot Configuration { get; set; } = new();
        public BenchmarkRun Benchmark { get; set; } = new();
        public double SimilarityScore { get; set; } // 0.0 to 1.0 (0% to 100%)
        public double CpuSimilarity { get; set; }
        public double GpuSimilarity { get; set; }
        public double RamSimilarity { get; set; }
        public double StorageSimilarity { get; set; }
        public double OsSimilarity { get; set; }
    }
}
