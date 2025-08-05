 using System.Collections.Generic;

public class Message
{
    public string Path { get; }
    public List<object> Data { get; }

    public Message(string path, List<object> data)
    {
        Path = path;
        Data = data;
    }
}
