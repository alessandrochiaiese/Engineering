namespace IntelligencBook.NeuralNetwork.Methods.UnsupervisedLearning.ShallowLearning.Word2Vec
{
    public class WordDistance
    {
        public WordDistance(WordRepresentation representation, double distance)
        {
            Representation = representation;
            Distance = distance;
        }
        public  readonly WordRepresentation Representation;
        public readonly double Distance;
    }
}
