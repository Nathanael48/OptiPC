using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using OptiPC.Core.Data;
using OptiPC.Core.Models;

namespace OptiPC.Core.Services
{
    public class OptiPCApiServer
    {
        private readonly HttpListener _listener = new();
        private readonly OptiPCDatabase _database;
        private readonly SimilarityEngine _similarityEngine;
        private readonly RecommendationEngine _recommendationEngine;
        private CancellationTokenSource? _cts;
        private Task? _listenerTask;

        public OptiPCApiServer(OptiPCDatabase database, SimilarityEngine similarityEngine, RecommendationEngine recommendationEngine)
        {
            _database = database;
            _similarityEngine = similarityEngine;
            _recommendationEngine = recommendationEngine;
        }

        public bool IsRunning => _listener.IsListening;
        public int Port { get; private set; } = 5050;

        public void Start(int port = 5050)
        {
            if (_listener.IsListening) return;

            Port = port;
            _cts = new CancellationTokenSource();
            _listener.Prefixes.Clear();
            _listener.Prefixes.Add($"http://127.0.0.1:{Port}/");
            _listener.Prefixes.Add($"http://localhost:{Port}/");

            try
            {
                _listener.Start();
                _listenerTask = Task.Run(() => ListenLoop(_cts.Token));
            }
            catch (Exception ex)
            {
                // Fallback to random free port or log
                Debug.WriteLine($"Failed to bind port {Port}: {ex.Message}");
            }
        }

        public void Stop()
        {
            try
            {
                _cts?.Cancel();
                if (_listener.IsListening)
                {
                    _listener.Stop();
                }
            }
            catch { }
        }

        private async Task ListenLoop(CancellationToken token)
        {
            while (!token.IsCancellationRequested && _listener.IsListening)
            {
                try
                {
                    var context = await _listener.GetContextAsync();
                    _ = Task.Run(() => HandleRequest(context), token);
                }
                catch when (token.IsCancellationRequested)
                {
                    break;
                }
                catch
                {
                    if (!_listener.IsListening) break;
                }
            }
        }

        private void HandleRequest(HttpListenerContext context)
        {
            var req = context.Request;
            var res = context.Response;

            // CORS headers for interoperability
            res.Headers.Add("Access-Control-Allow-Origin", "*");
            res.Headers.Add("Access-Control-Allow-Methods", "GET, POST, OPTIONS");
            res.Headers.Add("Access-Control-Allow-Headers", "Content-Type");

            if (req.HttpMethod == "OPTIONS")
            {
                res.StatusCode = (int)HttpStatusCode.OK;
                res.Close();
                return;
            }

            try
            {
                string path = req.Url?.AbsolutePath.TrimEnd('/') ?? "";

                if (req.HttpMethod == "GET" && path == "/api/health")
                {
                    SendJson(res, new { status = "Healthy", service = "OptiPC Backend API", version = "1.0.0", timestamp = DateTime.UtcNow });
                    return;
                }

                if (req.HttpMethod == "GET" && path == "/api/database/dump")
                {
                    SendJson(res, new
                    {
                        systems = _database.Systems,
                        hardwareProfiles = _database.HardwareProfiles,
                        configurations = _database.Configurations,
                        benchmarkRuns = _database.BenchmarkRuns,
                        recommendations = _database.Recommendations,
                        optimizationSessions = _database.OptimizationSessions,
                        settingChanges = _database.SettingChanges
                    });
                    return;
                }

                if (req.HttpMethod == "GET" && path.StartsWith("/api/similarity/"))
                {
                    string sysId = path.Substring("/api/similarity/".Length);
                    var (targetSys, targetHw, targetCfg, targetBench) = _database.GetSystemData(sysId);

                    if (targetSys == null || targetHw == null || targetCfg == null || targetBench == null)
                    {
                        res.StatusCode = (int)HttpStatusCode.NotFound;
                        SendJson(res, new { error = "Target system not found in database" });
                        return;
                    }

                    var candidates = _database.GetAllCandidateSystems();
                    var ranked = _similarityEngine.RankCandidates(targetSys, targetHw, targetCfg, targetBench, candidates);
                    SendJson(res, ranked);
                    return;
                }

                if (req.HttpMethod == "GET" && path.StartsWith("/api/recommendations/"))
                {
                    string sysId = path.Substring("/api/recommendations/".Length);
                    var (targetSys, targetHw, targetCfg, targetBench) = _database.GetSystemData(sysId);

                    if (targetSys == null || targetHw == null || targetCfg == null || targetBench == null)
                    {
                        res.StatusCode = (int)HttpStatusCode.NotFound;
                        SendJson(res, new { error = "Target system not found" });
                        return;
                    }

                    var candidates = _database.GetAllCandidateSystems();
                    var ranked = _similarityEngine.RankCandidates(targetSys, targetHw, targetCfg, targetBench, candidates);
                    var recs = _recommendationEngine.GenerateRecommendations(targetSys, targetCfg, targetBench, ranked);
                    SendJson(res, recs);
                    return;
                }

                if (req.HttpMethod == "POST" && path == "/api/telemetry/benchmark")
                {
                    using var reader = new StreamReader(req.InputStream, req.ContentEncoding);
                    string body = reader.ReadToEnd();
                    var run = JsonSerializer.Deserialize<BenchmarkRun>(body);
                    if (run != null)
                    {
                        _database.AddBenchmarkRun(run);
                        SendJson(res, new { success = true, benchmark_id = run.BenchmarkId });
                        return;
                    }
                }

                // Default 404
                res.StatusCode = (int)HttpStatusCode.NotFound;
                SendJson(res, new { error = "Endpoint not found" });
            }
            catch (Exception ex)
            {
                res.StatusCode = (int)HttpStatusCode.InternalServerError;
                SendJson(res, new { error = ex.Message });
            }
            finally
            {
                try { res.Close(); } catch { }
            }
        }

        private void SendJson(HttpListenerResponse res, object data)
        {
            res.ContentType = "application/json";
            string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            byte[] bytes = Encoding.UTF8.GetBytes(json);
            res.ContentLength64 = bytes.Length;
            res.OutputStream.Write(bytes, 0, bytes.Length);
        }
    }
}
