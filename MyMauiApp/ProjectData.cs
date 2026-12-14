namespace MyMauiApp;

public class ProjectData
{
    public List<TrackData> Tracks {get; set;} = new();

}

public class TrackData
{
    public string Name {get; set;} = "";
    public string FilePath {get; set;} = "";
    public float Volume {get; set;}
    public int InputDevice {get; set;}
}