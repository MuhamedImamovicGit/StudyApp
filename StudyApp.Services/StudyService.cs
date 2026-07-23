using StudyApp.Model.Responses;

namespace StudyApp.Services;
public class StudyService
{
    private static readonly string[] studyData =
    {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };
    public IEnumerable<StudyResponse> GetAllStudies()
    {
        return studyData.Select(message => new StudyResponse
        {
            Id = Guid.NewGuid().ToString(),
            Message = studyData[Random.Shared.Next(studyData.Length)]
        });
    }
}


