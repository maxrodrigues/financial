namespace Financial.Api.Services.Interfaces;

public interface IPasswordHash
{
    public string Hash(string password);
    public bool Verify(string password, string hashedPassword);
}