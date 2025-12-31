Class Employee
{
    int id;
    string name;
    string department;
    bool: working

    public:
    saveEmployeeTODatabase()
    printEmployeeDetailReportXML()
    printEmployeeDetailReportCSV()
    terminateEmployee()
    bool isWorking()
}; 



/* 
No the above class Employee doesn't follow SRP Principle because
1. The models and both funcations are there in one class 
2. Reports (printEmployeeDetailReportXML && printEmployeeDetailReportCSV) 
    This functions should be from different class or service.
3. The Employee class should be seprate and only contain the items which are related to Employee.
4. Naming 


*/

// Models/Employee.cs
public class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Department { get; set; }
    public bool IsWorking { get; set; }
}


// Services/EmployeeServics.cs
public class EmployeeServics
{
    bool isWorking()
    saveEmployeeTODatabase()
    terminateEmployee()
}


// Services/EmployeeReports
class EmployeeReports {
    void printXML(Employee employee) {
        // Get XML reports of employee
    }

    void printCSV(Employee employee) {
        // Get CSV reports of employee
    }
};