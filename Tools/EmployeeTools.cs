using System.Collections.Concurrent;
using System.ComponentModel;
using System.Text.Json;
using GitHubMcpServer.Models;
using ModelContextProtocol.Server;

namespace GitHubMcpServer.Tools;

[McpServerToolType]
public static class EmployeeTools
{
    private static readonly ConcurrentDictionary<int, Employee> Employees = new();
    private static int _nextId;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    [McpServerTool]
    [Description("Create a new employee.")]
    public static string CreateEmployee(
        [Description("Employee full name.")] string name,
        [Description("Employee email address.")] string email,
        [Description("Employee department.")] string department,
        [Description("Employee annual salary.")] decimal salary)
    {
        ValidateEmployee(name, email, department, salary);

        var employee = new Employee(
            Interlocked.Increment(ref _nextId),
            name.Trim(),
            email.Trim(),
            department.Trim(),
            salary);

        Employees[employee.Id] = employee;
        return JsonSerializer.Serialize(employee, JsonOptions);
    }

    [McpServerTool]
    [Description("Get all employees.")]
    public static string GetEmployees()
    {
        var employees = Employees.Values
            .OrderBy(employee => employee.Id)
            .ToArray();

        return JsonSerializer.Serialize(employees, JsonOptions);
    }

    [McpServerTool]
    [Description("Get an employee by ID.")]
    public static string GetEmployee(
        [Description("The employee ID.")] int id)
    {
        if (!Employees.TryGetValue(id, out var employee))
            throw new KeyNotFoundException($"Employee with ID {id} was not found.");

        return JsonSerializer.Serialize(employee, JsonOptions);
    }

    [McpServerTool]
    [Description("Update an existing employee.")]
    public static string UpdateEmployee(
        [Description("The employee ID.")] int id,
        [Description("Employee full name.")] string name,
        [Description("Employee email address.")] string email,
        [Description("Employee department.")] string department,
        [Description("Employee annual salary.")] decimal salary)
    {
        if (!Employees.ContainsKey(id))
            throw new KeyNotFoundException($"Employee with ID {id} was not found.");

        ValidateEmployee(name, email, department, salary);

        var employee = new Employee(
            id,
            name.Trim(),
            email.Trim(),
            department.Trim(),
            salary);

        Employees[id] = employee;
        return JsonSerializer.Serialize(employee, JsonOptions);
    }

    [McpServerTool]
    [Description("Delete an employee by ID.")]
    public static string DeleteEmployee(
        [Description("The employee ID.")] int id)
    {
        if (!Employees.TryRemove(id, out var employee))
            throw new KeyNotFoundException($"Employee with ID {id} was not found.");

        return JsonSerializer.Serialize(employee, JsonOptions);
    }

    private static void ValidateEmployee(string name, string email, string department, decimal salary)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.", nameof(name));

        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email is required.", nameof(email));

        if (!email.Contains('@'))
            throw new ArgumentException("Email must contain '@'.", nameof(email));

        if (string.IsNullOrWhiteSpace(department))
            throw new ArgumentException("Department is required.", nameof(department));

        if (salary < 0)
            throw new ArgumentOutOfRangeException(nameof(salary), "Salary cannot be negative.");
    }
}
