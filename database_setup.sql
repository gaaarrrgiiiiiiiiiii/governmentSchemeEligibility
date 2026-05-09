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
('Indira Gandhi National Old Age Pension', 'Pension', 'Ministry of Rural Development', 'Pension for elderly citizens BPL.', 'Rs. 200 - 500 per month.', 50000, 60, 150, 'All', 'All', '2026-12-31', 'All', TRUE, 'Public', 'Central Government', '2024-01-01', '2026-12-31', 'Lifetime', '1. Apply at local panchayat/municipality', 'Age Proof, BPL Card', 'https://nsap.nic.in/', '1800-111-555', 'Bank Transfer', TRUE, 0),
('Startup India Seed Fund Scheme', 'Business', 'DPIIT', 'Financial assistance to startups for proof of concept, prototype development, product trials, market entry, and commercialization.', 'Up to Rs. 20 Lakhs as grant.', 0, 18, 65, 'All', 'All', '2026-12-31', 'All', TRUE, 'Public', 'Central Government', '2024-01-01', '2026-12-31', 'One-time', '1. Apply online via Startup India portal', 'DPIIT Recognition Certificate, Pitch Deck', 'https://seedfund.startupindia.gov.in/', '1800-115-565', 'Bank Transfer', FALSE, 0),
('Digital India Internship Scheme', 'Education', 'MeitY', 'Internship program for students to learn about e-Governance.', 'Stipend of Rs. 10,000 per month.', 0, 18, 25, 'All', 'All', '2026-06-30', 'All', TRUE, 'Public', 'Central Government', '2026-03-01', '2026-06-30', '2 Months', '1. Register on MeitY portal', 'Marksheets, College ID', 'https://meity.gov.in/', '011-24301756', 'DBT', FALSE, 500),
('PM SVANidhi', 'Business', 'Ministry of Housing and Urban Affairs', 'Micro-credit facility for street vendors.', 'Working capital loan up to Rs. 10,000.', 0, 18, 65, 'All', 'All', '2026-12-31', 'All', TRUE, 'Public', 'Central Government', '2024-01-01', '2026-12-31', '1 Year', '1. Approach bank or apply online', 'Aadhaar, Vending Certificate', 'https://pmsvanidhi.mohua.gov.in/', '1800-11-1969', 'Bank Loan', FALSE, 0),
('National Family Benefit Scheme', 'Social Welfare', 'Ministry of Rural Development', 'Financial assistance to BPL families in case of death of primary breadwinner.', 'One time assistance of Rs. 20,000.', 100000, 18, 59, 'All', 'All', '2026-12-31', 'All', TRUE, 'Public', 'Central Government', '2024-01-01', '2026-12-31', 'One-time', '1. Apply at local administration', 'Death Certificate, BPL Card, Age Proof', 'https://nsap.nic.in/', '1800-111-555', 'DBT', FALSE, 0),
('Deen Dayal Upadhyaya Grameen Kaushalya Yojana', 'Employment', 'Ministry of Rural Development', 'Placement linked skill development program for rural poor youth.', 'Free training and placement assistance.', 100000, 15, 35, 'All', 'All', '2026-12-31', 'All', TRUE, 'Public', 'Central Government', '2024-01-01', '2026-12-31', '3-12 Months', '1. Register at local training center', 'Aadhaar, Education Certificates, BPL proof', 'http://ddugky.gov.in/', '1800-11-2222', 'Free Services', FALSE, 0),
('Udaan Scheme', 'Education', 'CBSE', 'To address the low enrolment of girl students in prestigious engineering institutions.', 'Free online resources and mentorship.', 0, 15, 18, 'Female', 'All', '2026-07-31', 'All', TRUE, 'Public', 'CBSE', '2026-04-01', '2026-07-31', '2 Years', '1. Apply online via CBSE portal', 'Class X mark sheet, Income certificate', 'https://cbseacademic.nic.in/', '1800-11-8002', 'Mentorship', FALSE, 1000),
('PM Fasal Bima Yojana', 'Agriculture', 'Ministry of Agriculture', 'Crop insurance scheme to mitigate risks in farming.', 'Insurance cover for crop failure.', 0, 18, 80, 'All', 'All', '2026-07-31', 'All', TRUE, 'Public', 'Central Government', '2026-05-01', '2026-07-31', 'Seasonal', '1. Apply via bank or online portal', 'Land records, Sowing certificate', 'https://pmfby.gov.in/', '14447', 'Insurance Claim', TRUE, 0),
('Pradhan Mantri Vaya Vandana Yojana', 'Pension', 'Ministry of Finance', 'Pension scheme exclusively for senior citizens aged 60 years and above.', 'Assured return of 7.4% p.a. for 10 years.', 0, 60, 150, 'All', 'All', '2026-12-31', 'All', TRUE, 'Public', 'LIC', '2024-01-01', '2026-12-31', '10 Years', '1. Apply via LIC office or online', 'Age Proof, PAN Card, Bank Details', 'https://licindia.in/', '1800-227-717', 'Monthly Pension', FALSE, 0),
('Swarna Jayanti Shahari Rozgar Yojana', 'Employment', 'Ministry of Housing and Urban Affairs', 'Gainful employment to the urban unemployed or underemployed poor.', 'Skill training, bank loans for micro enterprises.', 150000, 18, 50, 'All', 'All', '2026-12-31', 'All', TRUE, 'Public', 'Central Government', '2024-01-01', '2026-12-31', 'Varies', '1. Apply at urban local body', 'BPL Card, Age Proof, Residence Proof', 'https://mohua.gov.in/', '1800-11-2233', 'Bank Transfer / Services', FALSE, 0),
('Kishore Vaigyanik Protsahan Yojana', 'Education', 'DST', 'Fellowship program in basic sciences to encourage research careers.', 'Monthly stipend and annual contingency grant.', 0, 16, 22, 'All', 'All', '2026-09-30', 'All', TRUE, 'Public', 'IISc', '2026-07-01', '2026-09-30', 'Up to Pre-PhD', '1. Apply online via KVPY portal\n2. Clear aptitude test and interview', 'Marksheets, Caste certificate if applicable', 'http://kvpy.iisc.ernet.in/', '080-22932975', 'DBT', TRUE, 0),
('Sukanya Samriddhi Yojana', 'Financial Inclusion', 'Ministry of Finance', 'Small deposit scheme for the girl child.', 'High interest rate, tax benefits.', 0, 0, 10, 'Female', 'All', '2026-12-31', 'All', TRUE, 'Public', 'Post Office/Banks', '2024-01-01', '2026-12-31', '21 Years', '1. Open account at Post Office or Bank', 'Birth certificate of girl child, Parents ID', 'https://www.indiapost.gov.in/', '1800-266-6868', 'Bank Deposit', TRUE, 0),
('National Means Cum Merit Scholarship', 'Education', 'Ministry of Education', 'Award scholarships to meritorious students of economically weaker sections.', 'Rs. 12,000 per annum from class IX to XII.', 350000, 13, 16, 'All', 'All', '2026-10-31', 'All', TRUE, 'Public', 'Central Government', '2026-08-01', '2026-10-31', '4 Years', '1. Register on NSP\n2. Clear MAT and SAT tests', 'Income Certificate, Previous Class Marksheet', 'https://scholarships.gov.in/', '0120-6619540', 'DBT', TRUE, 0),
('Prime Minister Employment Generation Programme', 'Business', 'MSME', 'Credit-linked subsidy program aimed at generating self-employment.', 'Subsidy up to 35% on project cost.', 0, 18, 65, 'All', 'All', '2026-12-31', 'All', TRUE, 'Public', 'KVIC', '2024-01-01', '2026-12-31', 'Term Loan', '1. Apply online via KVIC portal\n2. Submit project report to bank', 'Aadhaar, Project Report, EDP Certificate', 'https://www.kviconline.gov.in/pmegpeportal/', '1800-3000-0034', 'Bank Subsidy', FALSE, 0),
('FAME India Scheme', 'Environment', 'Ministry of Heavy Industries', 'Faster Adoption and Manufacturing of (Hybrid &) Electric Vehicles.', 'Subsidies on purchase of electric vehicles.', 0, 18, 100, 'All', 'All', '2026-03-31', 'All', TRUE, 'Public', 'Central Government', '2024-01-01', '2026-03-31', 'One-time', '1. Purchase from registered EV dealer', 'Aadhaar, Vehicle Registration Details', 'https://fame2.heavyindustry.gov.in/', '1800-11-2233', 'Point of Sale Subsidy', FALSE, 0),
('Jal Jeevan Mission', 'Infrastructure', 'Ministry of Jal Shakti', 'Har Ghar Jal - to provide safe drinking water through individual household tap connections.', 'Free water connection.', 0, 18, 100, 'All', 'All', '2026-12-31', 'All', TRUE, 'Public', 'Central Government', '2024-01-01', '2026-12-31', 'One-time', '1. Apply via local Panchayat', 'Aadhaar, Address Proof', 'https://jaljeevanmission.gov.in/', '1800-11-0011', 'Service delivery', FALSE, 0),
('PM Matsya Sampada Yojana', 'Agriculture', 'Ministry of Fisheries', 'To bring about Blue Revolution through sustainable development of fisheries sector.', 'Financial assistance for fish farming, boats, nets.', 0, 18, 70, 'All', 'All', '2026-12-31', 'All', TRUE, 'Public', 'Central Government', '2024-01-01', '2026-12-31', 'Project specific', '1. Apply via state fisheries department', 'Aadhaar, Land/Pond details, Project report', 'https://pmmsy.dof.gov.in/', '1800-425-1660', 'DBT', FALSE, 0),
('Rashtriya Swasthya Bima Yojana', 'Health', 'Ministry of Health', 'Health insurance for BPL families.', 'Cashless health insurance cover up to Rs. 30,000.', 100000, 0, 100, 'All', 'All', '2026-12-31', 'All', TRUE, 'Public', 'Central Government', '2024-01-01', '2026-12-31', 'Annual', '1. Enrollment during campaign at village level', 'BPL Card, Photographs', 'http://www.rsby.gov.in/', '1800-11-0000', 'Cashless Treatment', TRUE, 0),
('Pradhan Mantri Kaushal Vikas Yojana', 'Education', 'Ministry of Skill Development', 'Enable Indian youth to take up industry-relevant skill training.', 'Free skill training and certification.', 0, 15, 45, 'All', 'All', '2026-12-31', 'All', TRUE, 'Public', 'NSDC', '2024-01-01', '2026-12-31', 'Short Term', '1. Register at PMKVY Training Centre', 'Aadhaar, Bank Account, Academic records', 'https://www.pmkvyofficial.org/', '088000-55555', 'Free Training', FALSE, 0),
('National Social Assistance Programme', 'Social Welfare', 'Ministry of Rural Development', 'Financial assistance to elderly, widows, and persons with disabilities.', 'Monthly pension.', 50000, 18, 150, 'All', 'All', '2026-12-31', 'All', TRUE, 'Public', 'Central Government', '2024-01-01', '2026-12-31', 'Lifetime', '1. Apply via local Panchayat/Municipality', 'BPL Card, Age Proof, Disability cert. if any', 'https://nsap.nic.in/', '1800-11-1555', 'DBT', TRUE, 0),
('Deen Dayal Antyodaya Yojana', 'Livelihood', 'Ministry of Housing and Urban Affairs', 'Uplifting urban poor by enhancing sustainable livelihood opportunities.', 'Skill training, credit subsidy.', 150000, 18, 60, 'All', 'All', '2026-12-31', 'All', TRUE, 'Public', 'Central Government', '2024-01-01', '2026-12-31', 'Varies', '1. Register with Urban Local Body', 'BPL Card, Aadhaar', 'https://nulm.gov.in/', '1800-11-2244', 'Bank Transfer / Services', FALSE, 0),
('Biju Swasthya Kalyan Yojana', 'Health', 'State Government', 'Universal health coverage with special focus on BPL families.', 'Health cover up to Rs. 5 lakhs per family (Rs. 10 lakhs for women).', 0, 0, 100, 'All', 'All', '2026-12-31', 'Odisha', TRUE, 'Public', 'State Government', '2024-01-01', '2026-12-31', 'Annual', '1. Produce BSKY smart card or food security card at hospital', 'BSKY Card / Food Security Card', 'https://bsky.odisha.gov.in/', '104', 'Cashless Treatment', TRUE, 0),
('Kanyashree Prakalpa', 'Education', 'State Government', 'Improve the life and status of girls by helping them pursue higher studies.', 'Annual scholarship and one-time grant.', 120000, 13, 19, 'Female', 'All', '2026-12-31', 'West Bengal', TRUE, 'Public', 'State Government', '2024-01-01', '2026-12-31', 'Till Age 19', '1. Apply through school/college', 'Birth Certificate, Unmarried Declaration', 'https://www.wbkanyashree.gov.in/', '1800-121-3222', 'DBT', TRUE, 0),
('Amma Vodi Scheme', 'Education', 'State Government', 'Financial assistance to mothers for sending their children to school.', 'Rs. 15,000 per annum per mother.', 0, 20, 60, 'Female', 'All', '2026-12-31', 'Andhra Pradesh', TRUE, 'Public', 'State Government', '2024-01-01', '2026-12-31', 'Annual', '1. Apply through school', 'Aadhaar, White Ration Card, Bank Account', 'http://jaganannaammavodi.ap.gov.in/', '1902', 'DBT', TRUE, 0),
('Rythu Bandhu Scheme', 'Agriculture', 'State Government', 'Investment support scheme for farmers.', 'Rs. 5000 per acre per season.', 0, 18, 100, 'All', 'All', '2026-12-31', 'Telangana', TRUE, 'Public', 'State Government', '2024-01-01', '2026-12-31', 'Bi-annual', '1. Details automatically collected by agriculture department', 'Pattadar Passbook, Aadhaar', 'http://rythubandhu.telangana.gov.in/', '1800-425-2222', 'DBT', TRUE, 0);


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
