# TinyHouses Test Scenarios

## Test Environment
- **Browser**: Firefox 139.0
- **Operating System**: Windows 11
- **Environment**: Development environment with a test database
- **Test Data**: Test users and mock payment data
- **Test Date**: 06/06/2025

## 1. User Management Tests
### 1.1 User Registration

| Test ID | Test Name | Test Steps | Expected Result | Actual Result | Status |
|---------|-----------|------------|-----------------|---------------|--------|
| T001 | Valid User Registration | 1. Open registration form<br>2. Enter valid details<br>3. Click register | User is successfully registered | User successfully registered | Pass |
| T002 | Invalid Email Registration | 1. Open registration form<br>2. Enter invalid email<br>3. Click register | Error: "Invalid email format" | Error: "Please enter an email address" | Pass |

### 1.2 User Login

| Test ID | Test Name | Test Steps | Expected Result | Actual Result | Status |
|---------|-----------|------------|-----------------|---------------|--------|
| T003 | Successful Login | 1. Open login form<br>2. Enter correct credentials<br>3. Click login | User logs in successfully | User logged in successfully | Pass |
| T004 | Wrong Password Login | 1. Open login form<br>2. Enter wrong password<br>3. Click login | Error: "Incorrect email or password" | Error: "Incorrect email or password" | Pass |
| T013 | SQL Injection Login Attempt | 1. Open login form<br>2. Enter valid email<br>3. Enter SQL injection in password<br>4. Click login | System blocks injection; Error: "Incorrect email or password" | Error: "Incorrect email or password" | Pass |

## 2. House Listing Tests
### 2.1 Listing Creation

| Test ID | Test Name | Test Steps | Expected Result | Actual Result | Status |
|---------|-----------|------------|-----------------|---------------|--------|
| T005 | Add New Listing | 1. Open listing form<br>2. Fill all fields<br>3. Click save | Listing is successfully added | Listing successfully added | Pass |
| T006 | Add Listing with Missing Info | 1. Open listing form<br>2. Leave price field empty<br>3. Click save | Error: "All required fields must be filled" | Error: "All required fields must be filled" | Pass |

### 2.2 Listing Search

| Test ID | Test Name | Test Steps | Expected Result | Actual Result | Status |
|---------|-----------|------------|-----------------|---------------|--------|
| T007 | Search by Price Range | 1. Open search form<br>2. Enter price range<br>3. Click search | Listings within price range are displayed | Matching listings displayed | Pass |
| T008 | Search by Location | 1. Open search form<br>2. Enter location<br>3. Click search | Listings in selected location are displayed | Matching listings displayed | Pass |

## 3. Reservation Tests
### 3.1 Reservation Creation

| Test ID | Test Name | Test Steps | Expected Result | Actual Result | Status |
|---------|-----------|------------|-----------------|---------------|--------|
| T009 | Successful Reservation | 1. Open listing details<br>2. Select dates<br>3. Book reservation | Reservation is successfully created | Reservation successfully created | Pass |
| T010 | Reservation for Booked Dates | 1. Open listing details<br>2. Select booked dates<br>3. Book reservation | Error: "Selected dates are unavailable" | Error: "Selected dates are unavailable" | Pass |

## 4. Payment Tests
### 4.1 Payment Processing

| Test ID | Test Name | Test Steps | Expected Result | Actual Result | Status |
|---------|-----------|------------|-----------------|---------------|--------|
| T011 | Successful Payment | 1. Open payment form<br>2. Enter card details<br>3. Submit payment | Payment is successfully completed | Payment successfully completed | Pass |
| T012 | Invalid Card Payment | 1. Open payment form<br>2. Enter invalid card details<br>3. Submit payment | Error: "Invalid card details" | Error: "Invalid card details" | Pass |

## Test Results Summary
- **Total Tests**: 13
- **Passed Tests**: 13
- **Failed Tests**: 0
- **Success Rate**: 100%

## Notes
- **Test Date**: 06/06/2025
- **Tested By**: [Yavuz Selim Yılmaz](https://github.com/yavuz-yilmaz)
- **Approved By**: [Metehan Kızılcık](https://github.com/mo-tunn)
- **Additional Note**: SQL injection tests confirmed basic security measures. Comprehensive security testing is recommended.
