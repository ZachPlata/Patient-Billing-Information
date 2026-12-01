-- ============================================================================
-- Metro Care DB - Test Data Seeder
-- Seeds 1,000 rows per table, and 100 users per role (400 Users total).
-- Note: DoctorFeeSchedules has a UNIQUE constraint on doctor_id, so it is
--       seeded with 100 rows (1 fee schedule per Doctor).
-- Default password for all seeded users: password123
-- ============================================================================

USE `metro_care_db`;

SET FOREIGN_KEY_CHECKS = 0;

-- Reset existing data so IDs and foreign keys align cleanly
-- (Using DELETE + AUTO_INCREMENT reset avoids MySQL #1701 on TRUNCATE with FK constraints)
DELETE FROM `PatientAccessLogs`;
DELETE FROM `StaffLoginLogs`;
DELETE FROM `PaymentRecords`;
DELETE FROM `BillingLineItems`;
DELETE FROM `BillingRecords`;
DELETE FROM `LabRequestItems`;
DELETE FROM `PrescriptionItems`;
DELETE FROM `HealthCheckups`;
DELETE FROM `NurseObservationLogs`;
DELETE FROM `PatientVitalsHistory`;
DELETE FROM `Admissions`;
DELETE FROM `Appointments`;
DELETE FROM `rooms`;
DELETE FROM `Patients`;
DELETE FROM `DoctorFeeSchedules`;
DELETE FROM `DoctorSpecialties`;
DELETE FROM `LabTestCatalog`;
DELETE FROM `MedicineCatalog`;
DELETE FROM `RoomsBeds`;
DELETE FROM `Users`;

ALTER TABLE `PatientAccessLogs` AUTO_INCREMENT = 1;
ALTER TABLE `StaffLoginLogs` AUTO_INCREMENT = 1;
ALTER TABLE `BillingLineItems` AUTO_INCREMENT = 1;
ALTER TABLE `LabRequestItems` AUTO_INCREMENT = 1;
ALTER TABLE `PrescriptionItems` AUTO_INCREMENT = 1;
ALTER TABLE `PatientVitalsHistory` AUTO_INCREMENT = 1;
ALTER TABLE `Admissions` AUTO_INCREMENT = 1;
ALTER TABLE `Appointments` AUTO_INCREMENT = 1;
ALTER TABLE `rooms` AUTO_INCREMENT = 1;
ALTER TABLE `DoctorFeeSchedules` AUTO_INCREMENT = 1;
ALTER TABLE `DoctorSpecialties` AUTO_INCREMENT = 1;
ALTER TABLE `Users` AUTO_INCREMENT = 1;

-- ----------------------------------------------------------------------------
-- 1. Users (100 Admin, 100 Doctor, 100 Nurse, 100 Billing = 400 rows)
--    user_id ranges:
--      1..100   = Admin
--      101..200 = Doctor
--      201..300 = Nurse
--      301..400 = Billing
-- ----------------------------------------------------------------------------

-- 1a. Admin (100)
INSERT INTO `Users` (
  `user_id`, `username`, `password_hash`, `full_name`, `role`, `email`,
  `contact_number`, `specialty`, `license_number`, `status`, `created_at`
)
SELECT
  seq.n,
  CONCAT('admin', LPAD(seq.n, 3, '0')),
  'password123',
  CONCAT(
    ELT(((seq.n - 1) % 10) + 1, 'Juan', 'Maria', 'Jose', 'Ana', 'Carlos', 'Elena', 'Miguel', 'Sofia', 'Luis', 'Carmen'),
    ' ',
    ELT((((seq.n - 1) DIV 10) % 10) + 1, 'Santos', 'Reyes', 'Cruz', 'Bautista', 'Ocampo', 'Garcia', 'Mendoza', 'Torres', 'Flores', 'Rivera'),
    ' (Admin ', LPAD(seq.n, 3, '0'), ')'
  ),
  'Admin',
  CONCAT('admin', LPAD(seq.n, 3, '0'), '@metrocare.local'),
  CONCAT('0917', LPAD(1000000 + seq.n, 7, '0')),
  NULL,
  NULL,
  CASE WHEN seq.n <= 90 THEN 'ACTIVE' WHEN seq.n <= 95 THEN 'INACTIVE' ELSE 'LOCKED' END,
  DATE_SUB(NOW(), INTERVAL (100 - seq.n) DAY)
FROM (
  SELECT a.d + b.d * 10 + 1 AS n
  FROM (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) a
  CROSS JOIN (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) b
) seq
ORDER BY seq.n;

-- 1b. Doctor (100)
INSERT INTO `Users` (
  `user_id`, `username`, `password_hash`, `full_name`, `role`, `email`,
  `contact_number`, `specialty`, `license_number`, `status`, `created_at`
)
SELECT
  100 + seq.n,
  CONCAT('doctor', LPAD(seq.n, 3, '0')),
  'password123',
  CONCAT(
    'Dr. ',
    ELT(((seq.n - 1) % 10) + 1, 'Marco', 'Isabel', 'Rafael', 'Clarissa', 'Gabriel', 'Patricia', 'Daniel', 'Bianca', 'Paolo', 'Teresa'),
    ' ',
    ELT((((seq.n - 1) DIV 10) % 10) + 1, 'Villanueva', 'Aquino', 'Ramos', 'Navarro', 'Castro', 'Salazar', 'Delgado', 'Soriano', 'Pascual', 'Mercado'),
    ' ', LPAD(seq.n, 3, '0')
  ),
  'Doctor',
  CONCAT('doctor', LPAD(seq.n, 3, '0'), '@metrocare.local'),
  CONCAT('0918', LPAD(2000000 + seq.n, 7, '0')),
  ELT(((seq.n - 1) % 10) + 1,
    'General Medicine', 'Cardiology', 'Pediatrics', 'Orthopedics', 'Dermatology',
    'Neurology', 'Internal Medicine', 'OB-GYN', 'ENT', 'Pulmonology'
  ),
  CONCAT('PRC-MD-', LPAD(seq.n, 4, '0')),
  CASE WHEN seq.n <= 90 THEN 'ACTIVE' WHEN seq.n <= 95 THEN 'INACTIVE' ELSE 'LOCKED' END,
  DATE_SUB(NOW(), INTERVAL (100 - seq.n) DAY)
FROM (
  SELECT a.d + b.d * 10 + 1 AS n
  FROM (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) a
  CROSS JOIN (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) b
) seq
ORDER BY seq.n;

-- 1c. Nurse (100)
INSERT INTO `Users` (
  `user_id`, `username`, `password_hash`, `full_name`, `role`, `email`,
  `contact_number`, `specialty`, `license_number`, `status`, `created_at`
)
SELECT
  200 + seq.n,
  CONCAT('nurse', LPAD(seq.n, 3, '0')),
  'password123',
  CONCAT(
    ELT(((seq.n - 1) % 10) + 1, 'Angela', 'Mark', 'Grace', 'Kevin', 'Christine', 'Jerome', 'Bea', 'Christian', 'Camille', 'Joshua'),
    ' ',
    ELT((((seq.n - 1) DIV 10) % 10) + 1, 'Dizon', 'Valdez', 'Alvarez', 'Morales', 'Jimenez', 'Perez', 'Gomez', 'Sanchez', 'Romero', 'Serrano'),
    ' (RN ', LPAD(seq.n, 3, '0'), ')'
  ),
  'Nurse',
  CONCAT('nurse', LPAD(seq.n, 3, '0'), '@metrocare.local'),
  CONCAT('0919', LPAD(3000000 + seq.n, 7, '0')),
  ELT(((seq.n - 1) % 5) + 1, 'ER / Triage', 'ICU', 'General Ward', 'Pediatrics Ward', 'Outpatient Care'),
  CONCAT('PRC-RN-', LPAD(seq.n, 4, '0')),
  CASE WHEN seq.n <= 90 THEN 'ACTIVE' WHEN seq.n <= 95 THEN 'INACTIVE' ELSE 'LOCKED' END,
  DATE_SUB(NOW(), INTERVAL (100 - seq.n) DAY)
FROM (
  SELECT a.d + b.d * 10 + 1 AS n
  FROM (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) a
  CROSS JOIN (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) b
) seq
ORDER BY seq.n;

-- 1d. Billing (100)
INSERT INTO `Users` (
  `user_id`, `username`, `password_hash`, `full_name`, `role`, `email`,
  `contact_number`, `specialty`, `license_number`, `status`, `created_at`
)
SELECT
  300 + seq.n,
  CONCAT('billing', LPAD(seq.n, 3, '0')),
  'password123',
  CONCAT(
    ELT(((seq.n - 1) % 10) + 1, 'Rachel', 'Patrick', 'Nicole', 'Bryan', 'Denise', 'Vincent', 'Katrina', 'Adrian', 'Melissa', 'Dennis'),
    ' ',
    ELT((((seq.n - 1) DIV 10) % 10) + 1, 'Manalo', 'Corpuz', 'Bautista', 'De Leon', 'Magno', 'Velasco', 'Padilla', 'Fernandez', 'Cabrera', 'Aguilar'),
    ' (Billing ', LPAD(seq.n, 3, '0'), ')'
  ),
  'Billing',
  CONCAT('billing', LPAD(seq.n, 3, '0'), '@metrocare.local'),
  CONCAT('0920', LPAD(4000000 + seq.n, 7, '0')),
  NULL,
  NULL,
  CASE WHEN seq.n <= 90 THEN 'ACTIVE' WHEN seq.n <= 95 THEN 'INACTIVE' ELSE 'LOCKED' END,
  DATE_SUB(NOW(), INTERVAL (100 - seq.n) DAY)
FROM (
  SELECT a.d + b.d * 10 + 1 AS n
  FROM (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) a
  CROSS JOIN (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) b
) seq
ORDER BY seq.n;

-- ----------------------------------------------------------------------------
-- 2. RoomsBeds (1,000 rows)
-- ----------------------------------------------------------------------------
INSERT INTO `RoomsBeds` (
  `bed_id`, `room_number`, `bed_number`, `room_type`, `daily_rate`, `is_occupied`
)
SELECT
  CONCAT('BED-', LPAD(seq.n, 4, '0')),
  CONCAT('RM-', LPAD(CEIL(seq.n / 4), 3, '0')),
  CONCAT('B', ((seq.n - 1) % 4) + 1),
  ELT(((seq.n - 1) % 4) + 1, 'Ward', 'Semi-Private', 'Private', 'ICU'),
  CASE ((seq.n - 1) % 4) + 1
    WHEN 1 THEN 1200.00
    WHEN 2 THEN 2500.00
    WHEN 3 THEN 4500.00
    ELSE 8500.00
  END,
  CASE WHEN seq.n % 3 = 0 THEN 1 ELSE 0 END
FROM (
  SELECT a.d + b.d * 10 + c.d * 100 + 1 AS n
  FROM (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) a
  CROSS JOIN (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) b
  CROSS JOIN (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) c
) seq
ORDER BY seq.n;

-- ----------------------------------------------------------------------------
-- 3. MedicineCatalog (1,000 rows)
-- ----------------------------------------------------------------------------
INSERT INTO `MedicineCatalog` (
  `medicine_code`, `name`, `dosage_unit`, `category`, `unit_price`, `stock_quantity`, `is_active`
)
SELECT
  CONCAT('MED-', LPAD(seq.n, 4, '0')),
  CONCAT(
    ELT(((seq.n - 1) % 10) + 1,
      'Paracetamol', 'Amoxicillin', 'Ibuprofen', 'Cetirizine', 'Metformin',
      'Losartan', 'Atorvastatin', 'Omeprazole', 'Azithromycin', 'Salbutamol'
    ),
    ' ',
    ELT((((seq.n - 1) DIV 10) % 5) + 1, '100mg', '250mg', '500mg', '10mg', '20mg'),
    ' #', LPAD(seq.n, 4, '0')
  ),
  ELT(((seq.n - 1) % 5) + 1, 'Tablet', 'Capsule', 'Syrup 60mL', 'Vial 10mL', 'Inhaler'),
  ELT(((seq.n - 1) % 6) + 1, 'Analgesic', 'Antibiotic', 'Antihistamine', 'Cardiovascular', 'Gastrointestinal', 'Respiratory'),
  ROUND(15.00 + ((seq.n * 17) % 485) + ((seq.n % 10) * 0.50), 2),
  20 + ((seq.n * 13) % 500),
  CASE WHEN seq.n % 20 = 0 THEN 0 ELSE 1 END
FROM (
  SELECT a.d + b.d * 10 + c.d * 100 + 1 AS n
  FROM (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) a
  CROSS JOIN (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) b
  CROSS JOIN (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) c
) seq
ORDER BY seq.n;

-- ----------------------------------------------------------------------------
-- 4. LabTestCatalog (1,000 rows)
-- ----------------------------------------------------------------------------
INSERT INTO `LabTestCatalog` (
  `test_code`, `test_name`, `category`, `price`, `turnaround_time`, `is_active`
)
SELECT
  CONCAT('LAB-', LPAD(seq.n, 4, '0')),
  CONCAT(
    ELT(((seq.n - 1) % 10) + 1,
      'Complete Blood Count', 'Urinalysis', 'Lipid Profile', 'Fasting Blood Sugar', 'Chest X-Ray',
      'ECG 12-Lead', 'Liver Function Test', 'Kidney Function Panel', 'Thyroid Panel', 'Electrolytes Panel'
    ),
    ' - Panel ', LPAD(seq.n, 4, '0')
  ),
  ELT(((seq.n - 1) % 5) + 1, 'Hematology', 'Clinical Microscopy', 'Chemistry', 'Imaging', 'Cardiology'),
  ROUND(250.00 + ((seq.n * 37) % 3500), 2),
  ELT(((seq.n - 1) % 4) + 1, '2 Hours', '4 Hours', '24 Hours', '48 Hours'),
  CASE WHEN seq.n % 25 = 0 THEN 0 ELSE 1 END
FROM (
  SELECT a.d + b.d * 10 + c.d * 100 + 1 AS n
  FROM (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) a
  CROSS JOIN (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) b
  CROSS JOIN (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) c
) seq
ORDER BY seq.n;

-- ----------------------------------------------------------------------------
-- 5. DoctorSpecialties (1,000 rows)
-- ----------------------------------------------------------------------------
INSERT INTO `DoctorSpecialties` (
  `specialty_name`, `description`, `is_active`
)
SELECT
  CONCAT(
    ELT(((seq.n - 1) % 10) + 1,
      'General Medicine', 'Cardiology', 'Pediatrics', 'Orthopedics', 'Dermatology',
      'Neurology', 'Internal Medicine', 'OB-GYN', 'ENT', 'Pulmonology'
    ),
    ' - Division ', LPAD(seq.n, 4, '0')
  ),
  CONCAT('Clinical division #', seq.n, ' for specialized consultation and patient care.'),
  CASE WHEN seq.n % 20 = 0 THEN 0 ELSE 1 END
FROM (
  SELECT a.d + b.d * 10 + c.d * 100 + 1 AS n
  FROM (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) a
  CROSS JOIN (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) b
  CROSS JOIN (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) c
) seq
ORDER BY seq.n;

-- ----------------------------------------------------------------------------
-- 6. DoctorFeeSchedules (100 rows - 1 per Doctor due to uq_doctor_fee)
-- ----------------------------------------------------------------------------
INSERT INTO `DoctorFeeSchedules` (
  `doctor_id`, `standard_fee`, `follow_up_fee`, `schedule_days`
)
SELECT
  100 + seq.n,
  ROUND(500.00 + ((seq.n % 10) * 100.00), 2),
  ROUND(300.00 + ((seq.n % 10) * 50.00), 2),
  ELT(((seq.n - 1) % 4) + 1, 'Mon-Wed-Fri', 'Tue-Thu-Sat', 'Mon-Fri', 'Daily')
FROM (
  SELECT a.d + b.d * 10 + 1 AS n
  FROM (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) a
  CROSS JOIN (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) b
) seq
ORDER BY seq.n;

-- ----------------------------------------------------------------------------
-- 7. Patients (1,000 rows)
-- ----------------------------------------------------------------------------
INSERT INTO `Patients` (
  `patient_id`, `full_name`, `date_of_birth`, `gender`, `contact_number`,
  `address`, `emergency_contact_name`, `emergency_contact_phone`, `blood_type`,
  `allergies`, `medical_history`, `current_medications`, `current_status`,
  `assigned_doctor_id`, `created_at`
)
SELECT
  CONCAT('PAT-', LPAD(seq.n, 4, '0')),
  CONCAT(
    ELT(((seq.n - 1) % 10) + 1, 'Liam', 'Sophia', 'Noah', 'Olivia', 'Ethan', 'Mia', 'Lucas', 'Chloe', 'Mateo', 'Ella'),
    ' ',
    ELT((((seq.n - 1) DIV 10) % 10) + 1, 'Tan', 'Lim', 'Sy', 'Ong', 'Chua', 'Go', 'Yu', 'Ang', 'Co', 'Dy'),
    ' ', LPAD(seq.n, 4, '0')
  ),
  DATE_SUB('2005-01-01', INTERVAL (seq.n * 17) % 18000 DAY),
  ELT(((seq.n - 1) % 3) + 1, 'Male', 'Female', 'Other'),
  CONCAT('0921', LPAD(5000000 + seq.n, 7, '0')),
  CONCAT(seq.n, ' Mabini St., Metro Manila'),
  CONCAT('Emergency Contact ', LPAD(seq.n, 4, '0')),
  CONCAT('0922', LPAD(6000000 + seq.n, 7, '0')),
  ELT(((seq.n - 1) % 8) + 1, 'A+', 'A-', 'B+', 'B-', 'AB+', 'AB-', 'O+', 'O-'),
  ELT(((seq.n - 1) % 4) + 1, 'None known', 'Penicillin', 'Seafood', 'Dust / Pollen'),
  ELT(((seq.n - 1) % 4) + 1, 'No significant history', 'Hypertension', 'Type 2 Diabetes', 'Mild Asthma'),
  ELT(((seq.n - 1) % 3) + 1, 'None', 'Maintenance Amlodipine 5mg', 'Metformin 500mg'),
  ELT(((seq.n - 1) % 3) + 1, 'Outpatient', 'Admitted', 'Discharged'),
  101 + ((seq.n - 1) % 100),
  DATE_SUB(NOW(), INTERVAL (1000 - seq.n) HOUR)
FROM (
  SELECT a.d + b.d * 10 + c.d * 100 + 1 AS n
  FROM (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) a
  CROSS JOIN (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) b
  CROSS JOIN (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) c
) seq
ORDER BY seq.n;

-- ----------------------------------------------------------------------------
-- 8. rooms (1,000 rows; first 100 linked 1-to-1 to Doctors due to uq_rooms_doctor)
-- ----------------------------------------------------------------------------
INSERT INTO `rooms` (
  `room_id`, `room_name`, `room_type`, `doctor_id`, `status`
)
SELECT
  seq.n,
  CONCAT('Room ', 100 + seq.n),
  ELT(((seq.n - 1) % 3) + 1, 'Consultation', 'Triage', 'Procedure'),
  CASE WHEN seq.n <= 100 THEN 100 + seq.n ELSE NULL END,
  CASE WHEN seq.n % 15 = 0 THEN 'Maintenance' ELSE 'Available' END
FROM (
  SELECT a.d + b.d * 10 + c.d * 100 + 1 AS n
  FROM (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) a
  CROSS JOIN (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) b
  CROSS JOIN (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) c
) seq
ORDER BY seq.n;

-- ----------------------------------------------------------------------------
-- 9. Appointments (1,000 rows)
--    First 200 rows give every doctor (101..200) 2 'Scheduled' appointments
--    for CURDATE() so the Doctor Consultation Queue is populated for any login.
-- ----------------------------------------------------------------------------
INSERT INTO `Appointments` (
  `patient_id`, `doctor_id`, `room_id`, `scheduled_date`, `scheduled_time`,
  `reason`, `status`, `created_at`
)
SELECT
  CONCAT('PAT-', LPAD(seq.n, 4, '0')),
  101 + ((seq.n - 1) % 100),
  seq.n,
  CASE WHEN seq.n <= 300 THEN CURDATE() ELSE DATE_ADD(CURDATE(), INTERVAL ((seq.n * 7) % 31) - 15 DAY) END,
  ELT(((seq.n - 1) % 6) + 1, '08:30 AM', '09:30 AM', '10:30 AM', '01:30 PM', '02:30 PM', '03:30 PM'),
  ELT(((seq.n - 1) % 5) + 1, 'Annual Checkup', 'Follow-up Consultation', 'Fever & Cough', 'Blood Pressure Monitoring', 'Lab Result Review'),
  CASE WHEN seq.n <= 200 THEN 'Scheduled' ELSE ELT(((seq.n * 3) % 5) + 1, 'Scheduled', 'In Consultation', 'Completed', 'Cancelled', 'No-Show') END,
  DATE_SUB(NOW(), INTERVAL (1000 - seq.n) HOUR)
FROM (
  SELECT a.d + b.d * 10 + c.d * 100 + 1 AS n
  FROM (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) a
  CROSS JOIN (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) b
  CROSS JOIN (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) c
) seq
ORDER BY seq.n;

-- ----------------------------------------------------------------------------
-- 10. Admissions (1,000 rows)
-- ----------------------------------------------------------------------------
INSERT INTO `Admissions` (
  `admission_id`, `patient_id`, `bed_id`, `admitted_by_nurse_id`, `admission_date`,
  `discharge_date`, `discharge_notes`, `status`
)
SELECT
  seq.n,
  CONCAT('PAT-', LPAD(seq.n, 4, '0')),
  CONCAT('BED-', LPAD(seq.n, 4, '0')),
  201 + ((seq.n - 1) % 100),
  DATE_SUB(NOW(), INTERVAL ((seq.n % 30) + 2) DAY),
  CASE WHEN ((seq.n - 1) % 3) + 1 = 1 THEN NULL ELSE DATE_SUB(NOW(), INTERVAL (seq.n % 2) DAY) END,
  CASE WHEN ((seq.n - 1) % 3) + 1 = 1 THEN NULL ELSE 'Patient stable and cleared for discharge.' END,
  ELT(((seq.n - 1) % 3) + 1, 'Admitted', 'Discharged', 'Transferred')
FROM (
  SELECT a.d + b.d * 10 + c.d * 100 + 1 AS n
  FROM (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) a
  CROSS JOIN (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) b
  CROSS JOIN (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) c
) seq
ORDER BY seq.n;

-- ----------------------------------------------------------------------------
-- 11. PatientVitalsHistory (1,000 rows)
-- ----------------------------------------------------------------------------
INSERT INTO `PatientVitalsHistory` (
  `patient_id`, `taken_by_nurse_id`, `blood_pressure`, `pulse_rate`,
  `temperature`, `weight_kg`, `recorded_at`
)
SELECT
  CONCAT('PAT-', LPAD(seq.n, 4, '0')),
  201 + ((seq.n - 1) % 100),
  CONCAT(110 + (seq.n % 30), '/', 70 + (seq.n % 20)),
  65 + (seq.n % 35),
  ROUND(36.2 + ((seq.n % 20) * 0.1), 1),
  ROUND(48.00 + (seq.n % 45), 2),
  DATE_SUB(NOW(), INTERVAL (1000 - seq.n) HOUR)
FROM (
  SELECT a.d + b.d * 10 + c.d * 100 + 1 AS n
  FROM (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) a
  CROSS JOIN (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) b
  CROSS JOIN (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) c
) seq
ORDER BY seq.n;

-- ----------------------------------------------------------------------------
-- 12. NurseObservationLogs (1,000 rows)
-- ----------------------------------------------------------------------------
INSERT INTO `NurseObservationLogs` (
  `log_id`, `patient_id`, `nurse_id`, `shift`, `vitals_summary`,
  `clinical_observation`, `action_taken`, `timestamp`
)
SELECT
  CONCAT('NLOG-', LPAD(seq.n, 4, '0')),
  CONCAT('PAT-', LPAD(seq.n, 4, '0')),
  201 + ((seq.n - 1) % 100),
  ELT(((seq.n - 1) % 3) + 1, 'Morning (6AM-2PM)', 'Afternoon (2PM-10PM)', 'Night (10PM-6AM)'),
  CONCAT('BP ', 110 + (seq.n % 25), '/', 70 + (seq.n % 15), ', Temp 36.', (seq.n % 9), 'C'),
  'Patient resting comfortably; vitals monitored on schedule.',
  'Administered prescribed oral medication and updated chart.',
  DATE_SUB(NOW(), INTERVAL (1000 - seq.n) HOUR)
FROM (
  SELECT a.d + b.d * 10 + c.d * 100 + 1 AS n
  FROM (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) a
  CROSS JOIN (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) b
  CROSS JOIN (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) c
) seq
ORDER BY seq.n;

-- ----------------------------------------------------------------------------
-- 13. HealthCheckups (1,000 rows)
-- ----------------------------------------------------------------------------
INSERT INTO `HealthCheckups` (
  `checkup_id`, `patient_id`, `doctor_id`, `checkup_date`, `blood_pressure`,
  `pulse_rate`, `temperature`, `weight_kg`, `chief_complaint`,
  `subjective_symptoms`, `objective_findings`, `final_diagnosis`, `clinical_notes`
)
SELECT
  CONCAT('CHK-', LPAD(seq.n, 4, '0')),
  CONCAT('PAT-', LPAD(seq.n, 4, '0')),
  101 + ((seq.n - 1) % 100),
  DATE_SUB(NOW(), INTERVAL (1000 - seq.n) HOUR),
  CONCAT(115 + (seq.n % 25), '/', 75 + (seq.n % 15)),
  68 + (seq.n % 30),
  ROUND(36.4 + ((seq.n % 15) * 0.1), 1),
  ROUND(50.00 + (seq.n % 40), 2),
  ELT(((seq.n - 1) % 4) + 1, 'Persistent cough and mild fever', 'Routine follow-up', 'Headache and dizziness', 'Abdominal discomfort'),
  'Patient reports symptoms for 2 days.',
  'Alert, oriented, clear breath sounds.',
  ELT(((seq.n - 1) % 4) + 1, 'Upper Respiratory Tract Infection', 'Essential Hypertension', 'Tension Headache', 'Acute Gastritis'),
  'Advised rest, hydration, and follow-up after 7 days.'
FROM (
  SELECT a.d + b.d * 10 + c.d * 100 + 1 AS n
  FROM (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) a
  CROSS JOIN (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) b
  CROSS JOIN (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) c
) seq
ORDER BY seq.n;

-- ----------------------------------------------------------------------------
-- 14. PrescriptionItems (1,000 rows)
-- ----------------------------------------------------------------------------
INSERT INTO `PrescriptionItems` (
  `checkup_id`, `patient_id`, `medicine_code`, `medicine_name`,
  `dosage`, `frequency`, `duration`, `instructions`, `date_prescribed`
)
SELECT
  CONCAT('CHK-', LPAD(seq.n, 4, '0')),
  CONCAT('PAT-', LPAD(seq.n, 4, '0')),
  CONCAT('MED-', LPAD(seq.n, 4, '0')),
  CONCAT(
    ELT(((seq.n - 1) % 10) + 1,
      'Paracetamol', 'Amoxicillin', 'Ibuprofen', 'Cetirizine', 'Metformin',
      'Losartan', 'Atorvastatin', 'Omeprazole', 'Azithromycin', 'Salbutamol'
    ),
    ' 500mg'
  ),
  '1 tablet',
  ELT(((seq.n - 1) % 3) + 1, 'Once daily', 'Twice daily', 'Every 8 hours'),
  ELT(((seq.n - 1) % 3) + 1, '5 days', '7 days', '14 days'),
  'Take after meals with a full glass of water.',
  DATE_SUB(NOW(), INTERVAL (1000 - seq.n) HOUR)
FROM (
  SELECT a.d + b.d * 10 + c.d * 100 + 1 AS n
  FROM (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) a
  CROSS JOIN (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) b
  CROSS JOIN (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) c
) seq
ORDER BY seq.n;

-- ----------------------------------------------------------------------------
-- 15. LabRequestItems (1,000 rows)
-- ----------------------------------------------------------------------------
INSERT INTO `LabRequestItems` (
  `checkup_id`, `patient_id`, `test_code`, `urgency`,
  `clinical_indication`, `status`, `results_summary`, `requested_at`
)
SELECT
  CONCAT('CHK-', LPAD(seq.n, 4, '0')),
  CONCAT('PAT-', LPAD(seq.n, 4, '0')),
  CONCAT('LAB-', LPAD(seq.n, 4, '0')),
  CASE WHEN seq.n % 5 = 0 THEN 'STAT' ELSE 'Routine' END,
  'Baseline diagnostic evaluation',
  ELT(((seq.n - 1) % 4) + 1, 'Pending', 'Processing', 'Completed', 'Cancelled'),
  CASE WHEN ((seq.n - 1) % 4) + 1 = 3 THEN 'Results within normal reference range.' ELSE NULL END,
  DATE_SUB(NOW(), INTERVAL (1000 - seq.n) HOUR)
FROM (
  SELECT a.d + b.d * 10 + c.d * 100 + 1 AS n
  FROM (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) a
  CROSS JOIN (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) b
  CROSS JOIN (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) c
) seq
ORDER BY seq.n;

-- ----------------------------------------------------------------------------
-- 16. BillingRecords (1,000 rows)
--     Note: remaining_balance is a STORED GENERATED column, so it is omitted.
-- ----------------------------------------------------------------------------
INSERT INTO `BillingRecords` (
  `bill_id`, `patient_id`, `admission_id`, `billing_status`,
  `total_amount`, `amount_paid`, `due_date`, `breakdown_notes`, `created_at`
)
SELECT
  CONCAT('BILL-', LPAD(seq.n, 4, '0')),
  CONCAT('PAT-', LPAD(seq.n, 4, '0')),
  seq.n,
  ELT(((seq.n - 1) % 4) + 1, 'Unpaid', 'Partial', 'Paid', 'Cancelled'),
  ROUND(1500.00 + ((seq.n * 45) % 15000), 2),
  CASE ((seq.n - 1) % 4) + 1
    WHEN 1 THEN 0.00
    WHEN 2 THEN ROUND((1500.00 + ((seq.n * 45) % 15000)) * 0.50, 2)
    WHEN 3 THEN ROUND(1500.00 + ((seq.n * 45) % 15000), 2)
    ELSE 0.00
  END,
  DATE_ADD(NOW(), INTERVAL 15 DAY),
  'Consultation, room/bed, and laboratory charges',
  DATE_SUB(NOW(), INTERVAL (1000 - seq.n) HOUR)
FROM (
  SELECT a.d + b.d * 10 + c.d * 100 + 1 AS n
  FROM (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) a
  CROSS JOIN (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) b
  CROSS JOIN (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) c
) seq
ORDER BY seq.n;

-- ----------------------------------------------------------------------------
-- 17. BillingLineItems (1,000 rows)
--     Note: subtotal is a STORED GENERATED column, so it is omitted.
-- ----------------------------------------------------------------------------
INSERT INTO `BillingLineItems` (
  `bill_id`, `item_type`, `description`, `quantity`, `unit_price`
)
SELECT
  CONCAT('BILL-', LPAD(seq.n, 4, '0')),
  ELT(((seq.n - 1) % 5) + 1, 'Consultation', 'RoomBed', 'Laboratory', 'Medication', 'Other'),
  CONCAT('Charge item #', seq.n, ' - Clinical Service'),
  1 + (seq.n % 4),
  ROUND(350.00 + ((seq.n * 25) % 2500), 2)
FROM (
  SELECT a.d + b.d * 10 + c.d * 100 + 1 AS n
  FROM (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) a
  CROSS JOIN (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) b
  CROSS JOIN (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) c
) seq
ORDER BY seq.n;

-- ----------------------------------------------------------------------------
-- 18. PaymentRecords (1,000 rows)
-- ----------------------------------------------------------------------------
INSERT INTO `PaymentRecords` (
  `payment_id`, `bill_id`, `patient_id`, `amount_due_before`, `amount_paid`,
  `remaining_balance_after`, `payment_method`, `official_receipt_number`,
  `cashier_user_id`, `payment_date`, `notes`
)
SELECT
  CONCAT('PAY-', LPAD(seq.n, 4, '0')),
  CONCAT('BILL-', LPAD(seq.n, 4, '0')),
  CONCAT('PAT-', LPAD(seq.n, 4, '0')),
  ROUND(1500.00 + ((seq.n * 45) % 15000), 2),
  ROUND((1500.00 + ((seq.n * 45) % 15000)) * 0.50, 2),
  ROUND((1500.00 + ((seq.n * 45) % 15000)) * 0.50, 2),
  ELT(((seq.n - 1) % 6) + 1, 'Cash', 'GCash', 'Credit card', 'Debit card', 'Bank Transfer', 'HMO/Insurance'),
  CONCAT('OR-2026-', LPAD(seq.n, 4, '0')),
  301 + ((seq.n - 1) % 100),
  DATE_SUB(NOW(), INTERVAL (1000 - seq.n) HOUR),
  'Seeded test payment record'
FROM (
  SELECT a.d + b.d * 10 + c.d * 100 + 1 AS n
  FROM (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) a
  CROSS JOIN (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) b
  CROSS JOIN (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) c
) seq
ORDER BY seq.n;

-- ----------------------------------------------------------------------------
-- 19. StaffLoginLogs (1,000 rows)
-- ----------------------------------------------------------------------------
INSERT INTO `StaffLoginLogs` (
  `staff_id`, `event_type`, `terminal_ip`, `timestamp`
)
SELECT
  1 + ((seq.n - 1) % 400),
  ELT(((seq.n - 1) % 3) + 1, 'Login', 'Logout', 'Failed Attempt'),
  CONCAT('192.168.1.', 10 + (seq.n % 200)),
  DATE_SUB(NOW(), INTERVAL (1000 - seq.n) MINUTE)
FROM (
  SELECT a.d + b.d * 10 + c.d * 100 + 1 AS n
  FROM (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) a
  CROSS JOIN (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) b
  CROSS JOIN (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) c
) seq
ORDER BY seq.n;

-- ----------------------------------------------------------------------------
-- 20. PatientAccessLogs (1,000 rows)
-- ----------------------------------------------------------------------------
INSERT INTO `PatientAccessLogs` (
  `staff_id`, `patient_id`, `action_taken`, `timestamp`
)
SELECT
  1 + ((seq.n - 1) % 400),
  CONCAT('PAT-', LPAD(seq.n, 4, '0')),
  ELT(((seq.n - 1) % 4) + 1, 'Viewed Patient Profile', 'Updated Vitals', 'Reviewed Lab Results', 'Generated Billing Statement'),
  DATE_SUB(NOW(), INTERVAL (1000 - seq.n) MINUTE)
FROM (
  SELECT a.d + b.d * 10 + c.d * 100 + 1 AS n
  FROM (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) a
  CROSS JOIN (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) b
  CROSS JOIN (SELECT 0 AS d UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) c
) seq
ORDER BY seq.n;

ALTER TABLE `Users` AUTO_INCREMENT = 401;
ALTER TABLE `rooms` AUTO_INCREMENT = 1001;
ALTER TABLE `Admissions` AUTO_INCREMENT = 1001;

SET FOREIGN_KEY_CHECKS = 1;
