using Microsoft.AspNetCore.Mvc;
using StudyApp.Model.Responses;
using StudyApp.Services;
namespace StudyApp.WebAPI.Controllers;

    [ApiController]
    [Route("[controller]")]
public class StudyController : ControllerBase
{
    private readonly StudyService _studyService;
    public StudyController(StudyService studyService)
    {
        _studyService = studyService;
    }
    [HttpGet]
    public ActionResult<StudyResponse> Get()
    {
        return Ok(_studyService.GetAllStudies());
    }
}
