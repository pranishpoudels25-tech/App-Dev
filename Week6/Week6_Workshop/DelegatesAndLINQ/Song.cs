namespace DelegatesAndLINQ
{
    public class Song
    {
        public string Name{get; set;} = "";
        public int DurationSeconds{get; set;}

        public Song(string name, int durationSeconds)
        {
            Name = name;
            DurationSeconds = durationSeconds;
        }

        public string Describe() => $"{Name} ({DurationSeconds/60}min {DurationSeconds % 60})sec";
    }
}