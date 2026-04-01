using System;
using System.Linq;

namespace MachineLearning.ReinforcementLearning
{
    /*
    partial class BruteForce
    {
        #region Private variables
        #region Constant variables
        //define likely password characters
        private char[] Match = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJCLMNOPQRSTUVXYZ!? *-+'".ToArray();

        #endregion
        private string FindPassword;//password="p123";
        private string result;

        private bool isMatched = false;

        // The length of the charactersToTest Array is stored in a
        // additional variable to increase performance
        private int charactersToTestLength = 0;
        private long computedKeys = 0;
        private int Combi;
         //An array containing the characters which will be used to create the brute force keys,
         //if less characters are used (e.g. only lower case chars) the faster the password is matched  
        private char[] charactersToTest;

        public BruteForce(string password,bool isMatched, string charactersToTest)
        {
            this.FindPassword = password;
            this.isMatched = isMatched;
            this.charactersToTest = charactersToTest.ToArray();
        }

        public void TestBruteForce()
        {
            new BruteForce("p123", false, "abcdefghijklmopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890!$#@-()");
        }
        #endregion

        public BruteForce()
        {
            Console.Title = "Brute Force";

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("ALL FILES LOADED...");
            Console.ForegroundColor = ConsoleColor.White;

            string space = " ";
            int Count;

            //user types in a password

            Console.WriteLine("Welcome to BRUTE FORCE");
            Console.WriteLine("This program was crated by Nick");
            Console.WriteLine(space);
            Console.WriteLine("Enter your Password:");

            //initialize your password
            FindPassword = (Console.ReadLine());
            charactersToTestLength = FindPassword.Length;
            Console.Clear();

            DateTime today = DateTime.Now;
            today.ToString("yyyy-MM-dd_HH:mm:ss");
            Console.WriteLine(space);
            Console.WriteLine("START:\t{0}", today);

            for (Count = 0; Count <= 15; Count++)
            {
                Recurse(Count, 0, "");
            }
        }
        public BruteForce(string[] args)
        {
            var timeStarted = DateTime.Now;
            Console.WriteLine("Start BruteForce - {0}", timeStarted.ToString());

            // The length of the array is stored permanently during runtime
            charactersToTestLength = charactersToTest.Length;

            // The length of the password is unknown, so we have to run trough the full search space
            var estimatedPasswordLength = 0;

            while (!isMatched)
            {
                // The estimated length of the password will be increased and every possible key for this
                // key length will be created and compared against the password 
                
                estimatedPasswordLength++;
                startBruteForce(estimatedPasswordLength);
            }

            Console.WriteLine("Password matched. - {0}", DateTime.Now.ToString());
            Console.WriteLine("Time passed: {0}s", DateTime.Now.Subtract(timeStarted).TotalSeconds);
            Console.WriteLine("Resolved password: {0}", result);
            Console.WriteLine("Computed keys: {0}", computedKeys);

            Console.ReadLine();
        }

        #region Private methods

        /// <summary>
        /// Starts the recursive method which will create the keys via brute force
        /// </summary>
        /// <param name="keyLength">The length of the key</param>
        private void startBruteForce(int keyLength)
        {
            var keyChars = createCharArray(keyLength, charactersToTest[0]);
            // The index of the last character will be stored for slight perfomance improvement
            var indexOfLastChar = keyLength - 1;
            createNewKey(0, keyChars, keyLength, indexOfLastChar);
        }

        /// <summary>
        /// Creates a new char array of a specific length filled with the defaultChar
        /// </summary>
        /// <param name="length">The length of the array</param>
        /// <param name="defaultChar">The char with whom the array will be filled</param>
        /// <returns></returns>
        private static char[] createCharArray(int length, char defaultChar)
        {
            return (from c in new char[length] select defaultChar).ToArray();
        }

        /// <summary>
        /// This is the main workhorse, it creates new keys and compares them to the password until the password
        /// is matched or all keys of the current key length have been checked
        /// </summary>
        /// <param name="currentCharPosition">The position of the char which is replaced by new characters currently</param>
        /// <param name="keyChars">The current key represented as char array</param>
        /// <param name="keyLength">The length of the key</param>
        /// <param name="indexOfLastChar">The index of the last character of the key</param>
        private void createNewKey(int currentCharPosition, char[] keyChars, int keyLength, int indexOfLastChar)
        {
            var nextCharPosition = currentCharPosition + 1;
            // We are looping trough the full length of our charactersToTest array
            for (int i = 0; i < charactersToTestLength; i++)
            {
                // The character at the currentCharPosition will be replaced by a
                // new character from the charactersToTest array => a new key combination will be created 
                keyChars[currentCharPosition] = charactersToTest[i];

                // The method calls itself recursively until all positions of the key char array have been replaced
                if (currentCharPosition < indexOfLastChar)
                {
                    createNewKey(nextCharPosition, keyChars, keyLength, indexOfLastChar);
                }
                else
                {
                    // A new key has been created, remove this counter to improve performance
                    computedKeys++;

                    // The char array will be converted to a string and compared to the password. If the password
                    // is matched the loop breaks and the password is stored as result. 
                    if ((new String(keyChars)) == FindPassword)
                    {
                        if (!isMatched)
                        {
                            isMatched = true;
                            result = new String(keyChars);
                        }
                        return;
                    }
                }
            }
        }
        private void Recurse(int Lenght, int Position, string BaseString)
        {
            int Count = 0;

            for (Count = 0; Count < Match.Length; Count++)
            {
                Combi++;
                if (Position < Lenght - 1)
                {
                    Recurse(Lenght, Position + 1, BaseString + Match[Count]);
                }
                if (BaseString + Match[Count] == FindPassword)
                {
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine("Your password is: " + FindPassword);
                    Console.WriteLine("Your password is: " + charactersToTestLength + " character(s) long");
                    Console.ForegroundColor = ConsoleColor.White;
                    DateTime today = DateTime.Now;
                    today.ToString("yyyy-MM-dd_HH:mm:ss");
                    Console.WriteLine(" ");
                    Console.WriteLine("END:\t{0}\nCombi:\t{1}", today, Combi);
                    Console.ReadLine();
                    Environment.Exit(0);
                }
            }
        }
        #endregion
    }
    
    partial class BruteForce
    {
        #region Private variables

        // the secret password which we will try to find via brute force
        private static string password = "p123";
        private static string result;

        private static bool isMatched = false;

        // The length of the charactersToTest Array is stored in a
        // additional variable to increase performance 
        private static int charactersToTestLength = 0;
        private static long computedKeys = 0;

        // An array containing the characters which will be used to create the brute force keys,
        // if less characters are used (e.g. only lower case chars) the faster the password is matched 
        private static char[] charactersToTest =
        {
            'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j',
            'k', 'l', 'm', 'n', 'o', 'p', 'q', 'r', 's', 't',
            'u', 'v', 'w', 'x', 'y', 'z','A','B','C','D','E',
            'F','G','H','I','J','K','L','M','N','O','P','Q','R',
            'S','T','U','V','W','X','Y','Z','1','2','3','4','5',
            '6','7','8','9','0','!','$','#','@','-'
        };

        #endregion

        public BruteForce(string[] args)
        {
            var timeStarted = DateTime.Now;
            Console.WriteLine("Start BruteForce - {0}", timeStarted.ToString());

            // The length of the array is stored permanently during runtime
            charactersToTestLength = charactersToTest.Length;

            // The length of the password is unknown, so we have to run trough the full search space
            var estimatedPasswordLength = 0;

            while (!isMatched)
            {
                // The estimated length of the password will be increased and every possible key for this
                //  key length will be created and compared against the password 
                estimatedPasswordLength++;
                startBruteForce(estimatedPasswordLength);
            }

            Console.WriteLine("Password matched. - {0}", DateTime.Now.ToString());
            Console.WriteLine("Time passed: {0}s", DateTime.Now.Subtract(timeStarted).TotalSeconds);
            Console.WriteLine("Resolved password: {0}", result);
            Console.WriteLine("Computed keys: {0}", computedKeys);

            Console.ReadLine();
        }

        #region Private methods

        /// <summary>
        /// Starts the recursive method which will create the keys via brute force
        /// </summary>
        /// <param name="keyLength">The length of the key</param>
        private static void startBruteForce(int keyLength)
        {
            var keyChars = createCharArray(keyLength, charactersToTest[0]);
            // The index of the last character will be stored for slight perfomance improvement
            var indexOfLastChar = keyLength - 1;
            createNewKey(0, keyChars, keyLength, indexOfLastChar);
        }

        /// <summary>
        /// Creates a new char array of a specific length filled with the defaultChar
        /// </summary>
        /// <param name="length">The length of the array</param>
        /// <param name="defaultChar">The char with whom the array will be filled</param>
        /// <returns></returns>
        private static char[] createCharArray(int length, char defaultChar)
        {
            return (from c in new char[length] select defaultChar).ToArray();
        }

        /// <summary>
        /// This is the main workhorse, it creates new keys and compares them to the password until the password
        /// is matched or all keys of the current key length have been checked
        /// </summary>
        /// <param name="currentCharPosition">The position of the char which is replaced by new characters currently</param>
        /// <param name="keyChars">The current key represented as char array</param>
        /// <param name="keyLength">The length of the key</param>
        /// <param name="indexOfLastChar">The index of the last character of the key</param>
        private static void createNewKey(int currentCharPosition, char[] keyChars, int keyLength, int indexOfLastChar)
        {
            var nextCharPosition = currentCharPosition + 1;
            // We are looping trough the full length of our charactersToTest array
            for (int i = 0; i < charactersToTestLength; i++)
            {
                // The character at the currentCharPosition will be replaced by a
                // new character from the charactersToTest array => a new key combination will be created 
                keyChars[currentCharPosition] = charactersToTest[i];

                // The method calls itself recursively until all positions of the key char array have been replaced
                if (currentCharPosition < indexOfLastChar)
                {
                    createNewKey(nextCharPosition, keyChars, keyLength, indexOfLastChar);
                }
                else
                {
                    // A new key has been created, remove this counter to improve performance
                    computedKeys++;

                    //The char array will be converted to a string and compared to the password. If the password
                    //  is matched the loop breaks and the password is stored as result. 
                    if ((new String(keyChars)) == password)
                    {
                        if (!isMatched)
                        {
                            isMatched = true;
                            result = new String(keyChars);
                        }
                        return;
                    }
                }
            }
        }

        #endregion
    }
    partial class BruteForce
    {
        //define likely password characters
        static char[] Match =            {'0','1','2','3','4','5','6','7','8','9','a','b','c','d','e','f','g','h','i','j' ,'k','l','m','n','o','p',
                        'q','r','s','t','u','v','w','x','y','z','A','B','C','D','E','F','G','H','I','J','C','L','M','N','O','P',
                        'Q','R','S','T','U','V','X','Y','Z','!','?',' ','*','-','+'};
        //your password
        static string FindPassword;
        static int Combi;
        static string space;
        static int Characters;

        BruteForce(string[] args)
        {
            Console.Title = "Brute Force";

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("ALL FILES LOADED...");
            Console.ForegroundColor = ConsoleColor.White;

            space = " ";
            int Count;

            //user types in a password

            Console.WriteLine("Welcome to BRUTE FORCE");
            Console.WriteLine("This program was crated by Nick");
            Console.WriteLine(space);
            Console.WriteLine("Enter your Password:");

            //initialize your password
            FindPassword = (Console.ReadLine());
            Characters = FindPassword.Length;
            Console.Clear();

            DateTime today = DateTime.Now;
            today.ToString("yyyy-MM-dd_HH:mm:ss");
            Console.WriteLine(space);
            Console.WriteLine("START:\t{0}", today);

            for (Count = 0; Count <= 15; Count++)
            {
                Recurse(Count, 0, "");
            }
        }

        static void Recurse(int Lenght, int Position, string BaseString)
        {
            int Count = 0;

            for (Count = 0; Count < Match.Length; Count++)
            {
                Combi++;
                if (Position < Lenght - 1)
                {
                    Recurse(Lenght, Position + 1, BaseString + Match[Count]);
                }
                if (BaseString + Match[Count] == FindPassword)
                {
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine("Your password is: " + FindPassword);
                    Console.WriteLine("Your password is: " + Characters + " character(s) long");
                    Console.ForegroundColor = ConsoleColor.White;
                    DateTime today = DateTime.Now;
                    today.ToString("yyyy-MM-dd_HH:mm:ss");
                    Console.WriteLine(space);
                    Console.WriteLine("END:\t{0}\nCombi:\t{1}", today, Combi);
                    Console.ReadLine();
                    Environment.Exit(0);
                }
            }
        }
    }
    */


}
