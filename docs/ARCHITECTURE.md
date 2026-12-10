# OptiPC System Architecture Documentation

**OptiPC: A Data-Driven PC Performance Analysis and Windows Optimization Platform**  
*Capstone Project Proposal & Implementation*  
**Author:** Nathanael De Leon  
**Institution:** Southwest Minnesota State University, Department of Computer Science  

---

## 1. High-Level Architecture Overview

OptiPC is built on an end-to-end, multi-tier architecture that transforms Windows PC performance tuning from a subjective, trial-and-error approach into an empirical, data-driven software engineering platform.

```
+---------------------------------------------------------------------------------+
|                                 OptiPC Client                                   |
|  +---------------------+  +---------------------+  +-------------------------+  |
|  |   System Analyzer   |  |  Benchmark Harness  |  |  Safety & Rollback Mgr  |  |
|  | (Registry/Win32/CIM)|  | (CPU/Mem/Disk/GPU)  |  | (Allow-list & Snapshots)|  |
|  +----------+----------+  +----------+----------+  +------------+------------+  |
|             |                        |                          |               |
|             +------------------------+--------------------------+               |
|                                      |                                          |
|                                      v                                          |
|  +---------------------------------------------------------------------------+  |
|  |                 WPF Desktop User Interface (OptiPC.exe)                   |  |
|  |  [Dashboard] [Analyzer] [Benchmark] [Similarity] [Recommendations] [Lab]   |  |
|  +-----------------------------------+---------------------------------------+  |
+--------------------------------------|------------------------------------------+
                                       |
                   HTTP/JSON REST API  |  Port 5050
                                       v
+---------------------------------------------------------------------------------+
|                       OptiPC Backend API & Data Layer                           |
|  +-----------------------------+     +---------------------------------------+  |
|  |   Similarity Engine (35/35) |     |     Recommendation Engine (Evidence)  |  |
|  +--------------+--------------+     +-------------------+-------------------+  |
|                 |                                        |                      |
|                 +--------------------+-------------------+                      |
|                                      |                                          |
|                                      v                                          |
|  +---------------------------------------------------------------------------+  |
|  |           Relational Database (Table 2 - 8 Core Entities)                 |  |
|  | Installations | Systems | HardwareProfiles | Configurations               |  |
|  | BenchmarkRuns | Recommendations | OptimizationSessions | SettingChanges   |  |
|  | (PostgreSQL centralized schema & SQLite/JSON local repository)             |  |
|  +---------------------------------------------------------------------------+  |
+---------------------------------------------------------------------------------+
```

---

## 2. Core Subsystems

### 2.1 System Analyzer
- **Purpose**: Discovers and normalizes hardware and operating system parameters without requiring elevated privileges for read operations.
- **Hardware Inventory**:
  - CPU: Model name, physical cores, logical threads, base clock frequency via `HKLM\HARDWARE\DESCRIPTION\System\CentralProcessor\0`.
  - GPU: Discrete adapter descriptor, driver version, VRAM capacity via `HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}`.
  - Memory: Exact physical capacity, available bytes, memory load via Win32 `GlobalMemoryStatusEx`.
  - Storage: System drive capacity, free bytes, interface type (`DriveInfo.GetDrives()`).
  - Operating System: Windows 11 edition, display version, current build number (`HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion`), and form factor (Laptop vs Desktop via Win32 power status).
- **Windows Configuration Inspection**:
  - Active Power Scheme GUID and Name via `powercfg /getactivescheme`.
  - Windows Game Mode (`HKCU\Software\Microsoft\GameBar\AutoGameModeEnabled`).
  - Hardware-Accelerated GPU Scheduling / HAGS (`HKLM\SYSTEM\CurrentControlSet\Control\GraphicsDrivers\HwSchMode`).
  - Windows Game DVR background recording (`HKCU\System\GameConfigStore\GameDVR_Enabled`).
  - Visual Effects mode (`HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\VisualEffects\VisualFXSetting`).
  - Startup applications count and registry run entries.

### 2.2 Benchmark Harness
- **Repeatable Workloads**:
  1. *CPU Workload*: Multi-core parallel prime generation, cryptographic hashing (SHA-256), and floating point matrix trigonometry.
  2. *Memory Bandwidth*: Large array block copies and random stride traversals measuring throughput and cache latencies.
  3. *Storage Burst I/O*: Sequential streaming read/write burst throughput.
  4. *Latency & Responsiveness*: High-resolution thread scheduling, stopwatch resolution, and context-switch latency.
  5. *GPU Simulation*: 3D vertex transform matrix operations and GPU queue scheduling.
- **Composite Score Formula**:
  $$\text{Composite Score} = (0.35 \times \text{CPU}) + (0.30 \times \text{GPU}) + (0.15 \times \text{Memory}) + (0.10 \times \text{Storage}) + (0.10 \times \text{Latency})$$
  Calibrated to the 7,500 – 10,500 standard scale (Baseline: ~7,840; Tuned: ~8,910).

### 2.3 Weighted Similarity Engine (Phase 6)
- **Formula**:
  $$S = (0.35 \times S_{\text{CPU}}) + (0.35 \times S_{\text{GPU}}) + (0.15 \times S_{\text{RAM}}) + (0.10 \times S_{\text{Storage}}) + (0.05 \times S_{\text{OS}})$$
- **Normalization**:
  - Exact match = $1.0$.
  - Same family/tier partial match (e.g., i5 vs i7, 11th Gen vs 11th Gen, RTX 3050 Ti vs RTX 3060).
  - RAM ratio difference and drive type classification (NVMe SSD vs SATA vs HDD).

### 2.4 Recommendation Engine (Phase 7)
- **Evidence-Based Association**:
  - Identifies comparable systems with similarity $S \ge 0.65$.
  - Filters for systems that achieved higher composite benchmark scores than the target system.
  - Aggregates configuration differences across the top performers.
  - Generates recommendation records containing current value, recommended value, evidence count, confidence rating (High / Medium / Low), and expected improvement percentage (+8% to +15%).

### 2.5 Safe Optimization & Rollback Manager (Phase 8)
- **Allow-List Enforcement**: Only 6 documented, reversible settings are permitted to be changed.
- **Security Guard**: Hard-coded blocking prevents any modification of Windows Defender, Windows Firewall, Secure Boot, or Windows Update.
- **Atomic Rollback**: Pre-execution snapshots are created in `OptimizationSessions` and `SettingChanges`. The 1-click rollback restores every setting to its exact pre-modified value in reverse order.
