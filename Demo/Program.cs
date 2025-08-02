using System.Collections;
using Demo.Dictionary;
using Demo.HashSet;
using Demo.HashTable;
using Demo.SortedSet;
using StringComparer = Demo.SortedDictionary.StringComparer;

namespace Demo;

class Program
{
    static void Main(string[] args)
    {
        #region Demo

        #region Hashtable
        
        // Hashtable phoneBook = new Hashtable(); // double hashing, def initial sz = 3
        //
        // /*
        //  * Load Factor
        //  * Capacity = 10 and loadFactor = 0.75
        //  * the table will resize once it holds more than 7 times (10 *  0.75 = 7.5) ==> rounded down
        //  */
        //
        // Console.WriteLine($"Count ==> {phoneBook.Count}");
        // phoneBook.Add("mohamed", "123");
        // phoneBook.Add("ahmed", "456");
        // phoneBook.Add("ali", "789");
        //
        // foreach (var item in phoneBook)
        //     Console.WriteLine($"{item} ");
        // Console.WriteLine();
        //
        // foreach (DictionaryEntry item in phoneBook)
        //     Console.WriteLine($"{item.Key} ");
        // Console.WriteLine();
        //
        // foreach (DictionaryEntry item in phoneBook)
        //     Console.WriteLine($"{item.Value} ");
        // Console.WriteLine();
        //
        // foreach (object item in phoneBook)
        //     Console.WriteLine($"{item} ");
        // Console.WriteLine();
        //
        // foreach (string item in phoneBook.Keys)
        //     Console.WriteLine($"{item} ");
        // Console.WriteLine();
        //
        // foreach (string item in phoneBook.Values)
        //     Console.WriteLine($"{item} ");
        // Console.WriteLine();
        //
        // Hashtable phoneBook02 = new Hashtable(new StringEqualityComparerNonGeneric())
        // {
        //     {"mohamed", 123},
        //     {"ahmedd" , 456},
        //     {"ali", 789}
        // };
        //phoneBook02.Add("MoHamEd", 123);
        //
        // // Indexer 
        // phoneBook02["mohamed"] = 1234;
        //
        // Console.WriteLine($"num of ali ==> {phoneBook02["ali"]}");
        // Console.WriteLine($"num of amany ==> {phoneBook02["amany"]}"); // return null 
        //
        // // update
        // phoneBook02["ahmed"] = 4567;
        //
        // // Ctor [IEqualityComparer] , [IDictionary] , Capacity 
        // Hashtable temp = new Hashtable()
        // {
        //     {"mohamed", 123},
        //     {"ahmed" , 456},
        // };
        //
        // Hashtable temp2 = new Hashtable(temp);
        //
        // temp2.Remove("ahmed");
        //
        // foreach (var item in temp2)
        //     Console.WriteLine($"{item} ");
        // Console.WriteLine();
        //
        // // Properties
        //
        // Console.WriteLine($"IsFixedSize ==> {phoneBook02.IsFixedSize}"); // if true ==> can not add nor remove to hashtable --> con only modify 
        // Console.WriteLine($"IsReadOnly ==> {phoneBook02.IsReadOnly}"); // if true ==> can not add nor remove nor modify 
        //
        //



        #endregion
        
        #region Dictionary 
        
        // Dictionary<string, int> phoneBook = new Dictionary<string, int>();
        // Console.WriteLine($"count ==> {phoneBook.Count}");
        //
        //
        // phoneBook.Add("mohamed", 123);
        // phoneBook.Add("ahmed", 456);
        // phoneBook.Add("ali", 789);
        //
        // foreach (KeyValuePair<string, int> item in phoneBook)
        //     Console.WriteLine($"{item} ");
        // Console.WriteLine();
        //
        // Dictionary<string, int> phoneBook02 = new(new StringEqualityComparerGeneric())
        // {
        //     ["mohamed"] = 123,
        //     ["ahmed"] = 456,
        //     ["ali"] = 789
        // };
        // //phoneBook02.Add("MoHamEd", 123); // invalid
        //
        // foreach (var item in phoneBook02)
        //     Console.WriteLine($"{item} ");
        // Console.WriteLine();    
        //
        // foreach (var item in phoneBook02)
        //     Console.WriteLine($"{item.Key} ");
        // Console.WriteLine();
        //
        // foreach (var item in phoneBook02)
        //     Console.WriteLine($"{item.Value} ");
        // Console.WriteLine();
        //
        //
        // foreach (int item in phoneBook02.Values)
        //     Console.WriteLine($"{item} ");
        // Console.WriteLine();
        //
        // bool res = phoneBook02.TryGetValue("ahmed", out int value);
        // Console.WriteLine($"res");
        // Console.WriteLine($"ahmed ==> {value}");
        //
        // bool res2 = phoneBook02.TryAdd("amany", 1000);
        // Console.WriteLine($"res2");
        // Console.WriteLine($"amany ==> {phoneBook02["amany"]}");
        //
        // // ContainsKey , ContainsVlaue
        //
        // if (!phoneBook02.ContainsKey("mohamed"))
        // {
        //     phoneBook02["mohamed"] = 123;
        // }
        //
        // phoneBook02.ContainsValue(123);
        //
        // // remove
        // phoneBook02.Remove("ahmed");
        // Console.WriteLine("after remove : ");
        //
        // foreach (var item in phoneBook02)
        //     Console.WriteLine($"{item} ");
        // Console.WriteLine(); 
        //
        // phoneBook02.Remove("mohamed" , out int val);
        // Console.WriteLine($"value ==> {val}");
        //
        //
        // Employee emp1 =  new Employee(10 , "mohamed" , 1000);
        // Employee emp2 =  new Employee(20 , "ahmed" , 2000);
        // Employee emp3 =  new Employee(30 , "ali" , 3000);
        // Employee emp4 =  new Employee(10 , "zaki" , 4000);
        //
        // Dictionary<Employee, int> employss = new()
        // {
        //     [emp1] = 1,
        //     [emp2] = 2,  
        //     [emp3] = 3,
        //     [emp4] = 4,
        // };
        //
        //
        // foreach (var item in employss)
        //     Console.WriteLine($"{item.Key} ");
        // Console.WriteLine();
        //

        #endregion

        #region SortedDictionary
        
        // based on BST
        // soreted based on key asc [default]
        // Op O(log n)

        // SortedDictionary<string, int> phoneBook = new(new Demo.SortedDictionary.StringComparer())
        // {
        //     {"mohamed" , 111},
        //     {"ahmed" , 222},
        //     {"ali" , 333},
        //     {"zaki" , 444},
        // };
        // foreach (KeyValuePair<string ,int> item in phoneBook)
        //     Console.WriteLine($"{item} ");
        // Console.WriteLine();
        //
        // SortedDictionary<Employee, int> employees = new()
        // {
        //     { new Employee(10, "mohamed", 1000), 1 },
        //     { new Employee(20, "ahmed", 2000), 2 },
        //     { new Employee(30, "ali", 3000), 3 },
        //     { new Employee(10, "zaki", 4000), 4 }
        // };
        //
        // foreach (KeyValuePair<Employee, int> item in employees)
        //     Console.WriteLine($"{item.Key} ");
        // Console.WriteLine();
        //
        //
        // employees.Remove(new Employee(10, "mohamed", 1000));
        // employees.Remove(new Employee(20, "ahmed", 2000) , out int val);
        // Console.WriteLine($"value ==> {val}");
        //
        

        #endregion

        #region SortedList

        // SortedList<string, int> phoneBook = new(new StringComparer())
        // {
        //     {"mohamed" , 123},
        //     {"ahmed" , 456},
        //     {"ali" , 789},
        //     {"zaki" , 999}
        // };
        //
        // SortedList<Employee, int> employees = new SortedList<Employee, int>()
        // {
        //     { new Employee(10, "mohamed", 1000), 1 },
        //     { new Employee(20, "ahmed", 2000), 2 },
        //     { new Employee(30, "ali", 3000), 3 }
        // };
        //
        // foreach (Employee employee in employees.Keys)
        //     Console.WriteLine($"{employee} ");
        // Console.WriteLine();
        //
        // // Index 
        // // [Get Val At index], [Get Key At Index], [Set Val At Index]
        //
        // phoneBook.GetValueAtIndex(1);
        // phoneBook.SetValueAtIndex(1 , 1000);
        //
        // Dictionary<string, int> tempDic = new Dictionary<string, int>()
        // {
        //     ["Mariam"] = 123,
        //     ["Samar"] = 456,
        //     ["Ahmed"] = 789,
        //     ["Zaki"] = 1000
        // };
        //
        // phoneBook = new SortedList<string, int>(tempDic);
        //
        // foreach (KeyValuePair<string, int> item in phoneBook)
        // {
        //     Console.Write($"{item.Key} ==> ");
        //     Console.WriteLine($"{item.Value} ");
        // }
        //
        // Console.WriteLine();
        //
        #endregion

        #region HashSet

        // HashSet<string> names = new HashSet<string>(new StringEqualityComparerGeneric());
        // Console.WriteLine($"Count ==> {names.Count} , Capacity ==> {names.Capacity} ");
        // names.Add("mohamed");
        // Console.WriteLine($"Count ==> {names.Count} , Capacity ==> {names.Capacity} ");
        // names.Add("ahmed"); 
        // names.Add("ali");
        // names.Add("zaki");
        // Console.WriteLine($"Count ==> {names.Count} , Capacity ==> {names.Capacity} ");
        // names.Add("zaki"); // not added but not throw exception
        //
        // foreach(string name in names)
        //     Console.WriteLine($"{name} ");
        // Console.WriteLine();
        //
        // HashSet<Employee> employees = new HashSet<Employee>();
        // employees.Add(new Employee(10, "mohamed", 1000));
        // employees.Add(new Employee(20, "ahmed", 2000));
        // employees.Add(new Employee(30, "ali", 3000));
        // employees.Add(new Employee(10, "zaki", 4000));
        // employees.Add(new Employee(10, "mohamed", 1000));
        //
        // foreach(Employee employee in employees)
        //     Console.WriteLine($"{employee} ");
        // Console.WriteLine();
        //
        // HashSet<Car> cars = new HashSet<Car>();
        // cars.Add(new Car(10, "BMW", 1000)); 
        // cars.Add(new Car(20, "Audi", 2000));
        // cars.Add(new Car(20, "Audi", 2000));
        // cars.Add(new Car(10, "BMW", 1000));
        //
        // foreach(var car in cars)
        //     Console.WriteLine($"{car} ");
        // Console.WriteLine();
        //
        //
        // // ISet<T>
        //
        // HashSet<int> numbers01 = [1, 2, 3, 4, 5];
        // HashSet<int> numbers02 = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
        // numbers01.Add(100);
        //
        // Console.WriteLine($"numbers01");
        // foreach (int number in numbers01)
        //     Console.WriteLine($"{number} ");
        // Console.WriteLine();
        //
        // Console.WriteLine($"numbers02");
        // foreach (int number in numbers02)
        //     Console.WriteLine($"{number} ");
        // Console.WriteLine();
        //
        // numbers01.UnionWith(numbers02); // concate together without duplicates
        //
        // numbers01.IntersectWith(numbers02); // intersection
        //
        // numbers01.ExceptWith(numbers02); // difference
        //
        // numbers01.SymmetricExceptWith(numbers02); // symmetric difference
        //
        // bool res = numbers01.SetEquals(numbers02); // true or false
        //
        // Console.WriteLine($"res ==> {res}");
        //
        // numbers01.IsProperSubsetOf(numbers02);
        // numbers01.IsProperSupersetOf(numbers02); 
        // numbers01.IsSubsetOf(numbers02); 
        // numbers01.IsSupersetOf(numbers02); 
        //
        // numbers01.Overlaps(numbers02);
        //
        //



        #endregion

        #region SortedSet
        //
        // SortedSet<int> numbers = new SortedSet<int>(new IntComparer());
        // numbers.Add(10);
        // numbers.Add(20);    
        // numbers.Add(8);
        // numbers.Add(5);
        // numbers.Add(15);
        //
        // foreach (int number in numbers)
        //     Console.WriteLine($"{number} ");
        // Console.WriteLine();
        //
        // List<int> reverednumbers =  numbers.Reverse().ToList();
        //
        // foreach (int number in reverednumbers)
        //     Console.WriteLine($"{number} ");
        // Console.WriteLine();
        //
        // // Max , Min Props
        //
        // int max = numbers.Max;
        // int min = numbers.Min;
        // Console.WriteLine($"max ==> {max}");
        // Console.WriteLine($"min ==> {min}");
        // Console.WriteLine();
        //
        // SortedSet<int> rangedNums = numbers.GetViewBetween(10 , 20);
        //
        // foreach (int number in rangedNums)
        //     Console.WriteLine($"{number} ");
        // Console.WriteLine();
        //
        //
        // SortedSet<Car> cars = new()
        // {
        //     new Car(10, "BMW", 1000),
        //     new Car(20, "Audi", 2000),
        //     new Car(20, "Audi", 2000),
        //     new Car(10, "BMW", 500)
        // };
        //
        // foreach (var car in cars)
        //     Console.WriteLine($"{car} ");
        // Console.WriteLine();
        //
        // Car? mn = cars.Min;
        // Car? mx = cars.Max;
        //
        // Console.WriteLine($"Min Car ==> {mn}"); // mn speed
        // Console.WriteLine($"Max Car ==> {mx}");  // mx speed
        // Console.WriteLine();
        //
        //
        // SortedSet<Car> rangedCars = cars.GetViewBetween(new Car(10, "BMW", 1000), new Car(20, "Audi", 2000));
        //
        // foreach (var car in rangedCars)
        //     Console.WriteLine($"{car} ");
        // Console.WriteLine();
        //

        #endregion

        #endregion
    }
}