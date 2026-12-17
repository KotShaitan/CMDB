-- Optional, repeatable demo dataset. Existing records and credentials are not modified.
-- Execute against the application's PostgreSQL database with psql -v ON_ERROR_STOP=1.
BEGIN;
DO $$
DECLARE
  company_id integer; type_id integer; manufacturer_id integer; model_id integer;
  os_id integer; status_id integer; software_id integer; device_id integer;
  user_id integer; view_id integer; i integer;
BEGIN
  SELECT "Id" INTO user_id FROM "Users" ORDER BY "Id" LIMIT 1;
  IF user_id IS NULL THEN
    RAISE EXCEPTION 'An existing application user is required for the demo view';
  END IF;

  IF NOT EXISTS (SELECT 1 FROM "Companies" WHERE "Name" = 'Demo Company') THEN
    INSERT INTO "Companies" ("Name", "Address", "PhoneNumber", "Email", "Domain")
      VALUES ('Demo Company', 'Demo City, 10 Example Street', '+1-202-555-0100', 'contact@example.test', 'example.test');
  END IF;
  SELECT "Id" INTO company_id FROM "Companies" WHERE "Name" = 'Demo Company' ORDER BY "Id" LIMIT 1;

  IF NOT EXISTS (SELECT 1 FROM "Locations" WHERE "Name" = 'Demo Office' AND "CompanyId" = company_id) THEN
    INSERT INTO "Locations" ("Name", "Address", "CompanyId") VALUES ('Demo Office', 'Demo City, 10 Example Street', company_id);
  END IF;
  IF NOT EXISTS (SELECT 1 FROM "Employees" WHERE "Email" = 'demo.employee@example.test') THEN
    INSERT INTO "Employees" ("FirstName", "LastName", "MiddleName", "Email", "PhoneNumber", "CompanyId")
      VALUES ('Alex', 'Demo', NULL, 'demo.employee@example.test', '+1-202-555-0101', company_id);
  END IF;
  IF NOT EXISTS (SELECT 1 FROM "Manufacturers" WHERE "Name" = 'Demo Manufacturer') THEN
    INSERT INTO "Manufacturers" ("Name") VALUES ('Demo Manufacturer');
  END IF;
  SELECT "Id" INTO manufacturer_id FROM "Manufacturers" WHERE "Name" = 'Demo Manufacturer' ORDER BY "Id" LIMIT 1;
  IF NOT EXISTS (SELECT 1 FROM "DeviceTypes" WHERE "Name" = 'Demo Workstation') THEN
    INSERT INTO "DeviceTypes" ("Name") VALUES ('Demo Workstation');
  END IF;
  SELECT "Id" INTO type_id FROM "DeviceTypes" WHERE "Name" = 'Demo Workstation' ORDER BY "Id" LIMIT 1;
  IF NOT EXISTS (SELECT 1 FROM "DeviceModels" WHERE "Name" = 'Demo Model 100' AND "ManufacturerId" = manufacturer_id AND "DeviceTypeId" = type_id) THEN
    INSERT INTO "DeviceModels" ("Name", "ManufacturerId", "DeviceTypeId") VALUES ('Demo Model 100', manufacturer_id, type_id);
  END IF;
  SELECT "Id" INTO model_id FROM "DeviceModels" WHERE "Name" = 'Demo Model 100' AND "ManufacturerId" = manufacturer_id AND "DeviceTypeId" = type_id ORDER BY "Id" LIMIT 1;
  IF NOT EXISTS (SELECT 1 FROM "DeviceStatuses" WHERE "Name" = 'Demo Active') THEN
    INSERT INTO "DeviceStatuses" ("Name") VALUES ('Demo Active');
  END IF;
  SELECT "Id" INTO status_id FROM "DeviceStatuses" WHERE "Name" = 'Demo Active' ORDER BY "Id" LIMIT 1;
  IF NOT EXISTS (SELECT 1 FROM "OperatingSystems" WHERE "Name" = 'Demo Linux') THEN
    INSERT INTO "OperatingSystems" ("Name", "Version", "Architecture", "Core") VALUES ('Demo Linux', '1.0', 'x86_64', 'Linux');
  END IF;
  SELECT "Id" INTO os_id FROM "OperatingSystems" WHERE "Name" = 'Demo Linux' ORDER BY "Id" LIMIT 1;
  IF NOT EXISTS (SELECT 1 FROM "Software" WHERE "Name" = 'Demo Office Suite') THEN
    INSERT INTO "Software" ("Name", "Version") VALUES ('Demo Office Suite', '1.0');
  END IF;
  SELECT "Id" INTO software_id FROM "Software" WHERE "Name" = 'Demo Office Suite' ORDER BY "Id" LIMIT 1;

  FOR i IN 1..5 LOOP
    SELECT "Id" INTO device_id FROM "Devices" WHERE "SerialNumber" = 'DEMO-SN-' || lpad(i::text, 3, '0') ORDER BY "Id" LIMIT 1;
    IF device_id IS NULL THEN
      INSERT INTO "Devices" ("DeviceTypeId", "DeviceModelId", "OperatingSystemId", "StatusId", "CompanyId", "Hostname", "IPAddress", "DomainName", "Percent", "SerialNumber")
        VALUES (type_id, model_id, os_id, status_id, company_id, 'demo-pc-' || lpad(i::text, 2, '0'), '192.0.2.' || (10 + i)::text, 'example.test', i * 15, 'DEMO-SN-' || lpad(i::text, 3, '0')) RETURNING "Id" INTO device_id;
    END IF;
    INSERT INTO "DeviceSoftware" ("DevicesId", "SoftwareId") VALUES (device_id, software_id) ON CONFLICT DO NOTHING;
  END LOOP;

  SELECT "Id" INTO view_id FROM "DeviceViews" WHERE "UserId" = user_id AND "Name" = 'Demo inventory' ORDER BY "Id" LIMIT 1;
  IF view_id IS NULL THEN
    INSERT INTO "DeviceViews" ("Name", "UserId") VALUES ('Demo inventory', user_id) RETURNING "Id" INTO view_id;
  END IF;
  INSERT INTO "DeviceViewFields" ("DeviceViewId", "ViewFieldId", "Position")
    SELECT view_id, "Id", row_number() OVER (ORDER BY "Id")::integer - 1 FROM "ViewFields"
    WHERE "Name" IN ('Hostname', 'IPAddress', 'Company', 'Status', 'SerialNumber')
    ON CONFLICT DO NOTHING;
END $$;
COMMIT;
