# OptiPC Relational Database Design Documentation

**OptiPC: PC Performance Optimization Platform**  
*Capstone Project Database Specification*  
**Author:** Nathanael De Leon  
**Institution:** Southwest Minnesota State University, Department of Computer Science  

---

## 1. Overview & Privacy Principles

The database design adheres to the **NIST Privacy Framework (NIST CSWP 01162020)**. OptiPC applies data minimization by:
1. Utilizing pseudonymous installation identifiers (`installation_id`) rather than real names or user credentials.
2. Collecting zero file contents, personal documents, browsing histories, or private system tokens.
3. Restricting telemetry strictly to technical hardware specifications, public configuration flags, and benchmark run times.

---

## 2. Core Entities & Relationships (Table 2)

```mermaid
erDiagram
    Installations ||--o{ Systems : "registers"
    Systems ||--|| HardwareProfiles : "has"
    Systems ||--o{ Configurations : "records"
    Systems ||--o{ BenchmarkRuns : "produces"
    Configurations ||--o{ BenchmarkRuns : "measures"
    Systems ||--o{ Recommendations : "receives"
    Systems ||--o{ OptimizationSessions : "executes"
    Configurations ||--o{ OptimizationSessions : "original/optimized"
    OptimizationSessions ||--o{ SettingChanges : "audits"
```

### Table 1: `Installations`
Represents an anonymous installation instance.
- `installation_id` (VARCHAR(64), PK): Pseudonymous UUID.
- `created_at` (TIMESTAMP): Installation timestamp.
- `client_version` (VARCHAR(32)): Client software version (e.g. `1.0.0`).
- `consent_version` (VARCHAR(32)): Documented privacy consent version (e.g. `1.0`).

### Table 2: `Systems`
Represents a physical machine profile.
- `system_id` (VARCHAR(64), PK): Unique machine UUID.
- `installation_id` (VARCHAR(64), FK): References `Installations`.
- `os_edition` (VARCHAR(128)): Windows edition (e.g. "Windows 11 Pro 64-bit").
- `os_build` (VARCHAR(32)): OS build number (e.g. "26100").
- `system_type` (VARCHAR(32)): "Laptop" or "Desktop".
- `created_at` (TIMESTAMP): Registration time.

### Table 3: `HardwareProfiles`
Normalized hardware characteristics for similarity scoring.
- `hardware_profile_id` (VARCHAR(64), PK): UUID.
- `system_id` (VARCHAR(64), FK): References `Systems`.
- `cpu_model` (VARCHAR(256)): Full processor string.
- `cpu_cores` (INT): Physical core count.
- `cpu_logical_cores` (INT): Logical thread count.
- `gpu_model` (VARCHAR(256)): Active graphics adapter.
- `gpu_vram` (VARCHAR(64)): Dedicated video RAM capacity.
- `gpu_driver_version` (VARCHAR(64)): Installed display driver version.
- `ram_capacity` (INT): Total physical RAM in gigabytes.
- `storage_type` (VARCHAR(64)): NVMe SSD, SATA SSD, or HDD.
- `storage_model` (VARCHAR(256)): Drive model description.
- `storage_capacity_gb` (INT): Total drive capacity in gigabytes.

### Table 4: `Configurations`
Point-in-time snapshot of Windows performance settings.
- `configuration_id` (VARCHAR(64), PK): UUID.
- `system_id` (VARCHAR(64), FK): References `Systems`.
- `captured_at` (TIMESTAMP): Snapshot timestamp.
- `power_plan` (VARCHAR(128)): Active power scheme name.
- `power_plan_guid` (VARCHAR(64)): Power scheme GUID.
- `game_mode` (BOOLEAN): Windows Game Mode toggle state.
- `hags` (BOOLEAN): Hardware Accelerated GPU Scheduling state.
- `game_dvr_enabled` (BOOLEAN): Game DVR background video capture state.
- `visual_fx_setting` (VARCHAR(64)): Visual effects performance profile.
- `startup_count` (INT): Number of applications registered to launch on boot.
- `selected_service_profile` (VARCHAR(64)): Background service profile.

### Table 5: `BenchmarkRuns`
Standardized benchmark performance record.
- `benchmark_id` (VARCHAR(64), PK): UUID.
- `system_id` (VARCHAR(64), FK): References `Systems`.
- `configuration_id` (VARCHAR(64), FK): References `Configurations`.
- `benchmark_version` (VARCHAR(32)): Harness version (e.g. `OptiPC-Bench-1.0`).
- `cpu_score` (NUMERIC): Measured CPU computational score.
- `gpu_score` (NUMERIC): Measured GPU rendering score.
- `memory_score` (NUMERIC): Measured memory bandwidth score.
- `storage_score` (NUMERIC): Measured storage streaming score.
- `composite_score` (NUMERIC): Weighted composite performance score.
- `latency_ms` (NUMERIC): Thread dispatch / scheduling latency.
- `run_time` (NUMERIC): Workload completion time in seconds.
- `test_conditions` (TEXT): Ambient test conditions (thermals, power).

### Table 6: `Recommendations`
Personalized optimization recommendations.
- `recommendation_id` (VARCHAR(64), PK): UUID.
- `system_id` (VARCHAR(64), FK): References `Systems`.
- `setting_key` (VARCHAR(128)): Internal setting identifier.
- `setting_name` (VARCHAR(128)): Human-readable setting title.
- `category` (VARCHAR(64)): Setting domain (Power, GPU, Gaming, etc.).
- `current_value` (VARCHAR(256)): Current detected value.
- `recommended_value` (VARCHAR(256)): Recommended target value.
- `confidence` (VARCHAR(32)): Confidence rating (High, Medium, Low).
- `evidence_count` (INT): Number of higher-performing similar systems using setting.
- `avg_performance_gain` (NUMERIC): Expected performance delta in percent.
- `requires_restart` (BOOLEAN): Whether Windows reboot is required.
- `rationale` (TEXT): Empirical rationale for recommendation.

### Table 7: `OptimizationSessions`
Records an optimization experiment and its measured outcome.
- `session_id` (VARCHAR(64), PK): UUID.
- `system_id` (VARCHAR(64), FK): References `Systems`.
- `original_configuration_id` (VARCHAR(64), FK): Pre-change configuration.
- `optimized_configuration_id` (VARCHAR(64), FK): Post-change configuration.
- `baseline_score` (NUMERIC): Measured baseline composite score.
- `optimized_score` (NUMERIC): Measured post-optimization composite score.
- `percent_change` (NUMERIC): Measured performance delta: $((O - B) / B) \times 100$.
- `rolled_back` (BOOLEAN): Whether session has been restored.
- `session_time` (TIMESTAMP): Execution timestamp.

### Table 8: `SettingChanges`
Audit log of individual setting values modified during an optimization session.
- `change_id` (VARCHAR(64), PK): UUID.
- `session_id` (VARCHAR(64), FK): References `OptimizationSessions`.
- `setting_key` (VARCHAR(128)): Setting identifier.
- `old_value` (VARCHAR(256)): Original value prior to modification.
- `new_value` (VARCHAR(256)): New applied value.
- `apply_status` (VARCHAR(64)): "Applied", "Failed", or "Skipped".
- `rollback_status` (VARCHAR(64)): "NotRolledBack", "Restored", or "Failed".
