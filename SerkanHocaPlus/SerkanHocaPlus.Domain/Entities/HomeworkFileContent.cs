namespace Contracts;

public sealed class HomeworkFileContent
{
    public string Name { get; set; } = "";
    public string ContentType { get; set; } = "";
    public byte[] Bytes { get; set; } = [];
}
