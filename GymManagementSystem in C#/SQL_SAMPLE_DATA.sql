-- Sample SQL Queries for Testing Dashboard Charts
-- استعلامات SQL نموذجية لاختبار لوحة الرسوم البيانية

-- ===================================
-- Insert Sample Members Data
-- إدخال بيانات الأعضاء النموذجية
-- ===================================

-- Male Members - الأعضاء الذكور
INSERT INTO members (f_name, l_name, gender, dob, mobile, email, jod, time, address, mem_time) 
VALUES 
('Ahmed', 'Ali', 'Male', '15/05/1990', '0501234567', 'ahmed@email.com', '01/01/2024', '6-8 AM', 'Riyadh', '1 Month'),
('Mohammed', 'Hassan', 'Male', '20/08/1992', '0509876543', 'mohammed@email.com', '15/01/2024', '8-10 AM', 'Jeddah', '3 Month'),
('Khalid', 'Salem', 'Male', '10/12/1988', '0505555555', 'khalid@email.com', '01/02/2024', '6-8 AM', 'Dammam', '6 Month'),
('Omar', 'Abdullah', 'Male', '25/03/1995', '0502222222', 'omar@email.com', '10/02/2024', '18-20 PM', 'Riyadh', '12 Month'),
('Youssef', 'Ibrahim', 'Male', '30/07/1991', '0503333333', 'youssef@email.com', '01/03/2024', '8-10 AM', 'Mecca', '1 Month');

-- Female Members - الأعضاء الإناث
INSERT INTO members (f_name, l_name, gender, dob, mobile, email, jod, time, address, mem_time) 
VALUES 
('Fatima', 'Ahmed', 'Female', '12/04/1993', '0504444444', 'fatima@email.com', '15/03/2024', '10-12 PM', 'Riyadh', '3 Month'),
('Aisha', 'Mohammed', 'Female', '18/09/1994', '0506666666', 'aisha@email.com', '01/04/2024', '10-12 PM', 'Jeddah', '6 Month'),
('Maryam', 'Khalid', 'Female', '22/11/1990', '0507777777', 'maryam@email.com', '10/04/2024', '16-18 PM', 'Dammam', '12 Month'),
('Nora', 'Ali', 'Female', '05/06/1992', '0508888888', 'nora@email.com', '01/05/2024', '8-10 AM', 'Riyadh', '1 Month'),
('Sara', 'Hassan', 'Female', '14/02/1991', '0509999999', 'sara@email.com', '15/05/2024', '10-12 PM', 'Mecca', '3 Month');

-- ===================================
-- Insert Sample Equipment Data
-- إدخال بيانات المعدات النموذجية
-- ===================================

INSERT INTO equipment (name, description, used, cost) 
VALUES 
('Treadmill Pro X1', 'Professional treadmill with digital display', 'Cardio Area', '15000'),
('Bench Press Station', 'Heavy duty bench press with safety bars', 'Weight Training', '8000'),
('Rowing Machine Elite', 'Full body workout rowing machine', 'Cardio Area', '12000'),
('Leg Press Machine', 'Commercial leg press 45 degree', 'Weight Training', '18000'),
('Elliptical Trainer', 'Cross trainer with heart rate monitor', 'Cardio Area', '10000'),
('Cable Crossover Machine', 'Dual adjustable pulley system', 'Weight Training', '20000'),
('Smith Machine', 'Guided barbell smith machine', 'Weight Training', '16000'),
('Dumbbells Set', 'Complete set 5kg to 50kg', 'Free Weights', '5000'),
('Exercise Bike', 'Stationary bike with LCD screen', 'Cardio Area', '7000'),
('Lat Pulldown Machine', 'Wide grip lat pulldown station', 'Weight Training', '9000'),
('Yoga Mats (20 pcs)', 'Professional yoga mats bundle', 'Group Classes', '2000'),
('Kettlebell Set', 'Set of kettlebells 8kg to 32kg', 'Free Weights', '3500');

-- ===================================
-- Insert Sample Staff Data
-- إدخال بيانات الموظفين النموذجية
-- ===================================

INSERT INTO staff (f_name, l_name, gender, dob, mobile, email, jod, state, city) 
VALUES 
('Sami', 'Ahmed', 'Male', '15/03/1985', '0511111111', 'sami@gym.com', '01/01/2023', 'Active', 'Riyadh'),
('Layla', 'Mohammed', 'Female', '20/06/1988', '0522222222', 'layla@gym.com', '15/01/2023', 'Active', 'Jeddah'),
('Tariq', 'Abdullah', 'Male', '10/09/1986', '0533333333', 'tariq@gym.com', '01/02/2023', 'Active', 'Dammam');

-- ===================================
-- Useful Queries for Dashboard Testing
-- استعلامات مفيدة لاختبار لوحة التحكم
-- ===================================

-- 1. Count members by gender
-- عد الأعضاء حسب الجنس
SELECT gender, COUNT(*) as count 
FROM members 
GROUP BY gender;

-- 2. Count members by membership type
-- عد الأعضاء حسب نوع العضوية
SELECT mem_time, COUNT(*) as count 
FROM members 
GROUP BY mem_time;

-- 3. Members joined per month
-- الأعضاء المنضمون شهريًا
SELECT 
    SUBSTRING(jod, 4, 2) as month,
    COUNT(*) as count 
FROM members 
WHERE jod IS NOT NULL AND jod != ''
GROUP BY SUBSTRING(jod, 4, 2)
ORDER BY SUBSTRING(jod, 4, 2);

-- 4. Top 10 expensive equipment
-- أعلى 10 معدات من حيث التكلفة
SELECT TOP 10 
    name, 
    CAST(cost as float) as cost 
FROM equipment 
ORDER BY CAST(cost as float) DESC;

-- 5. Total members count
-- إجمالي عدد الأعضاء
SELECT COUNT(*) as total_members FROM members;

-- 6. Total equipment cost
-- إجمالي تكلفة المعدات
SELECT SUM(CAST(cost as float)) as total_cost FROM equipment;

-- 7. Active staff count
-- عدد الموظفين النشطين
SELECT COUNT(*) as active_staff 
FROM staff 
WHERE state = 'Active';

-- 8. Members by time slot
-- الأعضاء حسب الفترة الزمنية
SELECT time, COUNT(*) as count 
FROM members 
GROUP BY time
ORDER BY count DESC;

-- ===================================
-- Clear Data (Use with caution!)
-- مسح البيانات (استخدم بحذر!)
-- ===================================

-- DELETE FROM members;
-- DELETE FROM equipment;
-- DELETE FROM staff;

-- ===================================
-- View All Data
-- عرض جميع البيانات
-- ===================================

SELECT * FROM members;
SELECT * FROM equipment;
SELECT * FROM staff;
