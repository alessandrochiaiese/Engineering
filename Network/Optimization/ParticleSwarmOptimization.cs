using IntelligencBook.NeuralNetwork;
using System;

namespace Network.optimization
{
    class ParticleSwarmOptimization
    {
        static Random ran = null; 

        static ParticleSwarmOptimization()
        {
            try
            {
                Console.WriteLine("\nBegin PSO demo\n");
                ran = new Random(0);

                int numberParticles = 10;
                int numberIterations = 1000;
                int iteration = 0;
                int Dim = 2; // dimensions
                double minX = -100.0;
                double maxX = 100.0;

                Particle[] swarm = new Particle[numberParticles];
                double[] bestGlobalPosition = new double[Dim];
                double bestGlobalFitness = double.MaxValue;

                double minV = -1.0 * maxX;
                double maxV = maxX;

                // Initialize all Particle objects
                bestGlobalFitness = Initialize(Dim, minX, maxX, swarm, bestGlobalPosition, bestGlobalFitness); // End initialization loop

                double w = 0.729; // inertia weight
                double c1 = 1.49445; // cognitive weight
                double c2 = 1.49445; // social weight
                double r1 = 0; // randomizations 
                double r2 = 0; // randomizations
                //r1 and r2 is initialize to enter into function and then assign recursivly random valor double 

                // Main processing loop
                bestGlobalFitness = Processing(swarm, bestGlobalPosition, bestGlobalFitness, minV, maxV, w, c1, c2, r1, r2); // main PSO loop


                // Display results
                Show(bestGlobalPosition, bestGlobalFitness);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Fatal error: " + ex.Message);
            }
        } // Main()

        private static double Initialize(int Dim, double minX, double maxX, Particle[] swarm, double[] bestGlobalPosition, double bestGlobalFitness)
        {
            for (int i = 0; i < swarm.Length; ++i)
            {
                double[] randomPosition = new double[Dim];
                for (int j = 0; j < randomPosition.Length; ++j)
                {
                    double lo = minX;
                    double hi = maxX;
                    randomPosition[j] = (hi - lo) * ran.NextDouble() + lo;
                }

                double fitness = ObjectiveFunction(randomPosition);
                double[] randomVelocity = new double[Dim];
                for (int j = 0; j < randomVelocity.Length; ++j)
                {
                    double lo = -1.0 * Math.Abs(maxX - minX);
                    double hi = Math.Abs(maxX - minX);
                    randomVelocity[j] = (hi - lo) * ran.NextDouble() + lo;
                }
                swarm[i] = new Particle(randomPosition, fitness, randomVelocity,
                  randomPosition, fitness);

                if (swarm[i].error < bestGlobalFitness)
                {
                    bestGlobalFitness = swarm[i].error;
                    swarm[i].position.CopyTo(bestGlobalPosition, 0);
                }
            }

            return bestGlobalFitness;
        }

        public static double Processing(Particle[] swarm, double[] bestGlobalPosition, double bestGlobalError, double minV, double maxV, double w, double c1, double c2, double r1, double r2)
        {
            double[] newPosition = null;
            double[] newVelocity = null;
            double newError= 0;

            for (int i = 0; i < swarm.Length; ++i)
            {
                Particle currP = swarm[i];

                for (int j = 0; j < currP.velocity.Length; ++j)
                {
                    r1 = ran.NextDouble();
                    r2 = ran.NextDouble();

                    newVelocity[j] = (w * currP.velocity[j]) +
                      (c1 * r1 * (currP.bestPosition[j] - currP.position[j])) +
                      (c2 * r2 * (bestGlobalPosition[j] - currP.position[j]));
                    if (newVelocity[j] < minV)
                        newVelocity[j] = minV;
                    else if (newVelocity[j] > maxV)
                        newVelocity[j] = maxV;
                } // each j
                newVelocity.CopyTo(currP.velocity, 0);

                newError = ObjectiveFunction(newPosition);
                currP.error = newError;

                if (newError < currP.bestError)
                {
                    newPosition.CopyTo(currP.bestPosition, 0);
                    currP.bestError = newError;
                }
                if (newError < bestGlobalError)
                {
                    newPosition.CopyTo(bestGlobalPosition, 0);
                    bestGlobalError = newError;
                }

            }
            
            return bestGlobalError;
        }

        private static void Show(double[] bestGlobalPosition, double bestGlobalFitness)
        {
            Console.WriteLine("\nProcessing complete");
            Console.Write("Final best fitness = ");
            Console.WriteLine(bestGlobalFitness.ToString("F4"));
            Console.WriteLine("Best position/solution:");
            for (int i = 0; i < bestGlobalPosition.Length; ++i)
            {
                Console.Write("x" + i + " = ");
                Console.WriteLine(bestGlobalPosition[i].ToString("F4") + " ");
            }
            Console.WriteLine("");
            Console.WriteLine("\nEnd PSO demonstration\n");
        }

        static double ObjectiveFunction(double[] x) => 3.0 + (x[0] * x[0]) + (x[1] * x[1]);

    } // class Program
}

