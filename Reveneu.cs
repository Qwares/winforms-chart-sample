namespace ChartSample
{
    public class Reveneu
    {
        public string Location { get; set; }
        public int V1 { get; set; }
        public int V2 { get; set; }
        public int V3 { get; set; }

        public Reveneu(string location, int v1, int v2, int v3)
        {
            Location = location;
            V1 = v1;
            V2 = v2;
            V3 = v3;
        }

        public override string ToString()
        {
            return $"{Location} ({V1}, {V2}, {V3})";
        }
    }
}

