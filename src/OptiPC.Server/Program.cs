using System;
using System.IO;
using System.Threading;
using OptiPC.Core.Data;
using OptiPC.Core.Services;

namespace OptiPC.Server
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "OptiPC Backend REST API Server";
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("==================================================================");
            Console.WriteLine("       OptiPC: Centralized Data & Recommendation REST API         ");
            Console.WriteLine("      Nathanael De Leon | Southwest Minnesota State University   ");
            Console.WriteLine("==================================================================");
            Console.ResetColor();

            int port = 5050;
            if (args.Length > 0 && int.TryParse(args[0], out int p)) port = p;

            Console.WriteLine($"\n[INFO] Initializing Centralized Relational Database...");
            var db = new OptiPCDatabase();
            Console.WriteLine($"[INFO] Stored Systems: {db.Systems.Count} | Benchmark Records: {db.BenchmarkRuns.Count}");

            var simEngine = new SimilarityEngine();
            var recEngine = new RecommendationEngine();
            var server = new OptiPCApiServer(db, simEngine, recEngine);

            server.Start(port);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[SUCCESS] REST API Server listening at: http://127.0.0.1:{server.Port}/");
            Console.WriteLine($"[ENDPOINT] Health:          http://127.0.0.1:{server.Port}/api/health");
            Console.WriteLine($"[ENDPOINT] Database Dump:   http://127.0.0.1:{server.Port}/api/database/dump");
            Console.WriteLine($"[ENDPOINT] Similarity:      http://127.0.0.1:{server.Port}/api/similarity/{{systemId}}");
            Console.WriteLine($"[ENDPOINT] Recommendations: http://127.0.0.1:{server.Port}/api/recommendations/{{systemId}}");
            Console.ResetColor();

            Console.WriteLine("\nPress Ctrl+C to stop server.\n");

            var cts = new ManualResetEventSlim(false);
            Console.CancelKeyPress += (s, e) =>
            {
                e.Cancel = true;
                server.Stop();
                cts.Set();
            };

            cts.Wait();
            Console.WriteLine("[INFO] Server stopped gracefully.");
        }
    }
}
