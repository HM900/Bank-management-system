CREATE DATABASE Banksystem;

CREATE TABLE logins (
  usersid INT NOT NULL PRIMARY KEY,
  roleemployee VARCHAR(100),
  userpassword VARCHAR(10)
);
 drop table logins

INSERT INTO logins (usersid, roleemployee, userpassword) VALUES (1, 'Admin', '123a'), (2, 'User', '123b');

select * from logins
 
 CREATE TABLE customer (
  ID INT NOT NULL PRIMARY KEY,
  name VARCHAR(50),
  phone INT,
  address_ VARCHAR(50),
  gender VARCHAR(50),
  dob DATE,
  iden  INT,
  occ VARCHAR(50),
  acc_number int,
  Datee DATE,
  balance int
  );
  select * from customer
  drop table customer
 
-- CREATE TABLE bus_acc (
--  ID INT NOT NULL PRIMARY KEY,
--  name VARCHAR(50),
--  comp_name VARCHAR(50),
--  acc_number INT,
--  phone INT,
--  address_ VARCHAR(50),
--  iden INT,
--  balance money,
--  income money,
--  Datee DATE
--);
-- select * from bus_acc
--drop table bus_acc
 CREATE TABLE bus_acc (
  ID INT NOT NULL PRIMARY KEY,
  name VARCHAR(50),
  comp_name VARCHAR(50),
  acc_number INT,
  phone INT,
  address_ VARCHAR(50),
  iden INT,
  balance INT,
  income INT,
  Datee DATE
);
select * from bus_acc;

--ALTER TABLE bus_acc
--ALTER COLUMN income INT;


CREATE TABLE general (
  ID_gen INT NOT NULL PRIMARY KEY,
  customer_acc_number INT,
  customer_balance INT,
  bus_acc_acc_number INT,
  bus_acc_balance INT,
  FOREIGN KEY (customer_acc_number) REFERENCES customer(ID),
  FOREIGN KEY (bus_acc_acc_number) REFERENCES bus_acc(ID)
);


CREATE TABLE loan_table (
  loan_id INT PRIMARY KEY,
  acc_number INT,
  ID INT,
  name VARCHAR(50),
  comp_name VARCHAR(50),
  phone INT,
  address_ VARCHAR(50),
  iden INT,
  income money,
  Datee DATE,
  amount money,
  advance money,
  years INT,
  total_required money,
  monthly_required money,
  yearly_required money,
  advance_percentage float,
  interest money,
  FOREIGN KEY (ID) REFERENCES bus_acc(ID)
);

drop table loan_table
select * from loan_table;

-- To find foreign_keys name
SELECT 
    name
FROM 
    sys.foreign_keys
WHERE 
    referenced_object_id = OBJECT_ID('loan_table');






	--  To Find and drop the foreign key constraints programmatically
DECLARE @sql NVARCHAR(MAX) = ''

SELECT @sql += 'ALTER TABLE ' + OBJECT_NAME(parent_object_id) + ' DROP CONSTRAINT ' + name + ';'
FROM sys.foreign_keys
WHERE referenced_object_id = OBJECT_ID('loan_table');

-- Execute the dynamically generated SQL statements
EXEC sp_executesql @sql;

-- Drop the table
DROP TABLE loan_table;







--select * from loan_table
---- Add the loan_id column to bus_acc table
--ALTER TABLE bus_acc
--ADD loan_id INT;

---- Add the foreign key constraint to the loan_id column
--ALTER TABLE bus_acc
--ADD CONSTRAINT FK_loan FOREIGN KEY (loan_id) REFERENCES loan_table(loan_id);

CREATE TABLE Staff (
  staffID INT PRIMARY KEY,
  name VARCHAR(20) NOT NULL,
  phone int NOT NULL,
  address_ VARCHAR(20) NOT NULL,
  posititon VARCHAR(20) NOT NULL,
  status_ VARCHAR(20) NOT NULl,
  hiring_date date
);

select * from Staff
INSERT INTO Staff (staffID, name, phone, address_, posititon, status_, hiring_date)
VALUES 
(1, 'Saleh Nasser', 06198904 , 'Waaberi', 'Accountant', 'Active', '2022-01-01'),
(2, 'Mohamed Abdi', 065654, 'wadajir', 'Customer Service', 'Active', '2022-05-01');


 CREATE TABLE salary (
  salaryID INT PRIMARY KEY,
  staffID INT,
  name VARCHAR(20) NOT NULL,
  posititon VARCHAR(20) NOT NULL,
  months VARCHAR(7),
  amount float NOT NULL
  FOREIGN KEY (staffID) REFERENCES Staff(staffID)
  );

  select * from salary




  CREATE TABLE transection (
  tID INT PRIMARY KEY ,
  tname varchar(80) NOT NULL,
  tdate date NOT NULL,
  tamount int NOT NULL,
  taccnumber int NOT NULL,
 );
 drop table transection;

 CREATE TABLE transfertbl (
  tfID INT PRIMARY KEY NOT NULL IDentity,
  tfsrc int NOT NULL,
  tfdest int NOT NULL,
  tfamount int NOT NULL,
  tfdate date NOT NULL,
 );
 drop table transfertbl;

 select * from transfertbl;








 -- check balance from both cus and buss
 DECLARE @account_number_customer INT = 10000;
DECLARE @account_number_bus_acc INT = 7000;

-- Query for customer table
SELECT 'customer' AS account_type, balance
FROM customer
WHERE acc_number = @account_number_customer

UNION

-- Query for bus_acc table
SELECT 'bus_acc' AS account_type, balance
FROM bus_acc
WHERE acc_number = @account_number_bus_acc;









