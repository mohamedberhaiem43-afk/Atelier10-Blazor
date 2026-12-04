using EmployeeManagement.Models;
using EmployeeManagement.Web.Services;
using Microsoft.AspNetCore.Components;

namespace EmployeeManagement.Web.Pages;

public class EmployeeDetailsBase : ComponentBase
{
    public Employee Employee { get; set; } = new Employee();

    [Inject]
    public IEmployeeService EmployeeService { get; set; } = default!;

    [Parameter]
    public string? Id { get; set; }

    protected override async Task OnInitializedAsync()
    {
        // Valeur par défaut quand l'URL ne précise pas l'Id (/EmployeeDetails).
        Id ??= "1";
        Employee = await EmployeeService.GetEmployee(int.Parse(Id));
    }
}
