using FlipSwitch.Abstractions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SimpleWebApplication.Pages;

public class IndexModel(IConfigurator configurator, ILogger<IndexModel> logger) : PageModel
{
    
    public string TheFeatureFromConfig { get; set; }

    public async Task OnGet()
    {
        var conf = await configurator.GetConfig<MyTestConfig>("Teste");
        TheFeatureFromConfig = conf.TheFeature;
    }

    class MyTestConfig
    {
        public string TheFeature { get; set; }
    }
}