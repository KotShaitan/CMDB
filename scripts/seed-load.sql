-- Adds up to 100000 identifiable load-test devices without modifying existing data.
-- Run after migrations; repeatable in the absence of concurrent seed runs.
BEGIN;
SELECT pg_advisory_xact_lock(73421001);
INSERT INTO "Companies" ("Name") SELECT 'Locust Seed Company' WHERE NOT EXISTS (SELECT 1 FROM "Companies" WHERE "Name" = 'Locust Seed Company');
INSERT INTO "DeviceTypes" ("Name") SELECT 'Locust Seed Type' WHERE NOT EXISTS (SELECT 1 FROM "DeviceTypes" WHERE "Name" = 'Locust Seed Type');
INSERT INTO "DeviceStatuses" ("Name") SELECT 'Locust Seed Active' WHERE NOT EXISTS (SELECT 1 FROM "DeviceStatuses" WHERE "Name" = 'Locust Seed Active');
INSERT INTO "OperatingSystems" ("Name") SELECT 'Locust Seed OS' WHERE NOT EXISTS (SELECT 1 FROM "OperatingSystems" WHERE "Name" = 'Locust Seed OS');
INSERT INTO "Devices" ("DeviceTypeId", "OperatingSystemId", "StatusId", "CompanyId", "Hostname", "SerialNumber", "Percent")
SELECT t."Id", o."Id", s."Id", c."Id", 'locust-seed-' || n, 'LOCUST-SEED-' || n, n % 101
FROM generate_series(1, 100000) n
CROSS JOIN LATERAL (SELECT "Id" FROM "DeviceTypes" WHERE "Name" = 'Locust Seed Type' ORDER BY "Id" LIMIT 1) t
CROSS JOIN LATERAL (SELECT "Id" FROM "OperatingSystems" WHERE "Name" = 'Locust Seed OS' ORDER BY "Id" LIMIT 1) o
CROSS JOIN LATERAL (SELECT "Id" FROM "DeviceStatuses" WHERE "Name" = 'Locust Seed Active' ORDER BY "Id" LIMIT 1) s
CROSS JOIN LATERAL (SELECT "Id" FROM "Companies" WHERE "Name" = 'Locust Seed Company' ORDER BY "Id" LIMIT 1) c
WHERE NOT EXISTS (SELECT 1 FROM "Devices" d WHERE d."SerialNumber" = 'LOCUST-SEED-' || n);
COMMIT;
