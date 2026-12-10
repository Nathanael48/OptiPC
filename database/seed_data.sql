-- =====================================================================
-- OptiPC: Seed Dataset for Centralized Performance Comparisons
-- Matches Capstone Presentation Slide 5 & Experimental Test Cases
-- =====================================================================

-- 1. Installation
INSERT INTO installations (installation_id, created_at, client_version, consent_version)
VALUES ('inst-smsu-capstone-default', NOW() - INTERVAL '14 days', '1.0.0', '1.0')
ON CONFLICT DO NOTHING;

-- 2. Systems
INSERT INTO systems (system_id, installation_id, os_edition, os_build, system_type, created_at)
VALUES
('sys-peer-a', 'inst-smsu-capstone-default', 'Windows 11 Home 64-bit', '22631', 'Laptop', NOW() - INTERVAL '10 days'),
('sys-peer-b', 'inst-smsu-capstone-default', 'Windows 11 Home 64-bit', '22631', 'Laptop', NOW() - INTERVAL '10 days'),
('sys-peer-c', 'inst-smsu-capstone-default', 'Windows 11 Pro 64-bit',  '26100', 'Laptop', NOW() - INTERVAL '10 days'),
('sys-peer-d', 'inst-smsu-capstone-default', 'Windows 11 Home 64-bit', '22631', 'Laptop', NOW() - INTERVAL '8 days'),
('sys-peer-e', 'inst-smsu-capstone-default', 'Windows 11 Pro 64-bit',  '26100', 'Desktop', NOW() - INTERVAL '7 days')
ON CONFLICT DO NOTHING;

-- 3. Hardware Profiles
INSERT INTO hardware_profiles (hardware_profile_id, system_id, cpu_model, cpu_cores, cpu_logical_cores, gpu_model, gpu_vram, gpu_driver_version, ram_capacity, storage_type, storage_model, storage_capacity_gb)
VALUES
('hw-sys-peer-a', 'sys-peer-a', '11th Gen Intel(R) Core(TM) i5-11400H @ 2.70GHz', 6, 12, 'NVIDIA GeForce RTX 3050 Ti Laptop GPU', '4 GB GDDR6', '31.0.15.2849', 16, 'NVMe SSD', 'Micron NVMe 512GB', 512),
('hw-sys-peer-b', 'sys-peer-b', '11th Gen Intel(R) Core(TM) i5-11400H @ 2.70GHz', 6, 12, 'NVIDIA GeForce RTX 3050 Ti Laptop GPU', '4 GB GDDR6', '31.0.15.3623', 16, 'NVMe SSD', 'Samsung 980 NVMe 512GB', 512),
('hw-sys-peer-c', 'sys-peer-c', '11th Gen Intel(R) Core(TM) i5-11400H @ 2.70GHz', 6, 12, 'NVIDIA GeForce RTX 3050 Ti Laptop GPU', '4 GB GDDR6', '32.0.16.1062', 16, 'NVMe SSD', 'Samsung 980 Pro NVMe 512GB', 512),
('hw-sys-peer-d', 'sys-peer-d', '11th Gen Intel(R) Core(TM) i7-11800H @ 2.30GHz', 8, 16, 'NVIDIA GeForce RTX 3060 Laptop GPU',    '6 GB GDDR6', '32.0.16.1062', 16, 'NVMe SSD', 'WD Black SN770 1TB', 1024),
('hw-sys-peer-e', 'sys-peer-e', 'AMD Ryzen 7 5800X 8-Core Processor',             8, 16, 'NVIDIA GeForce RTX 3070',              '8 GB GDDR6', '32.0.16.1062', 32, 'NVMe SSD', 'Samsung 990 Pro 2TB', 2048)
ON CONFLICT DO NOTHING;

-- 4. Configurations
INSERT INTO configurations (configuration_id, system_id, captured_at, power_plan, power_plan_guid, game_mode, hags, game_dvr_enabled, visual_fx_setting, startup_count, selected_service_profile)
VALUES
('cfg-sys-peer-a', 'sys-peer-a', NOW() - INTERVAL '10 days', 'Balanced',         '381b4222-f694-41f0-9685-ff5bb260df2e', TRUE,  FALSE, TRUE,  'Custom / Balanced', 7, 'Standard'),
('cfg-sys-peer-b', 'sys-peer-b', NOW() - INTERVAL '10 days', 'High Performance', '8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c', TRUE,  FALSE, FALSE, 'Best Performance',  4, 'Optimized'),
('cfg-sys-peer-c', 'sys-peer-c', NOW() - INTERVAL '10 days', 'High Performance', '8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c', TRUE,  TRUE,  FALSE, 'Best Performance',  3, 'Optimized'),
('cfg-sys-peer-d', 'sys-peer-d', NOW() - INTERVAL '8 days',  'High Performance', '8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c', TRUE,  TRUE,  FALSE, 'Best Performance',  4, 'Optimized'),
('cfg-sys-peer-e', 'sys-peer-e', NOW() - INTERVAL '7 days',  'High Performance', '8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c', TRUE,  TRUE,  FALSE, 'Best Performance',  2, 'Optimized')
ON CONFLICT DO NOTHING;

-- 5. Benchmark Runs (Slide 5: System A 8,120; System B 8,540; System C 8,910)
INSERT INTO benchmark_runs (benchmark_id, system_id, configuration_id, benchmark_version, cpu_score, gpu_score, memory_score, storage_score, composite_score, latency_ms, run_time, test_conditions, created_at)
VALUES
('bench-sys-peer-a', 'sys-peer-a', 'cfg-sys-peer-a', 'OptiPC-Bench-1.0', 8100.0, 8150.0, 8080.0, 8140.0, 8120.0, 0.24, 6.4, 'AC power, baseline idle', NOW() - INTERVAL '10 days'),
('bench-sys-peer-b', 'sys-peer-b', 'cfg-sys-peer-b', 'OptiPC-Bench-1.0', 8590.0, 8480.0, 8520.0, 8560.0, 8540.0, 0.20, 6.1, 'AC power, baseline idle', NOW() - INTERVAL '10 days'),
('bench-sys-peer-c', 'sys-peer-c', 'cfg-sys-peer-c', 'OptiPC-Bench-1.0', 8960.0, 8890.0, 8870.0, 8920.0, 8910.0, 0.16, 5.8, 'AC power, baseline idle', NOW() - INTERVAL '10 days'),
('bench-sys-peer-d', 'sys-peer-d', 'cfg-sys-peer-d', 'OptiPC-Bench-1.0', 9340.0, 9250.0, 9200.0, 9310.0, 9280.0, 0.15, 5.5, 'AC power, baseline idle', NOW() - INTERVAL '8 days'),
('bench-sys-peer-e', 'sys-peer-e', 'cfg-sys-peer-e', 'OptiPC-Bench-1.0', 10500.0, 10600.0, 10200.0, 10400.0, 10450.0, 0.12, 5.0, 'AC power, baseline idle', NOW() - INTERVAL '7 days')
ON CONFLICT DO NOTHING;
