using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace DatabaseManagementSystem
{
    public class EntityRelationship
    {
        public struct Relationship
        {
            public string First { set; get; }
            public string Second { set; get; }
        }

        public Dictionary<int, string> keys = new Dictionary<int, string>();
        public Dictionary<int, string> values = new Dictionary<int, string>();
        public List<Relationship> relations = new List<Relationship>();

        public EntityRelationship(string path)
        {
            string[] lines = File.ReadAllLines(@path);
            int j = 0, k = 0;
            for (int i = 0; i <= lines.Count() - 1; i++)
            {
                // with recognize string it's considering three sets and split 2° getting ! e 3°

                string a = lines[i].Split(' ')[0];
                string b = lines[i].Split(' ')[1];
                if (keys.ContainsValue(a) != true)
                    try
                    {
                        this.keys.Add(j, a);
                        j++;
                    }
                    catch (IndexOutOfRangeException iore) { }

                if (keys.ContainsValue(b) != true)
                    try
                    {
                        this.values.Add(k, b);
                        k++;
                    }
                    catch (IndexOutOfRangeException iore) { }

                Relationship relation = new Relationship();
                relation.First = a;
                relation.Second = b;
                relations.Add(relation);
            }
        }

        public void ShowKeys()
        {
            foreach (KeyValuePair<int, string> pair in this.keys)
                Console.WriteLine("{0} {1}", pair.Key, pair.Value);
        }
        public void ShowValues()
        {
            foreach (KeyValuePair<int, string> pair in this.values)
                Console.WriteLine("{0} {1}", pair.Key, pair.Value);
        }
        public void ShowRelations()
        {
            foreach (Relationship pair in this.relations)
                Console.WriteLine("{0} {1}", pair.First, pair.Second);
        }

        #region Database
        //Create DataBase
        //Create Table
        //Create View
        //Create Procedure
        //Create Trigger
        //Select Table
        //Update Database
        //Update Table
        #endregion
    }
}
