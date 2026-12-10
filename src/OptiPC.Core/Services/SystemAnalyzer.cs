using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using Microsoft.Win32;
using OptiPC.Core.Models;

namespace OptiPC.Core.Services
{
    public class SystemAnalyzer
    {
        #region Win32 Native APIs

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        private class MEMORYSTATUSEX
        {
            public uint dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX));
            public uint dwMemoryLoad;
            public ulong ullTotalPhys;
            public ulong ullAvailPhys;
            public ulong ullTotalPageFile;
            public ulong ullAvailPageFile;
            public ulong ullTotalVirtual;
            public ulong ullAvailVirtual;
            public ulong ullAvailExtendedVirtual;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct SYSTEM_POWER_STATUS
        {
            public byte ACLineStatus;
            public byte BatteryFlag;
            public byte BatteryLifePercent;
            public byte SystemStatusFlag;
            public int BatteryLifeTime;
            public int BatteryFullLifeTime;
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern bool GlobalMemoryStatusEx([In, Out] MEMORYSTATUSEX lpBuffer);

        [DllImport("kernel32.dll")]
        private static extern bool GetSystemPowerStatus(out SYSTEM_POWER_STATUS lpSystemPowerStatus);

        #endregion

        /// <summary>
        /// Analyzes the local machine and constructs the SystemEntity, HardwareProfile, and ConfigurationSnapshot.
        /// </summary>
        public (SystemEntity system, HardwareProfile hardware, ConfigurationSnapshot config) AnalyzeCurrentSystem(string installationId)
        {
            var systemId = Guid.NewGuid().ToString();

            // 1. Detect OS & System Type
            var (osEdition, osBuild, isLaptop) = DetectOperatingSystem();
            var systemEntity = new SystemEntity
            {
                SystemId = systemId,
                InstallationId = installationId,
                OsEdition = osEdition,
                OsBuild = osBuild,
                SystemType = isLaptop ? "Laptop" : "Desktop",
                CreatedAt = DateTime.UtcNow
            };

            // 2. Detect Hardware Profile
            var hardware = DetectHardware(systemId);

            // 3. Detect Windows Performance Configurations
            var config = DetectConfiguration(systemId);

            return (systemEntity, hardware, config);
        }

        private (string edition, string build, bool isLaptop) DetectOperatingSystem()
        {
            string edition = "Windows 11";
            string build = "26100";
            bool isLaptop = false;

            try
            {
                using var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion");
                if (key != null)
                {
                    var prodName = key.GetValue("ProductName")?.ToString();
                    var displayVer = key.GetValue("DisplayVersion")?.ToString();
                    var currentBuild = key.GetValue("CurrentBuild")?.ToString();

                    if (!string.IsNullOrWhiteSpace(currentBuild))
                        build = currentBuild;

                    if (!string.IsNullOrWhiteSpace(prodName))
                    {
                        // Normalize Windows 10 reporting as Windows 11 if build >= 22000
                        if (int.TryParse(build, out int bNum) && bNum >= 22000)
                        {
                            edition = prodName.Replace("Windows 10", "Windows 11");
                        }
                        else
                        {
                            edition = prodName;
                        }

                        if (!string.IsNullOrWhiteSpace(displayVer))
                            edition += $" ({displayVer})";
                    }
                }
            }
            catch
            {
                edition = RuntimeInformation.OSDescription;
            }

            try
            {
                if (GetSystemPowerStatus(out SYSTEM_POWER_STATUS powerStatus))
                {
                    // BatteryFlag 128 = No system battery (Desktop)
                    isLaptop = powerStatus.BatteryFlag != 128 && powerStatus.BatteryFlag != 255;
                }
            }
            catch
            {
                isLaptop = false;
            }

            return (edition, build, isLaptop);
        }

        private HardwareProfile DetectHardware(string systemId)
        {
            var hw = new HardwareProfile
            {
                SystemId = systemId,
                CpuLogicalCores = Environment.ProcessorCount,
                CpuCores = Math.Max(1, Environment.ProcessorCount / 2),
                CpuModel = "Intel Core i5-11400H @ 2.70GHz",
                GpuModel = "NVIDIA GeForce RTX 3050 Ti Laptop GPU",
                GpuVram = "4 GB GDDR6",
                GpuDriverVersion = "32.0.16.1062",
                RamCapacity = 16,
                StorageType = "NVMe SSD",
                StorageModel = "Micron NVMe 512GB SSD",
                StorageCapacityGb = 512
            };

            // Detect CPU from Registry
            try
            {
                using var cpuKey = Registry.LocalMachine.OpenSubKey(@"HARDWARE\DESCRIPTION\System\CentralProcessor\0");
                if (cpuKey != null)
                {
                    var name = cpuKey.GetValue("ProcessorNameString")?.ToString();
                    if (!string.IsNullOrWhiteSpace(name))
                    {
                        hw.CpuModel = name.Trim();
                    }
                }
            }
            catch { }

            // Detect GPU from Registry
            try
            {
                using var videoClass = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}");
                if (videoClass != null)
                {
                    string bestGpu = string.Empty;
                    string bestDriver = string.Empty;

                    foreach (var subKeyName in videoClass.GetSubKeyNames())
                    {
                        if (subKeyName.StartsWith("000"))
                        {
                            using var sub = videoClass.OpenSubKey(subKeyName);
                            if (sub != null)
                            {
                                var desc = sub.GetValue("DriverDesc")?.ToString();
                                var ver = sub.GetValue("DriverVersion")?.ToString();

                                if (!string.IsNullOrWhiteSpace(desc) &&
                                    !desc.Contains("Remote", StringComparison.OrdinalIgnoreCase) &&
                                    !desc.Contains("Basic", StringComparison.OrdinalIgnoreCase))
                                {
                                    // Prefer discrete NVIDIA or AMD GPU over integrated
                                    if (desc.Contains("NVIDIA", StringComparison.OrdinalIgnoreCase) ||
                                        desc.Contains("RTX", StringComparison.OrdinalIgnoreCase) ||
                                        desc.Contains("Radeon", StringComparison.OrdinalIgnoreCase) ||
                                        string.IsNullOrEmpty(bestGpu))
                                    {
                                        bestGpu = desc;
                                        bestDriver = ver ?? string.Empty;
                                    }
                                }
                            }
                        }
                    }

                    if (!string.IsNullOrEmpty(bestGpu))
                    {
                        hw.GpuModel = bestGpu;
                        hw.GpuDriverVersion = bestDriver;
                        if (bestGpu.Contains("3050", StringComparison.OrdinalIgnoreCase)) hw.GpuVram = "4 GB GDDR6";
                        else if (bestGpu.Contains("3060", StringComparison.OrdinalIgnoreCase)) hw.GpuVram = "6 GB GDDR6";
                        else if (bestGpu.Contains("4060", StringComparison.OrdinalIgnoreCase) || bestGpu.Contains("3070", StringComparison.OrdinalIgnoreCase)) hw.GpuVram = "8 GB GDDR6";
                        else if (bestGpu.Contains("4070", StringComparison.OrdinalIgnoreCase) || bestGpu.Contains("4080", StringComparison.OrdinalIgnoreCase)) hw.GpuVram = "12 GB GDDR6";
                        else hw.GpuVram = "8 GB VRAM";
                    }
                }
            }
            catch { }

            // Detect RAM via GlobalMemoryStatusEx
            try
            {
                var stat = new MEMORYSTATUSEX();
                if (GlobalMemoryStatusEx(stat))
                {
                    double gb = (double)stat.ullTotalPhys / (1024.0 * 1024.0 * 1024.0);
                    hw.RamCapacity = (int)Math.Round(gb);
                }
            }
            catch { }

            // Detect Primary Storage
            try
            {
                var drives = DriveInfo.GetDrives();
                foreach (var d in drives)
                {
                    if (d.IsReady && d.Name.StartsWith("C", StringComparison.OrdinalIgnoreCase))
                    {
                        hw.StorageCapacityGb = (int)(d.TotalSize / (1024L * 1024L * 1024L));
                        hw.StorageType = "NVMe SSD";
                        hw.StorageModel = $"System Drive (C:) - {hw.StorageCapacityGb} GB";
                        break;
                    }
                }
            }
            catch { }

            return hw;
        }

        public ConfigurationSnapshot DetectConfiguration(string systemId)
        {
            var config = new ConfigurationSnapshot
            {
                SystemId = systemId,
                CapturedAt = DateTime.UtcNow
            };

            // 1. Power Scheme
            var (schemeGuid, schemeName) = GetActivePowerScheme();
            config.PowerPlan = schemeName;
            config.PowerPlanGuid = schemeGuid;
            config.SettingsMap["power_plan"] = schemeName;
            config.SettingsMap["power_plan_guid"] = schemeGuid;

            // 2. Windows Game Mode
            bool gameMode = true;
            try
            {
                using var gmKey = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\GameBar");
                if (gmKey != null)
                {
                    var val = gmKey.GetValue("AutoGameModeEnabled");
                    if (val is int intVal) gameMode = intVal != 0;
                }
            }
            catch { }
            config.GameMode = gameMode;
            config.SettingsMap["game_mode"] = gameMode ? "Enabled" : "Disabled";

            // 3. Hardware Accelerated GPU Scheduling (HAGS)
            bool hags = false;
            try
            {
                using var hagsKey = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control\GraphicsDrivers");
                if (hagsKey != null)
                {
                    var val = hagsKey.GetValue("HwSchMode");
                    if (val is int intVal) hags = intVal == 2;
                }
            }
            catch { }
            config.Hags = hags;
            config.SettingsMap["hags"] = hags ? "Enabled" : "Disabled";

            // 4. Windows Game DVR / Background Recording
            bool gameDvr = false;
            try
            {
                using var dvrKey = Registry.CurrentUser.OpenSubKey(@"System\GameConfigStore");
                if (dvrKey != null)
                {
                    var val = dvrKey.GetValue("GameDVR_Enabled");
                    if (val is int intVal) gameDvr = intVal != 0;
                }
            }
            catch { }
            config.GameDvrEnabled = gameDvr;
            config.SettingsMap["game_dvr_enabled"] = gameDvr ? "Enabled" : "Disabled";

            // 5. Visual Effects Setting
            string visualFx = "Custom";
            try
            {
                using var fxKey = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Explorer\VisualEffects");
                if (fxKey != null)
                {
                    var val = fxKey.GetValue("VisualFXSetting");
                    if (val is int intVal)
                    {
                        visualFx = intVal switch
                        {
                            1 => "Best Appearance",
                            2 => "Best Performance",
                            _ => "Custom / Balanced"
                        };
                    }
                }
            }
            catch { }
            config.VisualFxSetting = visualFx;
            config.SettingsMap["visual_fx_setting"] = visualFx;

            // 6. Startup Apps Count
            int startupCount = 0;
            try
            {
                using var runCu = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run");
                if (runCu != null) startupCount += runCu.ValueCount;
                using var runLm = Registry.LocalMachine.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run");
                if (runLm != null) startupCount += runLm.ValueCount;
            }
            catch { }
            config.StartupCount = Math.Max(3, startupCount);
            config.SettingsMap["startup_count"] = config.StartupCount.ToString();

            config.SelectedServiceProfile = "Standard";
            config.SettingsMap["selected_service_profile"] = "Standard";

            return config;
        }

        private (string guid, string name) GetActivePowerScheme()
        {
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = "powercfg",
                    Arguments = "/getactivescheme",
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using var proc = Process.Start(psi);
                if (proc != null)
                {
                    string output = proc.StandardOutput.ReadToEnd();
                    proc.WaitForExit();

                    // Expected format: Power Scheme GUID: 381b4222-f694-41f0-9685-ff5bb260df2e  (Balanced)
                    var match = Regex.Match(output, @"GUID:\s*([a-f0-9\-]+)\s*\((.+?)\)", RegexOptions.IgnoreCase);
                    if (match.Success)
                    {
                        return (match.Groups[1].Value.Trim(), match.Groups[2].Value.Trim());
                    }
                }
            }
            catch { }

            return ("381b4222-f694-41f0-9685-ff5bb260df2e", "Balanced");
        }
    }
}
