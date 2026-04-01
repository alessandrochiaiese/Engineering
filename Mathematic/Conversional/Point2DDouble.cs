namespace IntelligencBook.Mathematic.Conversion
{
    public struct Point2DDouble
    {
        double _x;
        double _y;

        public Point2DDouble(double x, double y)
        {
            _x = x;
            _y = y;
        }

        public double X
        {
            get { return _x; }
            set { _x = value; }
        }

        public double Y
        {
            get { return _y; }
            set { _y = value; }
        }
    }
}
