using System;

namespace Mathematic.Graphical
{
    class SimulatedBeeColony
    {
        //https://docs.microsoft.com/it-it/archive/msdn-magazine/2011/april/msdn-magazine-natural-algorithms-use-bee-colony-algorithms-to-solve-impossible-problems
        static SimulatedBeeColony()
        {
            Console.WriteLine("\nBegin Simulated Bee Colony algorithm demo\n");

            Console.WriteLine("Loading cities data for SBC Traveling Salesman Problem analysis");
            CitiesData citiesData = new CitiesData(20);
            Console.WriteLine(citiesData.ToString());
            Console.WriteLine("Number of cities = " + citiesData.cities.Length);
            Console.WriteLine("Number of possible paths = " +
              citiesData.NumberOfPossiblePaths().ToString("#,###"));
            Console.WriteLine("Best possible solution (shortest path) length = " +
              citiesData.ShortestPathLength().ToString("F4"));

            int totalNumberBees = 100;
            int numberInactive = 20;
            int numberActive = 50;
            int numberScout = 30;
            int maxNumberVisits = 100;
            int maxNumberCycles = 3460;

            Hive hive = new Hive(totalNumberBees,
              numberInactive, numberActive, numberScout, maxNumberVisits,
              maxNumberCycles, citiesData);


            Console.WriteLine("\nInitial random hive");
            Console.WriteLine(hive);

            bool doProgressBar = true;
            hive.Solve(doProgressBar);

            Console.WriteLine("\nFinal hive");
            Console.WriteLine(hive);
            Console.WriteLine("End Simulated Bee Colony demo");
        }
    }
    class Hive
    {

        public class Bee
        {
            public int status;
            public char[] memoryMatrix;
            public double measureOfQuality;
            public int numberOfVisits;

            public Bee(int status, char[] memoryMatrix, double measureOfQuality, int numberOfVisits)
            {
                this.status = status;
                this.memoryMatrix = new char[memoryMatrix.Length];
                Array.Copy(memoryMatrix, this.memoryMatrix, memoryMatrix.Length);
                this.measureOfQuality = measureOfQuality;
                this.numberOfVisits = numberOfVisits;
            }

            public override string ToString()
            {
                string s = "";
                s += "Status = " + this.status + "\n";
                s += " Memory = " + "\n";
                for (int i = 0; i < this.memoryMatrix.Length - 1; ++i)
                    s += this.memoryMatrix[i] + "->";
                s += this.memoryMatrix[this.memoryMatrix.Length - 1] + "\n";
                s += " Quality = " + this.measureOfQuality.ToString("F4");
                s += " Number visits = " + this.numberOfVisits;
                return s;
            }
        }

        // Hive data fields here
        static Random random = null;

        public CitiesData citiesData;

        public int totalNumberBees;
        public int numberInactive;
        public int numberActive;
        public int numberScout;

        public int maxNumberCycles;
        public int maxNumberVisits;

        public double probPersuasion = 0.90;
        public double probMistake = 0.01;

        public Bee[] bees;
        public char[] bestMemoryMatrix;
        public double bestMeasureOfQuality;
        public int[] indexesOfInactiveBees;
        //public override string ToString() {  }

        public Hive(int totalNumberBees, int numberInactive,
                    int numberActive, int numberScout, int maxNumberVisits,
                    int maxNumberCycles, CitiesData citiesData)
        {

            random = new Random(0);

            this.totalNumberBees = totalNumberBees;
            this.numberInactive = numberInactive;
            this.numberActive = numberActive;
            this.numberScout = numberScout;
            this.maxNumberVisits = maxNumberVisits;
            this.maxNumberCycles = maxNumberCycles;

            this.citiesData = citiesData;
            //int n = citiesData.cities.Length;
            //this.citiesData = new CitiesData(n);

            this.bees = new Bee[totalNumberBees];
            this.bestMemoryMatrix = GenerateRandomMemoryMatrix();
            this.bestMeasureOfQuality =
              MeasureOfQuality(this.bestMemoryMatrix);

            this.indexesOfInactiveBees = new int[numberInactive];

            for (int i = 0; i < totalNumberBees; ++i)
            {
                int currStatus;
                if (i < numberInactive)
                {
                    currStatus = 0; // inactive
                    indexesOfInactiveBees[i] = i;
                }
                else if (i < numberInactive + numberScout)
                    currStatus = 2; // scout
                else
                    currStatus = 1; // active

                char[] randomMemoryMatrix = GenerateRandomMemoryMatrix();
                double mq = MeasureOfQuality(randomMemoryMatrix);
                int numberOfVisits = 0;

                bees[i] = new Bee(currStatus,
                  randomMemoryMatrix, mq, numberOfVisits);

                if (bees[i].measureOfQuality < bestMeasureOfQuality)
                {
                    Array.Copy(bees[i].memoryMatrix, this.bestMemoryMatrix,
                      bees[i].memoryMatrix.Length);
                    this.bestMeasureOfQuality = bees[i].measureOfQuality;
                }
            }
        }

        public char[] GenerateRandomMemoryMatrix()
        {
            char[] result = new char[this.citiesData.cities.Length];
            Array.Copy(this.citiesData.cities, result,
              this.citiesData.cities.Length);
            for (int i = 0; i < result.Length; i++)
            {
                int r = random.Next(i, result.Length);
                char temp = result[r];
                result[r] = result[i];
                result[i] = temp;
            }
            return result;
        }
        public char[] GenerateNeighborMemoryMatrix(char[] memoryMatrix)
        {
            char[] result = new char[memoryMatrix.Length];
            Array.Copy(memoryMatrix, result, memoryMatrix.Length);

            int ranIndex = random.Next(0, result.Length);
            int adjIndex;
            if (ranIndex == result.Length - 1)
                adjIndex = 0;
            else
                adjIndex = ranIndex + 1;

            char tmp = result[ranIndex];
            result[ranIndex] = result[adjIndex];
            result[adjIndex] = tmp; return result;
        }
        public double MeasureOfQuality(char[] memoryMatrix)
        {
            double answer = 0.0;
            for (int i = 0; i < memoryMatrix.Length - 1; ++i)
            {
                char c1 = memoryMatrix[i];
                char c2 = memoryMatrix[i + 1];
                double d = this.citiesData.Distance(c1, c2);
                answer += d;
            }
            return answer;
        }
        public void Solve(bool doProgressBar)
        {
            bool pb = doProgressBar;
            int numberOfSymbolsToPrint = 10;
            int increment = this.maxNumberCycles / numberOfSymbolsToPrint;
            if (pb) Console.WriteLine("\nEntering SBC Traveling Salesman Problem algorithm main processing loop\n");
            if (pb) Console.WriteLine("Progress: |==========|");
            if (pb) Console.Write("           ");
            int cycle = 0;

            while (cycle < this.maxNumberCycles)
            {
                for (int i = 0; i < totalNumberBees; ++i)
                {
                    if (this.bees[i].status == 1)
                        ProcessActiveBee(i);
                    else if (this.bees[i].status == 2)
                        ProcessScoutBee(i);
                    else if (this.bees[i].status == 0)
                        ProcessInactiveBee(i);
                }
                ++cycle;

                if (pb && cycle % increment == 0)
                    Console.Write("^");
            }

            if (pb) Console.WriteLine("");
        }
        private void ProcessActiveBee(int i)
        {
            char[] neighbor = GenerateNeighborMemoryMatrix(bees[i].memoryMatrix);
            double neighborQuality = MeasureOfQuality(neighbor);
            double prob = random.NextDouble();
            bool memoryWasUpdated = false;
            bool numberOfVisitsOverLimit = false;

            if (neighborQuality < bees[i].measureOfQuality)
            { // better
                if (prob < probMistake)
                { // mistake
                    ++bees[i].numberOfVisits;
                    if (bees[i].numberOfVisits > maxNumberVisits)
                        numberOfVisitsOverLimit = true;
                }
                else
                { // No mistake
                    Array.Copy(neighbor, bees[i].memoryMatrix, neighbor.Length);
                    bees[i].measureOfQuality = neighborQuality;
                    bees[i].numberOfVisits = 0;
                    memoryWasUpdated = true;
                }
            }
            else
            { // Did not find better neighbor
                if (prob < probMistake)
                { // Mistake
                    Array.Copy(neighbor, bees[i].memoryMatrix, neighbor.Length);
                    bees[i].measureOfQuality = neighborQuality;
                    bees[i].numberOfVisits = 0;
                    memoryWasUpdated = true;
                }
                else
                { // No mistake
                    ++bees[i].numberOfVisits;
                    if (bees[i].numberOfVisits > maxNumberVisits)
                        numberOfVisitsOverLimit = true;
                }
            }

            if (numberOfVisitsOverLimit == true)
            {
                bees[i].status = 0;
                bees[i].numberOfVisits = 0;
                int x = random.Next(numberInactive);
                bees[indexesOfInactiveBees[x]].status = 1;
                indexesOfInactiveBees[x] = i;
            }
            else if (memoryWasUpdated == true)
            {
                if (bees[i].measureOfQuality < this.bestMeasureOfQuality)
                {
                    Array.Copy(bees[i].memoryMatrix, this.bestMemoryMatrix,
                      bees[i].memoryMatrix.Length);
                    this.bestMeasureOfQuality = bees[i].measureOfQuality;
                }
                DoWaggleDance(i);
            }
            else
            {
                return;
            }
        }
        private void ProcessScoutBee(int i)
        {
            char[] randomFoodSource = GenerateRandomMemoryMatrix();
            double randomFoodSourceQuality =
              MeasureOfQuality(randomFoodSource);
            if (randomFoodSourceQuality < bees[i].measureOfQuality) {
                Array.Copy(randomFoodSource, bees[i].memoryMatrix,
                  randomFoodSource.Length);
                bees[i].measureOfQuality = randomFoodSourceQuality;
                if (bees[i].measureOfQuality < bestMeasureOfQuality)
                {
                    Array.Copy(bees[i].memoryMatrix, this.bestMemoryMatrix,
                      bees[i].memoryMatrix.Length);
                    this.bestMeasureOfQuality = bees[i].measureOfQuality;
                }
                DoWaggleDance(i);
            }
        }
        private void ProcessInactiveBee(int i)
        {
            return;
        }
        private void DoWaggleDance(int i)
        {
            for (int ii = 0; ii < numberInactive; ++ii)
            {
                int b = indexesOfInactiveBees[ii];
                if (bees[i].measureOfQuality < bees[b].measureOfQuality)
                {
                    double p = random.NextDouble();
                    if (this.probPersuasion > p)
                    {
                        Array.Copy(bees[i].memoryMatrix, bees[b].memoryMatrix,
                          bees[i].memoryMatrix.Length);
                        bees[b].measureOfQuality = bees[i].measureOfQuality;
                    }
                }
            }
        }
    }
    class CitiesData
    {
        public char[] cities;

        public CitiesData(int numberCities)
        {
            this.cities = new char[numberCities];
            this.cities[0] = 'A';
            for (int i = 1; i < this.cities.Length; ++i)
                this.cities[i] = (char)(this.cities[i - 1] + 1);
        }

        public double Distance(char firstCity, char secondCity)
        {
            if (firstCity < secondCity)
                return 1.0 * ((int)secondCity - (int)firstCity);
            else
                return 1.5 * ((int)firstCity - (int)secondCity);
        }

        public double ShortestPathLength()
        {
            return 1.0 * (this.cities.Length - 1);
        }

        public long NumberOfPossiblePaths()
        {
            long n = this.cities.Length;
            long answer = 1;
            for (int i = 1; i <= n; ++i)
                checked { answer *= i; }
            return answer;
        }

        public override string ToString()
        {
            string s = "";
            s += "Cities: ";
            for (int i = 0; i < this.cities.Length; ++i)
                s += this.cities[i] + " ";
            return s;
        }
    }
}
