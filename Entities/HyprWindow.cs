namespace HyprVoid.Entities;

public class HyprWindow(string address, string title, string thumbnail)
{
    public readonly string Address = address;
    public readonly string Title = title;
    public readonly string Thumbnail = thumbnail;
}