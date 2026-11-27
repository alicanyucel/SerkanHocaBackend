namespace Contracts;

// ---- Personal data: deleting an account (by the member or the teacher) and a copy of the records ----

public sealed class DeleteAccountRequest
{
    public string Password { get; set; } = "";
}
