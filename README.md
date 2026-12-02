# LoginSecurityMonitoringV2


## 1. Overview 

LoginSecurityMonitoringV2 is a C# console application developed using .NET Framework 4.7.2. The system loads login-attempt records from a JSON file, validates the data, and analyses the records to detect suspicious login activity. 

  
This project implements **Scenario 2: Login Security Monitoring**. This scenario was selected because it demonstrates a practical security-monitoring system that can detect repeated failed logins, suspicious successful logins, and excessive login activity from the same IP address. 


The system is intended for administrators or users who need to review login activity and receive basic security alerts. 


## 2. Features 

- Automatically loads `Login.json` when the application starts. 

- Validates usernames, IPv4 addresses, timestamps, and login statuses. 

- Skips invalid records and stores warnings. 

- Searches login attempts by username. 

- Searches login attempts by IP address. 

- Uses case-insensitive username searching. 

- Sorts attempts by date. 

- Sorts attempts by username. 

- Sorts attempts by the number of failed attempts. 

- Adds new login attempts through the console. 

- Saves new login attempts to `Login.json`. 

- Analyses login data using built-in security rules. 

- Allows custom security rules to be added at runtime. 

- Allows active rules to be viewed. 

- Allows custom rules to be deleted. 

- Prevents built-in rules from being deleted. 

- Displays security alerts in the console. 

- Saves security alerts to `security_log.txt`. 

- Displays all valid login attempts. 

- Handles invalid input, missing files, invalid records, and file errors. 

  

## 3. Requirements 

  

- Visual Studio 2026. 

- .NET Framework 4.7.2 Developer Pack. 

- MSTest for unit testing. 

- NuGet package restore. 

  

## 4. How to Run 

  

1. Clone the repository: 

  
2. Open the cloned repository folder. 

  

3. Open the solution file: 

  

   ```text 

   LoginSecurityMonitoringV2.slnx 

   ``` 

  

4. Restore the NuGet packages. 

  

5. Set the console project `sc-analys-2007` as the startup project if necessary. 

  

6. Build the solution. 

  

7. Select **Start**. 

  

8. Enter the number of the required operation in the console menu. 

  

The project file copies `Login.json` to the output directory using `PreserveNewest`. 


  
The security log is created beside the executable: 

  

```text 

bin\Debug\security_log.txt 

``` 

  

For a Release run, the files are normally located at: 

  

```text 

bin\Release\Login.json 

bin\Release\security_log.txt 

``` 

  

## 5. How to Use 

  

The current menu contains the following options: 

  

### 1. Analyze Data 

  

Runs all active security rules against the login attempts currently loaded in memory. Detected alerts are displayed in the console and written to `security_log.txt`. 

  

### 2. Load Login Data 

  

Loads `Login.json` again and replaces the current in-memory list with the valid records found in the file. 

  

### 3. Search Attempts 

  

Searches login attempts by username or IP address. 

  

### 4. Sort Attempts 

  

Sorts attempts by date, username, or the number of failed attempts. 

  

### 5. Add New Attempt 

  

Allows the user to enter a username, IP address, and login status, then saves the new attempt to `Login.json`. 

  

### 6. Add Custom Rule 

  

Allows the user to add, view, or delete custom security rules. 

  

### 7. View the Security Report 

  

Displays loading warnings and evaluates all active security rules. Alerts are displayed in the console and appended to `security_log.txt`. 

  

### 8. View All Attempts 

  

Displays all valid login attempts currently stored in memory. 

  

### 9. Exit 

  

Closes the application. 

  

## 6. Project Structure 

  

| File or Class | Responsibility | 

|---|---| 

| `Program.cs` | Entry point of the application. Creates the file paths, creates the `Menu` object, and starts the program. | 

| `Menu.cs` | Handles the console menu and coordinates all user operations. | 

| `LoginAttempt.cs` | Represents one login attempt with username, timestamp, IP address, and success status. | 

| `FileHandler.cs` | Loads and validates JSON data, saves login attempts, and writes messages to the security log. | 

| `Validator.cs` | Validates IPv4 addresses. | 

| `SearchService.cs` | Searches login attempts by username or IP address. | 

| `SortService.cs` | Sorts login attempts using selection sort. | 

| `iSecurityRule.cs` | Defines the common contract for all security rules. | 

| `SecurityRuleBase.cs` | Abstract base class containing shared rule properties and evaluation logic. | 

| `RepeatedFailedAttemptsRule.cs` | Detects users with three or more failed attempts. | 

| `SuccessAfterFailuresRule.cs` | Detects a successful login after consecutive failed attempts. | 

| `HighAttemptsFromIpRule.cs` | Detects IP addresses with more than ten login attempts. | 

| `CustomThresholdRule.cs` | Detects when failed attempts exceed a custom threshold. | 

| `SecurityAnalyzer.cs` | Stores, manages, and executes all security rules. | 

| `Login.json` | Stores login-attempt records in JSON format. | 

| `App.config` | Specifies the .NET Framework 4.7.2 runtime. | 

| `FileHandlerTest.cs` | Tests JSON loading and saving operations. | 

| `RepeatedFailedAttemptsRuleTest.cs` | Tests repeated failed-login detection. | 

| `SuccessAfterFailuresRuleTest.cs` | Tests success after consecutive failures. | 

| `HighAttemptsFromIpRuleTest.cs` | Tests excessive attempts from the same IP address. | 

| `CustomThresholdRuleTest.cs` | Tests the custom failed-attempt threshold. | 

  

## 7. Design Choices 

  

### Object-Oriented Programming 

  

#### Inheritance 

  

The following classes inherit from `SecurityRuleBase`: 

  

- `RepeatedFailedAttemptsRule` 

- `SuccessAfterFailuresRule` 

- `HighAttemptsFromIpRule` 

- `CustomThresholdRule` 

  

`SecurityRuleBase` contains common properties such as `Name` and `Description`, as well as common evaluation logic. This avoids repeating the same code in every security rule. 

  

#### Interface 

  

`ISecurityRule` defines the common contract for all rules: 

  

```csharp 

string Name { get; } 

string Description { get; } 

List<string> Evaluate(List<LoginAttempt> attempts); 

``` 

  

`SecurityAnalyzer` can therefore work with any security rule without depending on its implementation details. 

  

#### Polymorphism 

  

`SecurityAnalyzer` stores the rules using: 

  

```csharp 

List<ISecurityRule> 

``` 

  

When it calls: 

  

```csharp 

rule.Evaluate(attempts); 

``` 

  

the correct implementation is executed according to the real type of the rule object. 

  

This allows built-in and custom rules to be evaluated through the same method call. 

  

#### Encapsulation 

  

Each class hides its internal implementation: 

  

- `FileHandler` hides file operations. 

- `SearchService` hides searching logic. 

- `SortService` hides sorting logic. 

- Each security rule hides its detection algorithm. 

- `Menu` controls access to the application operations. 

  

#### Why `Program.cs` Is Small 

  

`Program.cs` only creates the file paths, creates the `Menu` object, and starts the application. 

  

The remaining logic is separated into specialised classes. This follows the Single Responsibility Principle and makes the code easier to test and maintain. 

  

### Design Patterns 

  

#### Template Method Pattern 

  

`SecurityRuleBase` follows the Template Method pattern. 

  

The `Evaluate` method defines the common process: 

  

1. Check whether login attempts exist. 

2. Call the rule-specific `Detect` method. 

3. Format the generated alerts with the rule name. 

  

Each child rule implements its own `Detect` method. 

  

#### Strategy Pattern 

  

The security rules work as interchangeable strategies. 

  

`ISecurityRule` defines the common interface, while each security rule provides a different detection strategy. `SecurityAnalyzer` can execute all rules through the same interface. 

  

This makes it possible to add new rule types without changing the main analysis process. 

  

### Data Structures 

  

The project uses the following data structures: 

  

- `List<LoginAttempt>` to store all login attempts. 

- `List<ISecurityRule>` to store active security rules. 

- `List<string>` to store warnings and alerts. 

- `Dictionary<string, int>` to count failed attempts by username. 

- `Dictionary<string, int>` to count attempts by IP address. 

- `Dictionary<string, object>` to temporarily represent raw JSON records. 

  

### Algorithms 

  

#### Searching 

  

The project uses linear search for usernames and IP addresses. 

  

Time complexity: 

  

```text 

O(n) 

``` 

  

This was selected because the application stores the data in an in-memory list. 

  

#### Sorting 

  

The project uses Selection Sort to sort by: 

  

- Timestamp. 

- Username. 

- Failed-attempt count. 

  

Time complexity: 

  

```text 

O(n²) 

``` 

  

Selection Sort was chosen because it is simple to implement and demonstrates the sorting algorithm directly. 

  

#### Security Analysis 

  

Dictionaries are used to count failed attempts per username and total attempts per IP address. 

  

The average complexity of these counting operations is: 

  

```text 

O(n) 

``` 

  

## 8. Security Rules 

  

### 1. RepeatedFailedAttemptsRule 

  

This is a built-in rule created automatically by `SecurityAnalyzer`. 

  

The default threshold is three failed attempts. 

  

The rule counts failed attempts for each username. An alert is generated when a user has three or more failed attempts. 

  

The rule is executed when: 

  

- The user selects `Analyze Data`. 

- The user selects `View the Security Report`. 

- A new attempt is added and the analysis starts. 

  

### 2. SuccessAfterFailuresRule 

  

This is a built-in rule with a default threshold of three consecutive failures. 

  

The rule: 

  

1. Groups login attempts by username. 

2. Sorts the attempts by timestamp. 

3. Counts consecutive failed attempts. 

4. Generates an alert if a successful login happens after at least three consecutive failures. 

  

### 3. HighAttemptsFromIpRule 

  

This is a built-in rule with a default limit of ten attempts per IP address. 

  

It counts both successful and failed login attempts. 

  

An alert is generated when the number of attempts is strictly greater than ten: 

  

```text 

attempt count > 10 

``` 

  

### 4. CustomThresholdRule 

  

This rule is created at runtime through menu option `6`. 

  

The user enters: 

  

- A rule name. 

- A maximum number of failed attempts. 

  

The rule counts all failed attempts globally and generates an alert when the total exceeds the configured threshold. 

  

Custom rules can be: 

  

- Added. 

- Viewed. 

- Deleted. 

  

Custom rules are stored in memory only and are lost when the application closes. 

  

## 9. Data Format 

  

The current `Login.json` file uses the following format: 

  

```json 

[ 

  { 

    "username": "Adam Smith", 

    "dateTime": "2026-10-01 08:10:00", 

    "IP": "192.0.2.11", 

    "login": "Success" 

  }, 

  { 

    "username": "Oliver Taylor", 

    "dateTime": "2026-10-02 10:20:00", 

    "IP": "192.0.2.19", 

    "login": "Failed" 

  } 

] 

``` 

  

### Fields 

  

| Field | Description | 

|---|---| 

| `username` | The name of the user attempting to log in. | 

| `dateTime` | The date and time of the login attempt. | 

| `IP` | The IPv4 address of the client. | 

| `login` | The login result, either `Success` or `Failed`. | 

  

The loader also accepts alternative field names, including: 

  

- `Username` 

- `username` 

- `IpAddress` 

- `IP` 

- `ip` 

- `Timestamp` 

- `dateTime` 

- `datetime` 

- `login` 

- `Login` 

  

The login status can also be represented using: 

  

```json 

"IsSuccessful": true 

``` 

  

or: 

  

```json 

"IsSuccessful": false 

``` 

  

## 10. Error Handling 

  

The application handles errors in the following ways: 

  

- If `Login.json` does not exist, the application returns an empty list and stores a warning. 

- If the JSON file is empty, an error message is stored. 

- If the JSON file is malformed, the error is handled without crashing the application. 

- Invalid records are skipped while valid records continue loading. 

- Empty usernames are rejected. 

- Invalid IPv4 addresses are rejected. 

- Invalid timestamps are rejected. 

- Invalid login statuses are rejected. 

- File access and I/O errors are caught. 

- Errors while saving JSON are returned to the user. 

- Errors while writing the security log are returned to the user. 

- Invalid menu choices display an error message. 

- The main menu catches unexpected exceptions. 

- User input is repeatedly requested until a valid value is provided. 

  

## 11. Testing 

  

The project uses MSTest and includes a separate test project targeting .NET Framework 4.7.2. 

  

### Running Tests with Test Explorer 

  

1. Open `LoginSecurityMonitoringV2.slnx` in Visual Studio. 

2. Restore the NuGet packages. 

3. Build the solution. 

4. Open **Test > Test Explorer**. 

5. Select **Run All**. 

  

### Test Coverage 

  

The tests cover: 

  

- Loading valid JSON data. 

- Handling a missing JSON file. 

- Saving JSON data. 

- Repeated failed-attempt detection. 

- Threshold values below, equal to, and above the limit. 

- Success after consecutive failures. 

- Excessive login attempts from the same IP address. 

- Custom failed-attempt thresholds. 

  

The test files are: 

  

- `FileHandlerTest.cs` 

- `RepeatedFailedAttemptsRuleTest.cs` 

- `SuccessAfterFailuresRuleTest.cs` 

- `HighAttemptsFromIpRuleTest.cs` 

- `CustomThresholdRuleTest.cs` 

  

## 12. Known Limitations 

  

- Security rules analyse the complete loaded data. 

- There are no time windows for the security rules. 

- Old failed attempts remain part of the cumulative count. 

- `RepeatedFailedAttemptsRule` counts total failures, not only consecutive failures. 

- `HighAttemptsFromIpRule` counts successful and failed attempts together. 

- There is no mapping between a username and an IP address. 

- `CustomThresholdRule` counts failures globally rather than per user or per IP. 

- Custom rules are lost when the application closes. 

- Login attempts cannot be edited or deleted from the menu. 

- Search uses exact-match linear search. 

- Selection Sort has `O(n²)` complexity. 

- Sorting changes the order of the original in-memory list. 

- Security thresholds are hard-coded as `3`, `3`, and `10`. 

- Timestamps use local `DateTime` values. 

- No explicit timezone conversion is implemented. 

- `JavaScriptSerializer` is used for JSON processing. 

- The complete JSON file is loaded into memory. 

- Saving rewrites the complete JSON file. 

- The security log is plain text. 

- The security log has no rotation mechanism and can grow indefinitely. 

- The system has no user authentication or authorisation. 

- The application provides basic rule-based monitoring and is not a complete enterprise security platform. 

  

## 13. Author 

  

- **Name:** Sid Ali 

- **Course:** CET2007 

- **University:** University of Sunderland 

- **Project:** LoginSecurityMonitoringV2 

  
