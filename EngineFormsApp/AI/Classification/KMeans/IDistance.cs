namespace Intelligence_WindowsFormsApp.KMeans
{
    public interface IDistance
    {
        double Run(double[] array1, double[] array2);
    }
}
