# OptiPC User Guide & Execution Instructions

**OptiPC: PC Performance Optimization Platform**  
*Capstone Project by Nathanael De Leon | Southwest Minnesota State University*  

---

## 1. Quick Start: Running the Executables

The binaries have been compiled and published as ready-to-run Windows executables:

### Running the Desktop Application (WPF GUI):
```powershell
# Navigate to the published desktop app directory
cd C:\Users\Natha\.gemini\antigravity\scratch\OptiPC\publish\OptiPC-Desktop

# Launch OptiPC Desktop GUI
.\OptiPC.exe
```

### Running the Standalone REST API Server (Console):
```powershell
# Navigate to the published server directory
cd C:\Users\Natha\.gemini\antigravity\scratch\OptiPC\publish\OptiPC-Server

# Launch the REST API server on default port 5050
.\OptiPC.Server.exe
```

### Running the Automated Test Suite:
```powershell
cd C:\Users\Natha\.gemini\antigravity\scratch\OptiPC
dotnet run --project src\OptiPC.Tests\OptiPC.Tests.csproj --no-build
```

---

## 2. Navigating the OptiPC Desktop Application

### 1. Dashboard
- Displays live hardware telemetry (Processor, Graphics, RAM, Storage, Windows Edition, Build).
- Displays the large composite performance score dial (Baseline ~7,840).
- Action buttons for instant benchmarking, system rescanning, 1-click optimization, and 1-click rollback.
- Live activity feed documenting all operations and empirical reasoning.

### 2. System Analyzer
- Comprehensive breakdown of all hardware parameters (physical cores, logical threads, driver version, storage interface).
- Windows configuration inspector monitoring power schemes, Game Mode, HAGS, Game DVR, and Visual FX settings.

### 3. Benchmark Suite
- Multi-tier repeatable benchmark harness.
- Real-time progress bar with live stage descriptions.
- Individual component score cards: CPU score, GPU score, Memory score, Storage score, and Thread Scheduling Latency (ms).
- Historical benchmark runs table.

### 4. Similarity Matching (Presentation Slide 5)
- Direct comparison between **YOUR SYSTEM** and **SIMILAR SYSTEMS** stored in the database.
- Displays candidate systems (System A: 8,120; System B: 8,540; System C: 8,910 - Best Match!).
- Algorithmic ranking table showing individual component similarities (CPU, GPU, RAM, Storage, OS).

### 5. Recommendations (Presentation Slide 6)
- Identifies settings where comparable top-performing systems differ from your machine.
- Shows current value, recommended value, evidence count (e.g. 4 peer systems), expected performance gain (+8% to +15%), and confidence badge.
- Interactive checkboxes to selectively choose optimizations.
- Prominent **APPLY OPTIMIZATIONS** button.

### 6. Safety & Rollback Manager (Presentation Slide 7)
- 4-step safety lifecycle: **01 BACKUP -> 02 APPLY -> 03 TEST -> 04 ROLLBACK**.
- Security banner guaranteeing that Windows Defender, Windows Firewall, and Secure Boot are permanently protected and never modified.
- Full audit log of all modified settings with old and new values.
- Instant **1-Click Rollback** button that restores previous values and runs a validation benchmark.

### 7. Experimental Lab (Section 11)
- Interactive experimental evaluation module.
- Compares Condition A (Baseline), Condition B (Fixed Generic), and Condition C (OptiPC Personalized Profile) across repeated runs.
- Computes mean, median, standard deviation, minimum, maximum, coefficient of variation, and percent change.
- Formally validates Research Questions RQ1 through RQ5.

### 8. Relational Database & API
- Live table viewer for all 8 entities from Table 2: `Installations`, `Systems`, `HardwareProfiles`, `Configurations`, `BenchmarkRuns`, `Recommendations`, `OptimizationSessions`, `SettingChanges`.
- One-click button to export the database to JSON format.
- Interactive toggle to start/stop the embedded REST API server.

---

## 3. REST API Endpoints Reference

| Method | Endpoint | Description |
| :--- | :--- | :--- |
| `GET` | `/api/health` | Health check endpoint returning API service status and uptime |
| `GET` | `/api/database/dump` | Full JSON export of all 8 relational database tables |
| `GET` | `/api/similarity/{systemId}` | Computes and returns candidate systems ranked by similarity |
| `GET` | `/api/recommendations/{systemId}` | Computes and returns evidence-based recommendations |
| `POST` | `/api/telemetry/benchmark` | Ingests a new benchmark run record into the database |
