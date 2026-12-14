namespace MyMauiApp;

public class TheTrackTrackler
{
    public List<TheTrackler> Tracks {get;} = new();

    public void addTrackler(string name)
    {
        Tracks.Add(new TheTrackler {Name = name});
    }
}