using Havit.Blazor.Components.Web.Bootstrap;
using Havit.Blazor.Documentation.DemoData;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;

namespace HavitGridDemo.Components.Pages;

[AllowAnonymous]
public partial class TestPage
{
	[Inject]
	private IDemoDataService DemoDataService { get; set; }

	private async Task<GridDataProviderResult<EmployeeDto>> GetGridDataAsync(GridDataProviderRequest<EmployeeDto> request)
	{
		// you usually pass the data-request to your API/DataLayer
		var response = await DemoDataService.GetEmployeesDataFragmentAsync(request.StartIndex, request.Count, request.CancellationToken);
		return new GridDataProviderResult<EmployeeDto>()
		{
			Data = response.Data,
			TotalCount = response.TotalCount
		};
	}
}
