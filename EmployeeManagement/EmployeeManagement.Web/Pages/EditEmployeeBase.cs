using EmployeeManagement.Models;
using EmployeeManagement.Web.Services;
using Microsoft.AspNetCore.Components;

namespace EmployeeManagement.Web.Pages;

public class EditEmployeeBase : ComponentBase
{
    [Inject]
    public IEmployeeService EmployeeService { get; set; } = default!;

    public Employee Employee { get; set; } = new Employee();

    [Inject]
    public IDepartmentService DepartmentService { get; set; } = default!;

    public List<Department> Departments { get; set; } = new List<Department>();

    public string DepartmentId { get; set; } = string.Empty;

    [Parameter]
    public string Id { get; set; } = string.Empty;

    protected override async Task OnInitializedAsync()
    {
        Employee = await EmployeeService.GetEmployee(int.Parse(Id));
        Departments = (await DepartmentService.GetDepartments()).ToList();
        DepartmentId = Employee.DepartmentId.ToString();
    }
}
