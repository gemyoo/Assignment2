
// Assignment 2 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using System.IO;

namespace Assignment2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Assignment 2 - LINQ Examples");
            
            #region Load Data
            var customersXmlPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Customers.xml");
            var dictionaryPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "dictionary_english.txt");

            // Load XML customers
            var customersDoc = XDocument.Load(customersXmlPath);
            var customers = customersDoc.Descendants("Customer")
                                        .Select(c => new
                                        {
                                            ID = (string)c.Attribute("CustomerID"),
                                            Name = (string)c.Element("CompanyName"),
                                            City = (string)c.Element("City")
                                        }).ToList();

            // Load dictionary words
            var words = File.ReadAllLines(dictionaryPath).ToList();
            #endregion

            #region Example - Element Operators
            Console.WriteLine("First customer: " + customers.First().Name);
            Console.WriteLine("Last word in dictionary: " + words.Last());
            #endregion

            #region Example - Aggregate Operators
            Console.WriteLine("Total customers: " + customers.Count);
            Console.WriteLine("Total words: " + words.Count);
            Console.WriteLine("Longest word length: " + words.Max(w => w.Length));
            #endregion

            #region Example - Set Operators
            var setExample = words.Take(5).Union(words.Skip(5).Take(5));
            Console.WriteLine("Union of first 5 + next 5 words:");
            foreach (var w in setExample) Console.WriteLine(w);
            #endregion

            #region Example - Quantifiers
            Console.WriteLine("Any word with length > 20? " + words.Any(w => w.Length > 20));
            Console.WriteLine("All customers have City? " + customers.All(c => !string.IsNullOrEmpty(c.City)));
            #endregion

            #region Example - Grouping
            var groupByCity = customers.GroupBy(c => c.City);
            foreach (var grp in groupByCity)
            {
                Console.WriteLine("City: " + grp.Key + " Count: " + grp.Count());
            }
            #endregion
        }
    }
}
