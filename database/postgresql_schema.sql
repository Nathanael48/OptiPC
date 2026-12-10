-- =====================================================================
-- OptiPC: PC Performance Optimization Platform
-- Centralized Relational Database Schema (PostgreSQL)
-- Author: Nathanael De Leon | Southwest Minnesota State University
-- Follows NIST Privacy Framework (Data Minimization & Pseudonymous IDs)
-- =====================================================================

CREATE EXTENSION IF NOT EXISTS "uuid-ossp";

-- Table 1: Installations
-- Represents a pseudonymous application installation. No real name or PII required.
CREATE TABLE IF NOT EXISTS installations (
    installation_id VARCHAR(64) PRIMARY KEY,
    created_at TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP,
    client_version VARCHAR(32) NOT NULL,
    consent_version VARCHAR(32) NOT NULL
);

-- Table 2: Systems
-- Represents a specific computer associated with an installation.
CREATE TABLE IF NOT EXISTS systems (
    system_id VARCHAR(64) PRIMARY KEY,
    installation_id VARCHAR(64) NOT NULL REFERENCES installations(installation_id) ON DELETE CASCADE,
    os_edition VARCHAR(128) NOT NULL,
    os_build VARCHAR(32) NOT NULL,
    system_type VARCHAR(32) NOT NULL DEFAULT 'Desktop', -- Desktop or Laptop
    created_at TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- Table 3: HardwareProfiles
-- Stores normalized hardware characteristics used by the similarity matching algorithm.
CREATE TABLE IF NOT EXISTS hardware_profiles (
    hardware_profile_id VARCHAR(64) PRIMARY KEY,
    system_id VARCHAR(64) NOT NULL REFERENCES systems(system_id) ON DELETE CASCADE,
    cpu_model VARCHAR(256) NOT NULL,
    cpu_cores INTEGER NOT NULL,
    cpu_logical_cores INTEGER NOT NULL,
    gpu_model VARCHAR(256) NOT NULL,
    gpu_vram VARCHAR(64),
    gpu_driver_version VARCHAR(64),
    ram_capacity INTEGER NOT NULL, -- GB
    storage_type VARCHAR(64) NOT NULL DEFAULT 'NVMe SSD',
    storage_model VARCHAR(256),
    storage_capacity_gb INTEGER NOT NULL DEFAULT 512
);

-- Table 4: Configurations
-- Represents a snapshot of relevant system configurations at a specific point in time.
CREATE TABLE IF NOT EXISTS configurations (
    configuration_id VARCHAR(64) PRIMARY KEY,
    system_id VARCHAR(64) NOT NULL REFERENCES systems(system_id) ON DELETE CASCADE,
    captured_at TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP,
    power_plan VARCHAR(128) NOT NULL DEFAULT 'Balanced',
    power_plan_guid VARCHAR(64),
    game_mode BOOLEAN NOT NULL DEFAULT TRUE,
    hags BOOLEAN NOT NULL DEFAULT FALSE, -- Hardware-Accelerated GPU Scheduling
    game_dvr_enabled BOOLEAN NOT NULL DEFAULT FALSE,
    visual_fx_setting VARCHAR(64) NOT NULL DEFAULT 'Custom',
    startup_count INTEGER NOT NULL DEFAULT 0,
    selected_service_profile VARCHAR(64) NOT NULL DEFAULT 'Standard'
);

-- Table 5: BenchmarkRuns
-- Associates measured results with the exact configuration used during the run.
CREATE TABLE IF NOT EXISTS benchmark_runs (
    benchmark_id VARCHAR(64) PRIMARY KEY,
    system_id VARCHAR(64) NOT NULL REFERENCES systems(system_id) ON DELETE CASCADE,
    configuration_id VARCHAR(64) NOT NULL REFERENCES configurations(configuration_id) ON DELETE CASCADE,
    benchmark_version VARCHAR(32) NOT NULL DEFAULT 'OptiPC-Bench-1.0',
    cpu_score NUMERIC(8, 2) NOT NULL,
    gpu_score NUMERIC(8, 2) NOT NULL,
    memory_score NUMERIC(8, 2) NOT NULL,
    storage_score NUMERIC(8, 2) NOT NULL,
    composite_score NUMERIC(8, 2) NOT NULL,
    latency_ms NUMERIC(6, 2) NOT NULL,
    run_time NUMERIC(6, 2) NOT NULL,
    test_conditions TEXT DEFAULT 'Normal idle, AC power',
    created_at TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- Table 6: Recommendations
-- Stores generated recommendations and the evidence level available when produced.
CREATE TABLE IF NOT EXISTS recommendations (
    recommendation_id VARCHAR(64) PRIMARY KEY,
    system_id VARCHAR(64) NOT NULL REFERENCES systems(system_id) ON DELETE CASCADE,
    setting_key VARCHAR(128) NOT NULL,
    setting_name VARCHAR(128) NOT NULL,
    category VARCHAR(64) NOT NULL DEFAULT 'General',
    current_value VARCHAR(256) NOT NULL,
    recommended_value VARCHAR(256) NOT NULL,
    confidence VARCHAR(32) NOT NULL DEFAULT 'Medium', -- High, Medium, Low
    evidence_count INTEGER NOT NULL DEFAULT 1,
    avg_performance_gain NUMERIC(5, 2) NOT NULL DEFAULT 0.0,
    requires_restart BOOLEAN NOT NULL DEFAULT FALSE,
    rationale TEXT,
    generated_at TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- Table 7: OptimizationSessions
-- Records an optimization experiment and its measured outcome.
CREATE TABLE IF NOT EXISTS optimization_sessions (
    session_id VARCHAR(64) PRIMARY KEY,
    system_id VARCHAR(64) NOT NULL REFERENCES systems(system_id) ON DELETE CASCADE,
    original_configuration_id VARCHAR(64) NOT NULL REFERENCES configurations(configuration_id),
    optimized_configuration_id VARCHAR(64) REFERENCES configurations(configuration_id),
    baseline_score NUMERIC(8, 2) NOT NULL,
    optimized_score NUMERIC(8, 2),
    percent_change NUMERIC(5, 2),
    rolled_back BOOLEAN NOT NULL DEFAULT FALSE,
    session_time TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- Table 8: SettingChanges
-- Stores each individual setting modified during an optimization session.
CREATE TABLE IF NOT EXISTS setting_changes (
    change_id VARCHAR(64) PRIMARY KEY,
    session_id VARCHAR(64) NOT NULL REFERENCES optimization_sessions(session_id) ON DELETE CASCADE,
    setting_key VARCHAR(128) NOT NULL,
    old_value VARCHAR(256) NOT NULL,
    new_value VARCHAR(256) NOT NULL,
    apply_status VARCHAR(64) NOT NULL DEFAULT 'Applied', -- Applied, Failed, Skipped
    rollback_status VARCHAR(64) NOT NULL DEFAULT 'NotRolledBack' -- NotRolledBack, Restored, Failed
);

-- =====================================================================
-- Performance Indexes for Similarity Matching & Telemetry Queries
-- =====================================================================
CREATE INDEX IF NOT EXISTS idx_hardware_cpu ON hardware_profiles(cpu_model);
CREATE INDEX IF NOT EXISTS idx_hardware_gpu ON hardware_profiles(gpu_model);
CREATE INDEX IF NOT EXISTS idx_hardware_ram ON hardware_profiles(ram_capacity);
CREATE INDEX IF NOT EXISTS idx_benchmark_composite ON benchmark_runs(composite_score DESC);
CREATE INDEX IF NOT EXISTS idx_configurations_system ON configurations(system_id);
CREATE INDEX IF NOT EXISTS idx_sessions_system ON optimization_sessions(system_id);
