using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinqqueryExample3
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // Data source
            string[] namesList = { "Bill", "Steve", "James", "Mohan" };
            //===============================
            //LinqSyntax:var query=from objectName/Localvariablename in datasource
            //where condition(where objectName/Localvariablename>2)
            //Select objectName/Localvariablename;
            //================================
            // LINQ Query 
            //Linq can 't interact with datasource directly.
            //it will take one copy of datasource data into object/Localvariablename and
            //then it will apply where condition and select object/Localvariablename;
            var myLinqQuery = from name in namesList
                              where name.Contains('a')
                              select name;
            /*In sqlserver the meaning the above query is 
             * 
             * select * from namesList where name Like '%a%'    (It will fetch 'a' letter  matching records.)
            */
            Console.WriteLine("************'a' letter contain records******************************" );
            // Query execution
            foreach (var name in myLinqQuery)
            {
                Console.WriteLine(name + " ");
            }

            Console.WriteLine("************'starts with j' letter  records******************************");

            // a ltter starts with names we are fetching here. 
            var myLinqQuery2 = from name in namesList
                               where name.StartsWith("J")
                               select name;


            foreach (var name in myLinqQuery2)
            {
                Console.WriteLine(name + " ");
            }
            Console.WriteLine("************'start with j' letter  records by using method syntax linq******************************");

            //Method syntax using fetching the data.
            // Fetch items starting with 'A'
            // LAMDAEXPRESSION SYNTAX:((expression)=>condition)
            var result = namesList.Where(object1 => object1.StartsWith("J")).ToList();
            //.ToList() is used to convert the result into List collection.

            foreach (var name in result)
            {
                Console.WriteLine(name + " ");
            }
            Console.ReadLine();
        }
    }
}
/* output:
 * ************'a' letter contain records******************************
James
Mohan
************'starts with j' letter  records******************************
James
************'start with j' letter  records by using method syntax linq******************************
James
*/