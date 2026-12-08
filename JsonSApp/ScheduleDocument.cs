namespace JsonSApp;

public class ScheduleDocument
{
    public string University { get; set; } = "";
    public string Year { get; set; } = "";
    public List<Lesson> Lessons { get; set; } = new List<Lesson>();
}