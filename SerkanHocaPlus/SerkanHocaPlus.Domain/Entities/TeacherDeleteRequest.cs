namespace Contracts;

/// <summary>The teacher deletes an account after a request, typing its address to be sure it is the right one.</summary>
public sealed class TeacherDeleteRequest
{
    public string Email { get; set; } = "";
}
