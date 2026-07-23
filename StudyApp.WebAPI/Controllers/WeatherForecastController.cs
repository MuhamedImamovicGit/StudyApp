using Microsoft.AspNetCore.Mvc;
using StudyApp.Model.Responses;
using StudyApp.Services.Database;
using StudyApp.Services;
namespace StudyApp.WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class WeatherForecastController : ControllerBase
{
    private readonly WeatherForecastService _weatherForecastService;
    public WeatherForecastController(WeatherForecastService weatherForecastService)
    {
        _weatherForecastService = weatherForecastService;
    }

    [HttpGet]
    public IEnumerable<WeatherForecastResponse> Get()
    {
        return _weatherForecastService.GetAllWeathers();
    }
}
