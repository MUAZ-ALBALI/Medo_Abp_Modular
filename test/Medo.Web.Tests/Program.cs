using Microsoft.AspNetCore.Builder;
using Medo;
using Volo.Abp.AspNetCore.TestBase;

var builder = WebApplication.CreateBuilder();
builder.Environment.ContentRootPath = GetWebProjectContentRootPathHelper.Get("Medo.Web.csproj"); 
await builder.RunAbpModuleAsync<MedoWebTestModule>(applicationName: "Medo.Web");

public partial class Program
{
}
