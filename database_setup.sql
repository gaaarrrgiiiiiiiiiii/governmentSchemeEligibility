-- GovScheme Database Complete Setup Script
-- Run this script in pgAdmin or psql to setup the database schema and insert mock data.
-- WARNING: This will DROP existing tables and data to ensure a clean state.

-- 1. Drop existing tables (in correct order to respect foreign keys)
DROP TABLE IF EXISTS scheme_views CASCADE;
DROP TABLE IF EXISTS notifications CASCADE;
DROP TABLE IF EXISTS activity_log CASCADE;
DROP TABLE IF EXISTS applications CASCADE;
DROP TABLE IF EXISTS schemes CASCADE;
DROP TABLE IF EXISTS users CASCADE;

-- 2. Create Users Table
CREATE TABLE users (
    id SERIAL PRIMARY KEY,
    full_name VARCHAR(100),
    email VARCHAR(100) UNIQUE,
    password_hash VARCHAR(256),
    role VARCHAR(20),
    age INT,
    income DECIMAL,
    gender VARCHAR(10),
    caste VARCHAR(20),
    state VARCHAR(50),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- 3. Create Schemes Table (with 12 new columns)
CREATE TABLE schemes (
    id SERIAL PRIMARY KEY,
    name VARCHAR(150),
    category VARCHAR(50),
    ministry VARCHAR(100),
    description TEXT,
    benefits TEXT,
    income_limit DECIMAL,
    age_min INT,
    age_max INT,
    gender VARCHAR(10),
    caste VARCHAR(20),
    deadline DATE,
    state VARCHAR(50),
    active BOOLEAN DEFAULT TRUE,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    -- NEW COLUMNS
    scheme_type VARCHAR(20),
    sponsoring_body VARCHAR(150),
    application_start DATE,
    application_deadline DATE,
    duration VARCHAR(100),
    how_to_apply TEXT,
    documents_required TEXT,
    official_website VARCHAR(200),
    helpline VARCHAR(50),
    disbursement_mode VARCHAR(100),
    renewal_required BOOLEAN,
    max_applicants INT
);

-- 4. Create Applications Table
CREATE TABLE applications (
    id SERIAL PRIMARY KEY,
    user_id INT REFERENCES users(id),
    scheme_id INT REFERENCES schemes(id),
    status VARCHAR(20), -- 'Pending', 'Approved', 'Rejected'
    applied_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    reviewed_at TIMESTAMP,
    remarks TEXT
);

-- 5. Create Activity Log Table (NEW)
CREATE TABLE activity_log (
    id SERIAL PRIMARY KEY,
    admin_id INT REFERENCES users(id),
    action_type VARCHAR(50),
    description VARCHAR(300),
    target_user_id INT,
    target_scheme_id INT,
    logged_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- 6. Create Notifications Table (NEW)
CREATE TABLE notifications (
    id SERIAL PRIMARY KEY,
    user_id INT REFERENCES users(id),
    message VARCHAR(300),
    type VARCHAR(30), -- 'deadline', 'approval', 'rejection'
    is_read BOOLEAN DEFAULT FALSE,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- 7. Create Scheme Views Table (NEW)
CREATE TABLE scheme_views (
    id SERIAL PRIMARY KEY,
    user_id INT REFERENCES users(id),
    scheme_id INT REFERENCES schemes(id),
    viewed_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- ==========================================
-- INSERT MOCK DATA
-- ==========================================

-- Insert Admins
INSERT INTO users (full_name, email, password_hash, role, age, income, gender, caste, state) VALUES
('System Admin', 'admin@gov.in', 'admin123', 'admin', 45, 1000000, 'Male', 'General', 'Delhi'),
('Scheme Manager', 'manager@gov.in', 'admin123', 'admin', 38, 800000, 'Female', 'General', 'Delhi');

-- Insert Citizens
INSERT INTO users (full_name, email, password_hash, role, age, income, gender, caste, state) VALUES
('Ramesh Kumar', 'ramesh@email.com', 'pass123', 'citizen', 25, 200000, 'Male', 'OBC', 'Maharashtra'),
('Priya Sharma', 'priya@email.com', 'pass123', 'citizen', 22, 150000, 'Female', 'General', 'Karnataka'),
('Amit Singh', 'amit@email.com', 'pass123', 'citizen', 35, 180000, 'Male', 'SC', 'Uttar Pradesh'),
('Sunita Devi', 'sunita@email.com', 'pass123', 'citizen', 65, 50000, 'Female', 'ST', 'Jharkhand'),
('Vikram Patel', 'vikram@email.com', 'pass123', 'citizen', 40, 300000, 'Male', 'OBC', 'Gujarat');

-- Insert 15 Schemes
INSERT INTO schemes (
    name, category, ministry, description, benefits, income_limit, age_min, age_max, 
    gender, caste, deadline, state, active, scheme_type, sponsoring_body, application_start, 
    application_deadline, duration, how_to_apply, documents_required, official_website, 
    helpline, disbursement_mode, renewal_required, max_applicants
) VALUES 
('Pradhan Mantri Awas Yojana (PMAY)', 'Housing', 'Ministry of Housing and Urban Affairs', 'Housing for all scheme aimed at providing affordable housing to the urban poor.', 'Financial assistance for house construction or buying.', 300000, 18, 70, 'All', 'All', '2026-12-31', 'All', TRUE, 'Public', 'Central Government', '2024-01-01', '2026-12-31', 'One-time', '1. Register online\n2. Fill application\n3. Upload documents\n4. Submit', 'Aadhar Card, Income Certificate, Bank Details', 'https://pmaymis.gov.in/', '1800-11-6163', 'Direct Benefit Transfer (DBT)', FALSE, 0),
('PM Kisan Samman Nidhi', 'Agriculture', 'Ministry of Agriculture', 'Income support to all landholding farmer families.', 'Rs. 6000 per year in three equal installments.', 0, 18, 100, 'All', 'All', '2026-06-30', 'All', TRUE, 'Public', 'Central Government', '2024-01-01', '2026-06-30', 'Annual', '1. Visit PM Kisan portal\n2. Click on New Farmer Registration\n3. Enter Aadhaar details\n4. Submit form', 'Aadhaar Card, Land Details, Bank Account', 'https://pmkisan.gov.in/', '155261', 'Direct Benefit Transfer (DBT)', TRUE, 0),
('Reliance Foundation Scholarship', 'Education', 'Private Foundation', 'Scholarship for meritorious students pursuing undergraduate studies.', 'Up to Rs. 2,000,000 for degree duration.', 300000, 17, 25, 'All', 'All', '2026-05-15', 'All', TRUE, 'Private', 'Reliance Foundation', '2026-01-01', '2026-05-15', '4 Years', '1. Apply on Reliance portal\n2. Complete aptitude test\n3. Interview\n4. Final Selection', '10th/12th Marksheets, Income Proof, ID Proof', 'https://scholarships.reliancefoundation.org/', '1800-3000', 'Bank Transfer', TRUE, 5000),
('Mudra Yojana', 'Business', 'Ministry of Finance', 'Loans to micro-enterprises and small businesses.', 'Loans up to Rs. 10 Lakhs without collateral.', 0, 18, 65, 'All', 'All', '2026-12-31', 'All', TRUE, 'Public', 'Central Government', '2024-01-01', '2026-12-31', 'Loan Term', '1. Visit nearest bank\n2. Present business plan\n3. Fill Mudra application', 'ID Proof, Address Proof, Business Plan', 'https://www.mudra.org.in/', '1800-180-1111', 'Bank Loan', FALSE, 0),
('Beti Bachao Beti Padhao', 'Women & Child', 'Ministry of Women and Child Development', 'Ensuring survival, protection, and education of the girl child.', 'Financial incentives for education of girl child.', 0, 0, 18, 'Female', 'All', '2027-12-31', 'All', TRUE, 'Public', 'Central Government', '2024-01-01', '2027-12-31', 'Till age 18', '1. Open Sukanya Samriddhi Account\n2. Register at local Anganwadi', 'Birth Certificate, Parents ID', 'https://wcd.nic.in/bbbp-schemes', '1800-123-4567', 'Bank Transfer', TRUE, 0),
('Ayushman Bharat', 'Health', 'Ministry of Health', 'Health coverage for poor and vulnerable families.', 'Health insurance cover of Rs. 5 lakhs per family per year.', 250000, 0, 100, 'All', 'All', '2026-12-31', 'All', TRUE, 'Public', 'Central Government', '2024-01-01', '2026-12-31', 'Annual', '1. Check eligibility online\n2. Visit empanelled hospital or CSC\n3. Get Ayushman Card', 'Aadhaar Card, Ration Card', 'https://pmjay.gov.in/', '14555', 'Cashless Treatment', TRUE, 0),
('Kisan Credit Card', 'Agriculture', 'Ministry of Agriculture', 'Timely credit support to farmers.', 'Short term credit limits for crops.', 0, 18, 75, 'All', 'All', '2026-12-31', 'All', TRUE, 'Public', 'Banks', '2024-01-01', '2026-12-31', '5 Years', '1. Download form from bank website\n2. Submit to local branch with land records', 'Aadhaar, Land Documents', 'https://agricoop.nic.in/', '1800-180-1551', 'Credit Card', TRUE, 0),
('Stand-Up India', 'Business', 'Ministry of Finance', 'Loans for SC/ST and women entrepreneurs.', 'Loans from 10 lakh to 1 crore for setting up greenfield enterprise.', 0, 18, 65, 'All', 'SC/ST', '2026-12-31', 'All', TRUE, 'Public', 'SIDBI', '2024-01-01', '2026-12-31', '7 Years', '1. Apply via portal or bank\n2. Submit detailed project report', 'ID, Caste Certificate (if applicable), Project Report', 'https://www.standupmitra.in/', '1800-11-0001', 'Bank Loan', FALSE, 0),
('Post Matric Scholarship for SC', 'Education', 'Ministry of Social Justice', 'Financial assistance to SC students studying at post matriculation stage.', 'Maintenance allowance, fee reimbursement.', 250000, 15, 30, 'All', 'SC', '2026-08-30', 'All', TRUE, 'Public', 'State Governments', '2026-06-01', '2026-08-30', 'Course Duration', '1. Register on NSP\n2. Fill state specific form\n3. Institute verification', 'Caste Certificate, Income Certificate, Marksheets', 'https://scholarships.gov.in/', '0120-6619540', 'DBT', TRUE, 0),
('Infosys Foundation STEM Grant', 'Education', 'Private Foundation', 'Support for women pursuing STEM degrees.', 'Rs. 100,000 per year for 4 years.', 500000, 17, 22, 'Female', 'All', '2026-06-15', 'All', TRUE, 'Private', 'Infosys Foundation', '2026-03-01', '2026-06-15', '4 Years', '1. Apply on foundation portal\n2. Submit essay\n3. Interview', 'Marksheets, College Admission Letter', 'https://www.infosys.com/infosys-foundation.html', '1800-4444', 'Bank Transfer', TRUE, 1000),
('Mahatma Gandhi NREGA', 'Employment', 'Ministry of Rural Development', 'Guaranteeing 100 days of wage employment.', 'Minimum wages for 100 days of unskilled manual work.', 0, 18, 100, 'All', 'All', '2026-12-31', 'All', TRUE, 'Public', 'Central Government', '2024-01-01', '2026-12-31', '100 days/year', '1. Apply for Job Card at Gram Panchayat\n2. Demand work', 'Aadhaar, Bank Account, Photo', 'https://nrega.nic.in/', '1800-11-1555', 'Bank Transfer', TRUE, 0),
('PM Ujjwala Yojana', 'Housing', 'Ministry of Petroleum', 'Providing LPG connections to BPL households.', 'Free LPG connection and first refill.', 100000, 18, 100, 'Female', 'All', '2026-12-31', 'All', TRUE, 'Public', 'Oil Marketing Companies', '2024-01-01', '2026-12-31', 'One-time', '1. Apply at nearest LPG distributor\n2. Submit KYC form', 'BPL Ration Card, Aadhaar, Bank Details', 'https://www.pmuy.gov.in/', '1906', 'Subsidized Cylinder', FALSE, 0),
('Atal Pension Yojana', 'Pension', 'Ministry of Finance', 'Pension scheme for unorganized sector workers.', 'Guaranteed minimum pension of Rs. 1000 to Rs. 5000 per month.', 0, 18, 40, 'All', 'All', '2026-12-31', 'All', TRUE, 'Public', 'PFRDA', '2024-01-01', '2026-12-31', 'Lifetime post 60', '1. Open savings account\n2. Fill APY registration form\n3. Setup auto-debit', 'Aadhaar, Savings Account', 'https://npscra.nsdl.co.in/scheme-details.php', '1800-110-069', 'Monthly Pension', FALSE, 0),
('State Merit Scholarship', 'Education', 'State Government', 'Scholarship for top rankers in state board exams.', 'Rs. 10,000 one time award.', 0, 15, 20, 'All', 'All', '2026-07-31', 'Maharashtra', TRUE, 'Public', 'State Education Board', '2026-05-01', '2026-07-31', 'One-time', '1. Apply through school/college\n2. Submit board marksheet', 'Marksheet, Domicile Certificate', 'https://mahadbtmahait.gov.in/', '022-22026933', 'DBT', FALSE, 5000),
('Indira Gandhi National Old Age Pension', 'Pension', 'Ministry of Rural Development', 'Pension for elderly citizens BPL.', 'Rs. 200 - 500 per month.', 50000, 60, 150, 'All', 'All', '2026-12-31', 'All', TRUE, 'Public', 'Central Government', '2024-01-01', '2026-12-31', 'Lifetime', '1. Apply at local panchayat/municipality', 'Age Proof, BPL Card', 'https://nsap.nic.in/', '1800-111-555', 'Bank Transfer', TRUE, 0);


-- Insert Applications
-- Ramesh (ID 3)
INSERT INTO applications (user_id, scheme_id, status, applied_at, reviewed_at, remarks) VALUES
(3, 4, 'Approved', '2026-04-10 10:00:00', '2026-04-12 14:30:00', 'Business plan looks solid. Approved.'),
(3, 2, 'Pending', '2026-04-28 09:15:00', NULL, NULL);

-- Priya (ID 4)
INSERT INTO applications (user_id, scheme_id, status, applied_at, reviewed_at, remarks) VALUES
(4, 3, 'Pending', '2026-04-25 11:20:00', NULL, NULL),
(4, 5, 'Approved', '2026-02-15 10:00:00', '2026-02-20 11:00:00', 'Documents verified.'),
(4, 10, 'Pending', '2026-04-30 08:45:00', NULL, NULL);

-- Amit (ID 5)
INSERT INTO applications (user_id, scheme_id, status, applied_at, reviewed_at, remarks) VALUES
(5, 1, 'Rejected', '2026-03-10 10:00:00', '2026-03-15 14:00:00', 'Income exceeds limit for this category.'),
(5, 8, 'Approved', '2026-04-05 09:30:00', '2026-04-10 16:20:00', 'Project approved for Stand-Up India.'),
(5, 9, 'Pending', '2026-04-29 14:15:00', NULL, NULL);

-- Sunita (ID 6)
INSERT INTO applications (user_id, scheme_id, status, applied_at, reviewed_at, remarks) VALUES
(6, 6, 'Approved', '2026-01-10 10:00:00', '2026-01-12 10:00:00', 'Auto-verified via BPL list.'),
(6, 12, 'Approved', '2026-02-20 10:00:00', '2026-02-25 10:00:00', 'Connection issued.'),
(6, 15, 'Pending', '2026-04-20 10:00:00', NULL, NULL);

-- Vikram (ID 7)
INSERT INTO applications (user_id, scheme_id, status, applied_at, reviewed_at, remarks) VALUES
(7, 2, 'Approved', '2026-03-01 10:00:00', '2026-03-05 10:00:00', 'Land records verified.'),
(7, 7, 'Pending', '2026-04-26 10:00:00', NULL, NULL);

-- Insert Activity Logs
INSERT INTO activity_log (admin_id, action_type, description, target_user_id, target_scheme_id, logged_at) VALUES
(1, 'Approved', 'Approved application for Mudra Yojana', 3, 4, '2026-04-12 14:30:00'),
(2, 'Approved', 'Approved application for Beti Bachao Beti Padhao', 4, 5, '2026-02-20 11:00:00'),
(1, 'Rejected', 'Rejected application for PMAY', 5, 1, '2026-03-15 14:00:00'),
(2, 'Approved', 'Approved application for Stand-Up India', 5, 8, '2026-04-10 16:20:00'),
(1, 'Added Scheme', 'Added new scheme: Infosys Foundation STEM Grant', NULL, 10, '2026-03-01 10:00:00');

-- Insert Notifications
INSERT INTO notifications (user_id, message, type, is_read, created_at) VALUES
(3, 'Your application for Mudra Yojana has been approved.', 'approval', TRUE, '2026-04-12 14:30:00'),
(5, 'Your application for PMAY was rejected. Check remarks for details.', 'rejection', FALSE, '2026-03-15 14:00:00'),
(4, 'Deadline approaching for Reliance Foundation Scholarship (15 days left).', 'deadline', FALSE, '2026-04-30 09:00:00');

-- Insert Scheme Views
INSERT INTO scheme_views (user_id, scheme_id, viewed_at) VALUES
(3, 4, '2026-04-09 10:00:00'),
(3, 2, '2026-04-28 09:00:00'),
(4, 3, '2026-04-25 11:00:00'),
(4, 10, '2026-04-30 08:30:00'),
(5, 8, '2026-04-04 10:00:00');

-- Done.
