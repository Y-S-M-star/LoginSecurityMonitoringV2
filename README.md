# LoginSecurityMonitoringV2


## 1. Overview 

login security monitor is a C# console devloped by NET freamwork.
it is a system able to loads login attempts from a json file and validates the login attempts data such as username, IP... .Also, able to analys the data loaded to detect any suspicious activitys.  

## 2. How to Use  

1. Open the solution file: LoginSecurityMonitoringV2.slnx 

  

2. Restore the NuGet packages. 

  

3. Set up the `sc-analys-2007` as the startup project. 

  
4. Build the solution. 

  

5. Select Start. 


6. Enter the number of the operation needed in the console.

  

The current menu contains the following options: 

  

### 1. Analyze Data 

  

Runs all active security rules against the login attempts currently loaded in memory. Detected alerts are displayed in the console and written to `security_log.txt`. 



### 2. load login data

Load 'login.json' agian and replace the cuurent file in the list  


  ### 3. search attempts 

  service to search login attempts by username or ip 



  ### 4. Sort attempts

  service to sort data beased on the date, username or by failed attempts 


  ### 5. add a new attempts

  allows the user to add a new attempt from the console and save it in the json file 


  ## 6. add custom rule 

  allow the user to add a new security rule to the analyser. also view all the security rules or delet(user able to delet only the custom rules)



  ## 7. view the sceruty report 

  reprisante the warnings from the securit ruls and save it in a txt file 


## 8. view all thw attempts 

reprisante all the login attempts has been loaded from the json file and from the memory  in the console 
  

### 9. Exit 


Closes the application. 

  



## 3. Design Choices 


### Object-Oriented Programming 

  

#### Inheritance 

  

The following classes inherit from SecurityRuleBase: 

  

- `RepeatedFailedAttemptsRule` 

- `SuccessAfterFailuresRule` 

- `HighAttemptsFromIpRule` 

- `CustomThresholdRule` 

  

  security base contains commen properties, and evaluation logic. to avoid repeating the code in the rules

  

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

  

Each class hides its own internal implementation: 

  

- `FileHandler` hides file operations. 

- `SearchService` hides searching logic. 

- `SortService` hides sorting logic. 

- Each security rule hides its detection algorithm. 

- `Menu` controls access to the application operations. 

  

#### Why `Program.cs` Is Small 

  

`Program.cs` only creates the file paths, creates the `Menu` object, and starts the application. 

  

The rest of the system logic will be seoarated on multiple classes

### Design Patterns 

  

#### Template Method Pattern 

  

`SecurityRuleBase` follows the Template Method pattern. 

  

The `Evaluate` method defines the common process: 

  

1. Check whether login attempts exist. 

2. Call the rule-specific Detecting method. 

3. Format the generated alerts with the rule name. 

  

Each child rule aply its own Detecting method. 

  

#### Strategy Pattern 

  

The security rules work as interchangeable strategies. 

  

ISecurityRule defines the common interface, while each security rule provides a different detection strategy. SecurityAnalyzer can execute all rules through the same interface. 

  
this makes adding a new rule easy and no need th change main analys process. 

  

### Data Structures 

  

The project uses the following data structures: 

  

- `List<LoginAttempt>` store all login attempts. 

- `List<ISecurityRule>` store the security rules. 

- `List<string>` store alerts. 

- `Dictionary<string, int>` count failed attempts by username. 

- `Dictionary<string, int>` count attempts by IP address. 

- `Dictionary<string, object>` temporarily represent JSON records. 

  

#### Searching 

  

The project uses linear search for usernames and IP addresses. 


This was selected because the application stores the data in an in-memory list. 

  

#### Sorting 

  

The project sort by: 

  

- Timestamp. 

- Username. 

- Failed-attempt count. 

  

#### Security Analysis 

  

Dictionaries are used to count failed attempts for each  username and total attempts for each IP.


  

- The user selects Analyze Data 

- The user selects View the Security Report 

- A new attempt is added and the analysis starts. 

  

