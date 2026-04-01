namespace Intelligence_WindowsFormsApp.KMeans
{
    public class DPoint
    {
        public double X { get; set; }
        public double Y { get; set; }

        public DPoint() { }
        public DPoint(double x, double y)
        {
            this.X = x;
            this.Y = y;
        }
    }
}
