namespace Domain.Entities;

public class Client
{
    public string Name {get; private set;}

    public Client(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new Exception("Invalid name.");
        }
        Name = char.ToUpper(name[0]) + name.Substring(1);
    }
}