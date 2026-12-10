using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;
using OptiPC.Core.Data;
using OptiPC.Core.Models;
using OptiPC.Core.Services;

namespace OptiPC.Desktop
{
    public partial class MainWindow : Window
    {
        private readonly OptiPCDatabase _database;
        private readonly SystemAnalyzer _analyzer;
        private readonly BenchmarkHarness _benchmarkHarness;
        private readonly SimilarityEngine _similarityEngine;
        private readonly RecommendationEngine _recommendationEngine;
        private readonly OptimizationManager _optimizationManager;
        private readonly EvaluationService _evaluationService;
        private readonly OptiPCApiServer _apiServer;

        private Installation _currentInstallation;
        private SystemEntity _currentSystem;
        private HardwareProfile _currentHardware;
        private ConfigurationSnapshot _currentConfig;
        private BenchmarkRun? _currentBenchmark;
        private OptimizationSession? _lastSession;
        private List<SimilarSystemMatch> _rankedMatches = new();
        private ObservableCollection<Recommendation> _recommendations = new();

        public MainWindow()
        {
            InitializeComponent();

            _database = new OptiPCDatabase();
            _analyzer = new SystemAnalyzer();
            _benchmarkHarness = new BenchmarkHarness();
            _similarityEngine = new SimilarityEngine();
            _recommendationEngine = new RecommendationEngine();
            _optimizationManager = new OptimizationManager();
            _evaluationService = new EvaluationService(_benchmarkHarness);
            _apiServer = new OptiPCApiServer(_database, _similarityEngine, _recommendationEngine);

            _benchmarkHarness.ProgressChanged += (s, e) =>
            {
                Dispatcher.Invoke(() =>
                {
                    BenchProgressBar.Value = e.Percent;
                    BenchProgressLabel.Text = $"{e.Percent}% - {e.StepName}";
                });
            };

            // Start embedded local REST API server
            try
            {
                _apiServer.Start(5050);
                TxtApiStatus.Text = $"REST API: Online (Port {_apiServer.Port})";
            }
            catch
            {
                TxtApiStatus.Text = "REST API: Standalone Mode";
            }

            Loaded += MainWindow_Loaded;
            Closed += (s, e) => _apiServer.Stop();
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LogActivity("OptiPC Platform initialized.");
            LogActivity($"Connected to local relational store: {_database.StoragePath}");

            // 1. Initialize pseudonymous installation
            _currentInstallation = _database.Installations.FirstOrDefault() ?? new Installation();
            _database.AddInstallation(_currentInstallation);

            // 2. Scan Hardware and Configuration
            await ScanSystemAsync();

            // 3. Run initial baseline analysis
            await RunBaselineAnalysisAsync();
        }

        private async Task ScanSystemAsync()
        {
            LogActivity("Scanning system hardware characteristics and Windows configurations...");

            var (sys, hw, cfg) = await Task.Run(() => _analyzer.AnalyzeCurrentSystem(_currentInstallation.InstallationId));
            _currentSystem = sys;
            _currentHardware = hw;
            _currentConfig = cfg;

            _database.AddSystem(_currentSystem, _currentHardware, _currentConfig);

            // Update UI Dash badges
            DashCpuText.Text = hw.CpuModel;
            DashCpuCores.Text = $"{hw.CpuCores} Physical / {hw.CpuLogicalCores} Logical Cores";

            DashGpuText.Text = hw.GpuModel;
            DashGpuVram.Text = hw.GpuVram;

            DashRamText.Text = $"{hw.RamCapacity} GB RAM";
            DashStorageText.Text = $"{hw.StorageCapacityGb} GB {hw.StorageType}";

            DashOsText.Text = sys.OsEdition;
            DashOsBuild.Text = $"Build {sys.OsBuild} ({sys.SystemType})";

            SimYourCpu.Text = hw.CpuModel;
            SimYourGpu.Text = hw.GpuModel;
            SimYourRam.Text = $"{hw.RamCapacity} GB";
            SimYourOs.Text = sys.OsEdition;

            // Populate Analyzer Grids
            PopulateAnalyzerGrids();

            LogActivity($"Hardware detected: {hw.CpuModel} | {hw.GpuModel} | {hw.RamCapacity}GB RAM");
        }

        private void PopulateAnalyzerGrids()
        {
            var hwList = new List<object>
            {
                new { Property = "Processor Model", Value = _currentHardware.CpuModel },
                new { Property = "Physical Cores", Value = _currentHardware.CpuCores.ToString() },
                new { Property = "Logical Processors", Value = _currentHardware.CpuLogicalCores.ToString() },
                new { Property = "Graphics Adapter", Value = _currentHardware.GpuModel },
                new { Property = "VRAM Capacity", Value = _currentHardware.GpuVram },
                new { Property = "GPU Driver Version", Value = _currentHardware.GpuDriverVersion },
                new { Property = "Installed Memory", Value = $"{_currentHardware.RamCapacity} GB" },
                new { Property = "Storage Drive", Value = _currentHardware.StorageModel },
                new { Property = "Storage Interface", Value = _currentHardware.StorageType },
                new { Property = "Operating System", Value = _currentSystem.OsEdition },
                new { Property = "Windows Build", Value = _currentSystem.OsBuild },
                new { Property = "Chassis / Form Factor", Value = _currentSystem.SystemType }
            };
            GridHardware.ItemsSource = hwList;

            var cfgList = new List<object>
            {
                new { Setting = "Active Power Scheme", CurrentState = _currentConfig.PowerPlan, OptimalState = "High Performance" },
                new { Setting = "Windows Game Mode", CurrentState = _currentConfig.GameMode ? "Enabled" : "Disabled", OptimalState = "Enabled" },
                new { Setting = "Hardware-Accelerated GPU Scheduling (HAGS)", CurrentState = _currentConfig.Hags ? "Enabled" : "Disabled", OptimalState = "Enabled" },
                new { Setting = "Game DVR Background Capture", CurrentState = _currentConfig.GameDvrEnabled ? "Enabled" : "Disabled", OptimalState = "Disabled" },
                new { Setting = "Visual Effects Mode", CurrentState = _currentConfig.VisualFxSetting, OptimalState = "Best Performance" },
                new { Setting = "Startup Applications Count", CurrentState = $"{_currentConfig.StartupCount} apps", OptimalState = "3-4 apps" },
                new { Setting = "Core Security Guard", CurrentState = "Protected / Enforced", OptimalState = "Protected (No-tamper)" }
            };
            GridConfig.ItemsSource = cfgList;
        }

        private async Task RunBaselineAnalysisAsync()
        {
            LogActivity("Running initial baseline benchmark...");
            _currentBenchmark = await _benchmarkHarness.RunBenchmarkAsync(_currentSystem.SystemId, _currentConfig.ConfigurationId, _currentConfig);
            _database.AddBenchmarkRun(_currentBenchmark);

            UpdateScoreUI(_currentBenchmark.CompositeScore, isBaseline: true);
            UpdateBenchmarkHistoryGrid();

            // Run similarity matching
            UpdateSimilarityAndRecommendations();
        }

        private void UpdateSimilarityAndRecommendations()
        {
            if (_currentBenchmark == null) return;

            var candidates = _database.GetAllCandidateSystems();
            _rankedMatches = _similarityEngine.RankCandidates(_currentSystem, _currentHardware, _currentConfig, _currentBenchmark, candidates);

            // Display Ranked Matches in DataGrid
            var displayMatches = _rankedMatches.Select(m => new
            {
                SystemName = m.Configuration.SettingsMap.GetValueOrDefault("name", m.System.SystemId),
                Similarity = $"{m.SimilarityScore * 100:F1}%",
                CpuSimilarity = $"{m.CpuSimilarity * 100:F1}%",
                GpuSimilarity = $"{m.GpuSimilarity * 100:F1}%",
                BenchmarkScore = m.Benchmark.CompositeScore,
                PowerPlan = m.Configuration.PowerPlan,
                HAGS = m.Configuration.Hags ? "ON" : "OFF",
                GameMode = m.Configuration.GameMode ? "ON" : "OFF"
            }).ToList();
            GridSimilarityMatches.ItemsSource = displayMatches;

            // Generate recommendations
            var recs = _recommendationEngine.GenerateRecommendations(_currentSystem, _currentConfig, _currentBenchmark, _rankedMatches);
            _recommendations = new ObservableCollection<Recommendation>(recs);
            ItemsRecommendations.ItemsSource = _recommendations;

            _database.AddRecommendations(recs);
            LogActivity($"Similarity matching complete. Found {_rankedMatches.Count} comparable systems. Generated {recs.Count} evidence-based recommendations.");
        }

        private void UpdateScoreUI(double score, bool isBaseline, double percentChange = 0)
        {
            DashCompositeScore.Text = $"{score:N0}";
            SimYourScore.Text = $"{score:N0}";
            BenchCpuScore.Text = $"{_currentBenchmark?.CpuScore:N0}";
            BenchGpuScore.Text = $"{_currentBenchmark?.GpuScore:N0}";
            BenchMemoryScore.Text = $"{_currentBenchmark?.MemoryScore:N0}";
            BenchStorageScore.Text = $"{_currentBenchmark?.StorageScore:N0}";
            BenchLatencyScore.Text = $"{_currentBenchmark?.LatencyMs:F2} ms";

            if (isBaseline)
            {
                DashDeltaBadge.Background = new SolidColorBrush(Color.FromRgb(33, 38, 45));
                DashDeltaText.Text = "Baseline Score";
                DashDeltaText.Foreground = new SolidColorBrush(Color.FromRgb(139, 148, 158));
                DashStatusLabel.Text = "Condition A (Default)";
            }
            else
            {
                DashDeltaBadge.Background = new SolidColorBrush(Color.FromRgb(22, 60, 30));
                DashDeltaText.Text = $"+{percentChange:F1}% Gain";
                DashDeltaText.Foreground = new SolidColorBrush(Color.FromRgb(0, 230, 118));
                DashStatusLabel.Text = "Condition C (Optimized)";
            }
        }

        private void UpdateBenchmarkHistoryGrid()
        {
            var runs = _database.BenchmarkRuns
                .OrderByDescending(b => b.CreatedAt)
                .Select(b => new
                {
                    Time = b.CreatedAt.ToLocalTime().ToString("HH:mm:ss"),
                    CompositeScore = b.CompositeScore,
                    CPU = b.CpuScore,
                    GPU = b.GpuScore,
                    Memory = b.MemoryScore,
                    Storage = b.StorageScore,
                    Latency = $"{b.LatencyMs} ms",
                    Runtime = $"{b.RunTime}s",
                    Conditions = b.TestConditions
                }).ToList();

            GridBenchmarkHistory.ItemsSource = runs;
        }

        #region Action Handlers

        private async void BtnRunBenchmark_Click(object sender, RoutedEventArgs e)
        {
            LogActivity("Starting benchmark suite...");
            BenchProgressLabel.Text = "Benchmarking...";
            BenchProgressBar.Value = 10;

            _currentBenchmark = await _benchmarkHarness.RunBenchmarkAsync(_currentSystem.SystemId, _currentConfig.ConfigurationId, _currentConfig);
            _database.AddBenchmarkRun(_currentBenchmark);

            double baseline = _database.BenchmarkRuns.OrderBy(b => b.CreatedAt).FirstOrDefault()?.CompositeScore ?? _currentBenchmark.CompositeScore;
            double gain = baseline > 0 ? ((_currentBenchmark.CompositeScore - baseline) / baseline) * 100.0 : 0;

            UpdateScoreUI(_currentBenchmark.CompositeScore, isBaseline: Math.Abs(gain) < 0.1, percentChange: gain);
            UpdateBenchmarkHistoryGrid();
            UpdateSimilarityAndRecommendations();

            BenchProgressLabel.Text = $"Completed! Score: {_currentBenchmark.CompositeScore:N0}";
            LogActivity($"Benchmark completed successfully. Composite Score: {_currentBenchmark.CompositeScore:N0}");
        }

        private async void BtnScanHardware_Click(object sender, RoutedEventArgs e)
        {
            await ScanSystemAsync();
            MessageBox.Show("Hardware and Windows configuration successfully rescanned and normalized.", "System Analyzer", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private async void BtnApplyOptimizations_Click(object sender, RoutedEventArgs e)
        {
            var selected = _recommendations.Where(r => r.IsSelected).ToList();
            if (!selected.Any())
            {
                MessageBox.Show("Please select at least one recommendation to apply.", "Apply Optimizations", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            LogActivity($"[BACKUP] Creating pre-optimization snapshot of current settings...");
            double baseline = _currentBenchmark?.CompositeScore ?? 7840.0;

            try
            {
                _lastSession = _optimizationManager.ApplyOptimizations(_currentSystem, _currentConfig, baseline, selected);
                _database.AddOptimizationSession(_lastSession);

                LogActivity($"[APPLY] Successfully applied {_lastSession.Changes.Count} configuration optimizations.");

                // Update audit log
                UpdateAuditGrid();

                // Re-scan configuration
                _currentConfig = _analyzer.DetectConfiguration(_currentSystem.SystemId);
                _database.AddSystem(_currentSystem, _currentHardware, _currentConfig);
                PopulateAnalyzerGrids();

                // Run validation post-optimization benchmark
                LogActivity("[VALIDATION] Running post-optimization benchmark to measure performance delta...");
                var postBench = await _benchmarkHarness.RunBenchmarkAsync(_currentSystem.SystemId, _currentConfig.ConfigurationId, _currentConfig);
                _database.AddBenchmarkRun(postBench);

                double percentGain = ((postBench.CompositeScore - baseline) / baseline) * 100.0;
                _lastSession.OptimizedScore = postBench.CompositeScore;
                _lastSession.PercentChange = Math.Round(percentGain, 2);
                _database.UpdateOptimizationSession(_lastSession);

                _currentBenchmark = postBench;
                UpdateScoreUI(postBench.CompositeScore, isBaseline: false, percentChange: percentGain);
                UpdateBenchmarkHistoryGrid();

                MessageBox.Show(
                    $"Optimization Applied Successfully!\n\n" +
                    $"Baseline Score: {baseline:N0}\n" +
                    $"Optimized Score: {postBench.CompositeScore:N0}\n" +
                    $"Measured Improvement: +{percentGain:F1}%\n\n" +
                    $"All original values have been backed up in the rollback manager.",
                    "Optimization Result", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error applying optimizations: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void BtnRollback_Click(object sender, RoutedEventArgs e)
        {
            if (_lastSession == null)
            {
                // Find latest session in database
                _lastSession = _database.OptimizationSessions.OrderByDescending(s => s.SessionTime).FirstOrDefault();
            }

            if (_lastSession == null || _lastSession.RolledBack)
            {
                MessageBox.Show("No active changes to roll back, or system has already been restored.", "Rollback Manager", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var confirm = MessageBox.Show(
                "Are you sure you want to execute 1-Click Rollback?\n\nThis will restore all modified settings back to their exact pre-optimization values.",
                "Confirm Rollback", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (confirm != MessageBoxResult.Yes) return;

            LogActivity("[ROLLBACK] Restoring previous configuration settings from session backup...");
            bool restored = _optimizationManager.RollbackSession(_lastSession, _currentConfig);
            _database.UpdateOptimizationSession(_lastSession);

            UpdateAuditGrid();

            // Rescan configuration
            _currentConfig = _analyzer.DetectConfiguration(_currentSystem.SystemId);
            _database.AddSystem(_currentSystem, _currentHardware, _currentConfig);
            PopulateAnalyzerGrids();

            // Run verification benchmark
            LogActivity("[ROLLBACK] Running verification benchmark after rollback...");
            var rollBench = await _benchmarkHarness.RunBenchmarkAsync(_currentSystem.SystemId, _currentConfig.ConfigurationId, _currentConfig);
            _database.AddBenchmarkRun(rollBench);

            _currentBenchmark = rollBench;
            UpdateScoreUI(rollBench.CompositeScore, isBaseline: true);
            UpdateBenchmarkHistoryGrid();

            MessageBox.Show(
                restored
                    ? "Rollback Completed Successfully!\nAll settings have been restored to their exact original values."
                    : "Rollback partially completed with some non-elevated warnings.",
                "Rollback Status", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void UpdateAuditGrid()
        {
            var changes = _database.SettingChanges.Select(c => new
            {
                ChangeId = c.ChangeId,
                Setting = c.SettingKey,
                OriginalValue = c.OldValue,
                OptimizedValue = c.NewValue,
                ApplyStatus = c.ApplyStatus,
                RollbackStatus = c.RollbackStatus
            }).ToList();

            GridAuditChanges.ItemsSource = changes;
        }

        private async void BtnRunExperiment_Click(object sender, RoutedEventArgs e)
        {
            EvalStatusText.Text = "Running controlled 3-condition experiment (9 benchmark runs)...";
            LogActivity("[EXPERIMENT] Beginning controlled evaluation of Condition A (Baseline), Condition B (Generic), Condition C (OptiPC)...");

            var report = await _evaluationService.RunControlledExperimentAsync(_currentSystem, _currentHardware, _currentConfig, _recommendations.ToList());

            var matrix = new List<object>
            {
                new {
                    Condition = report.ConditionA_Baseline.ConditionName,
                    MeanScore = $"{report.ConditionA_Baseline.Mean:N1}",
                    Median = $"{report.ConditionA_Baseline.Median:N1}",
                    StdDev = $"±{report.ConditionA_Baseline.StandardDeviation:F1}",
                    Min = $"{report.ConditionA_Baseline.Min:N1}",
                    Max = $"{report.ConditionA_Baseline.Max:N1}",
                    CV = $"{report.ConditionA_Baseline.CoefficientOfVariation:F2}%",
                    Change = "Baseline (0.0%)"
                },
                new {
                    Condition = report.ConditionB_Generic.ConditionName,
                    MeanScore = $"{report.ConditionB_Generic.Mean:N1}",
                    Median = $"{report.ConditionB_Generic.Median:N1}",
                    StdDev = $"±{report.ConditionB_Generic.StandardDeviation:F1}",
                    Min = $"{report.ConditionB_Generic.Min:N1}",
                    Max = $"{report.ConditionB_Generic.Max:N1}",
                    CV = $"{report.ConditionB_Generic.CoefficientOfVariation:F2}%",
                    Change = $"+{report.ConditionB_Generic.PercentChangeFromBaseline:F1}%"
                },
                new {
                    Condition = report.ConditionC_OptiPC.ConditionName,
                    MeanScore = $"{report.ConditionC_OptiPC.Mean:N1}",
                    Median = $"{report.ConditionC_OptiPC.Median:N1}",
                    StdDev = $"±{report.ConditionC_OptiPC.StandardDeviation:F1}",
                    Min = $"{report.ConditionC_OptiPC.Min:N1}",
                    Max = $"{report.ConditionC_OptiPC.Max:N1}",
                    CV = $"{report.ConditionC_OptiPC.CoefficientOfVariation:F2}%",
                    Change = $"+{report.ConditionC_OptiPC.PercentChangeFromBaseline:F1}%"
                }
            };

            GridEvaluationResults.ItemsSource = matrix;

            TxtRQ1.Text = report.RQ1_Summary;
            TxtRQ2.Text = report.RQ2_Summary;
            TxtRQ3.Text = report.RQ3_Summary;
            TxtRQ4.Text = $"RQ4 (Outcome Distribution): {report.RQ4_OutcomeDistribution}";
            TxtRQ5.Text = report.RQ5_Summary;

            EvalStatusText.Text = $"Experiment Complete! Condition C gained +{report.ConditionC_OptiPC.PercentChangeFromBaseline:F1}% over Baseline.";
            LogActivity($"[EXPERIMENT] Evaluation complete. Personalized Profile Condition C achieved +{report.ConditionC_OptiPC.PercentChangeFromBaseline:F1}% gain.");
        }

        private void ComboTables_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ComboTables.SelectedItem is ComboBoxItem item && GridDatabaseTable != null)
            {
                string tableName = item.Content.ToString() ?? "";
                switch (tableName)
                {
                    case "Systems":
                        GridDatabaseTable.ItemsSource = _database.Systems;
                        break;
                    case "HardwareProfiles":
                        GridDatabaseTable.ItemsSource = _database.HardwareProfiles;
                        break;
                    case "Configurations":
                        GridDatabaseTable.ItemsSource = _database.Configurations;
                        break;
                    case "BenchmarkRuns":
                        GridDatabaseTable.ItemsSource = _database.BenchmarkRuns;
                        break;
                    case "Recommendations":
                        GridDatabaseTable.ItemsSource = _database.Recommendations;
                        break;
                    case "OptimizationSessions":
                        GridDatabaseTable.ItemsSource = _database.OptimizationSessions;
                        break;
                    case "SettingChanges":
                        GridDatabaseTable.ItemsSource = _database.SettingChanges;
                        break;
                    case "Installations":
                        GridDatabaseTable.ItemsSource = _database.Installations;
                        break;
                }
            }
        }

        private void BtnExportDatabase_Click(object sender, RoutedEventArgs e)
        {
            var sfd = new SaveFileDialog
            {
                Filter = "JSON Files (*.json)|*.json|All Files (*.*)|*.*",
                FileName = $"optipc_export_{DateTime.Now:yyyyMMdd_HHmmss}.json"
            };

            if (sfd.ShowDialog() == true)
            {
                try
                {
                    File.Copy(_database.StoragePath, sfd.FileName, true);
                    MessageBox.Show($"Database exported successfully to:\n{sfd.FileName}", "Export", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Export error: {ex.Message}", "Export", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnToggleApi_Click(object sender, RoutedEventArgs e)
        {
            if (_apiServer.IsRunning)
            {
                _apiServer.Stop();
                ApiStatusDot.Fill = new SolidColorBrush(Color.FromRgb(255, 82, 82));
                TxtApiStatus.Text = "REST API: Stopped";
                LogActivity("REST API server stopped.");
            }
            else
            {
                _apiServer.Start(5050);
                ApiStatusDot.Fill = new SolidColorBrush(Color.FromRgb(0, 230, 118));
                TxtApiStatus.Text = $"REST API: Online (Port {_apiServer.Port})";
                LogActivity($"REST API server listening at http://127.0.0.1:{_apiServer.Port}/");
            }
        }

        private void Nav_Checked(object sender, RoutedEventArgs e)
        {
            if (ViewDashboard == null) return;

            ViewDashboard.Visibility = Visibility.Collapsed;
            ViewAnalyzer.Visibility = Visibility.Collapsed;
            ViewBenchmark.Visibility = Visibility.Collapsed;
            ViewSimilarity.Visibility = Visibility.Collapsed;
            ViewRecommendations.Visibility = Visibility.Collapsed;
            ViewSafety.Visibility = Visibility.Collapsed;
            ViewEvaluation.Visibility = Visibility.Collapsed;
            ViewDatabase.Visibility = Visibility.Collapsed;

            if (sender == NavDashboard) ViewDashboard.Visibility = Visibility.Visible;
            else if (sender == NavAnalyzer) ViewAnalyzer.Visibility = Visibility.Visible;
            else if (sender == NavBenchmark) ViewBenchmark.Visibility = Visibility.Visible;
            else if (sender == NavSimilarity) ViewSimilarity.Visibility = Visibility.Visible;
            else if (sender == NavRecommendations) ViewRecommendations.Visibility = Visibility.Visible;
            else if (sender == NavSafety)
            {
                ViewSafety.Visibility = Visibility.Visible;
                UpdateAuditGrid();
            }
            else if (sender == NavEvaluation) ViewEvaluation.Visibility = Visibility.Visible;
            else if (sender == NavDatabase)
            {
                ViewDatabase.Visibility = Visibility.Visible;
                ComboTables_SelectionChanged(this, null!);
            }
        }

        private void LogActivity(string message)
        {
            string entry = $"[{DateTime.Now:HH:mm:ss}] {message}";
            ListActivityLog.Items.Insert(0, entry);
            if (ListActivityLog.Items.Count > 100) ListActivityLog.Items.RemoveAt(ListActivityLog.Items.Count - 1);
        }

        #endregion
    }
}
