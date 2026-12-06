# LoginSecurityMonitoringV2


## 1. Overview 

LoginSecurityMonitoringV2 is a C# console application developed using .NET Framework 4.7.2. The system loads login-attempt records from a JSON file, validates the data, and analyses the records to detect suspicious login activity. 



## 4. How to Use 

  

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

 
  
