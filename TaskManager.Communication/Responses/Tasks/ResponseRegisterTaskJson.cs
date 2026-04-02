namespace TaskManager.Communication.Responses.Tasks;

public class ResponseRegisterTaskJson
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
