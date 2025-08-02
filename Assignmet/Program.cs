using System.Collections;
using System.Text;

namespace Assignmet;

class Program
{
    #region Functions
    
    public static int FirstUniqChar(string s) {
        var freq = new Dictionary<char, int>(s.Length);
        foreach (char c in s) {
            if (freq.ContainsKey(c))
                freq[c]++;
            else
                freq[c] = 1;
        }
        for (int i = 0; i < s.Length; i++) {
            if (freq[s[i]] == 1)
                return i;
        }
        return -1;
    }
    
    
    public static Dictionary<int,int> CountFrequencies(int[] arr) {
        var freq = new Dictionary<int,int>();
        foreach (int x in arr) {
            if (freq.ContainsKey(x))
                freq[x]++;
            else
                freq[x] = 1;
        }
        return freq;
    }

    public static void PrintKeysForValue(Dictionary<string,string> table, string targetValue)
    {
        var matches = table
            .Where(kv => kv.Value == targetValue)
            .Select(kv => kv.Key)
            .ToList();

        if (matches.Count > 0)
        {
            foreach (var key in matches)
                Console.WriteLine(key);
        }
        else
        {
            Console.WriteLine("Key not found");
        }
    }

    public static void PrintKeysWithMaxValue(Dictionary<string,int> table)
    {
        if (table == null || table.Count == 0)
        {
            Console.WriteLine("Key not found");
            return;
        }
        int maxVal = table.Values.Max();
        var maxKeys = table
            .Where(kv => kv.Value == maxVal)
            .Select(kv => kv.Key)
            .ToList();
        foreach (var key in maxKeys)
            Console.WriteLine(key);
    }

    public static IList<IList<string>> GroupAnagrams(string[] strs) {
        var map = new Dictionary<string, List<string>>(strs.Length);
        foreach (var s in strs) {
            int[] counts = new int[26];
            foreach (char c in s)
                counts[c - 'a']++;

            var sb = new StringBuilder();
            for (int i = 0; i < 26; i++) {
                if (counts[i] > 0) {
                    sb.Append((char)('a' + i));
                    sb.Append(counts[i]);
                }
            }
            string key = sb.ToString();

            if (!map.ContainsKey(key))
                map[key] = new List<string>();
            map[key].Add(s);
        }
        var result = new List<IList<string>>(map.Count);
        foreach (var group in map.Values)
            result.Add(group);
        
        return result;
    }

    
    #endregion

    static void Main(string[] args)
    {
        #region ASS

        #region Question 1
        
        // Console.WriteLine(FirstUniqChar("mohamed"));  
        // Console.WriteLine(FirstUniqChar("aliZaki"));  
        // Console.WriteLine(FirstUniqChar("aabbcc"));  
        //
        //

        #endregion
        
        #region Question 2
        
        // int[] nums = {1,2,1,4,2,6,4,8,6,10};
        // Dictionary<int,int> freq = CountFrequencies(nums);
        // foreach (var (key,value) in freq) 
        //     Console.WriteLine($"{key} : {value}");
        // Console.WriteLine();
        
        #endregion

        #region Question 3
        
        // var scores = new Dictionary<string,int> {
        //     ["mohamed"] = 91,
        //     ["ahmed"]   = 87,
        //     ["ali"]  = 95,
        //     ["zaki"]  = 95
        // };
        //
        // PrintKeysWithMaxValue(scores);


        #endregion

        #region Question 4
        
        // var dict = new Dictionary<string,string> {
        //     ["key1"] = "aa",
        //     ["key2"] = "bb",
        //     ["key3"] = "aa"
        // };
        //
        // Console.Write("Enter value to search: ");
        // string target = Console.ReadLine()?.Trim() ?? "";
        //
        // PrintKeysForValue(dict, target);


        #endregion

        #region Question 5
        
        // var input = new[] { "eat", "tea", "tan", "ate", "nat", "bat" };
        // var groups = GroupAnagrams(input);
        //
        // foreach (var group in groups) {
        //     Console.WriteLine($"[{string.Join(", ", group)}]");
        // }

        #endregion

        #region Question 6
        
        StudentRegistry registry = new StudentRegistry();
        
        // registry.AddOrUpdate(102, "Alice");
        // registry.AddOrUpdate(  7, "Bob");
        // registry.AddOrUpdate(215, "Cara");
        //
        // registry.PrintAll();
        //
        // registry.AddOrUpdate(102, "Alicia");
        //
        // int lookup = 102;
        // string name = registry.GetName(lookup);
        // Console.WriteLine(name != null ? $"Student {lookup} is {name}" : $"No student with ID={lookup}");
        //
        // registry.Remove(7);
        // registry.Remove(999);
        //
        // registry.PrintAll();

        #endregion
        
        #region Question 7

        // SortedList<int, string> employees = new()
        // {
        //     [1] = "Ali",
        //     [3] = "Sara",
        //     [2] = "Omar"
        // };
        //
        // foreach (var kv in employees)
        //     Console.WriteLine($"{kv.Key} => {kv.Value}");
        //

        #endregion
        
        #region Question 8

        // List<int> data = new() { 1, 2, 2, 3, 4, 4, 5 };
        // HashSet<int> table = new(data);
        //
        // foreach (int x in table)
        //     Console.WriteLine(x);

        #endregion
        
        #region Question 9

        // Hashtable original = new()
        // {
        //     ["Youssef"] = 1,
        //     ["Ahmed"] = 2,
        //     ["Sayed"] = 3
        // };
        //
        // Hashtable swapped = new();
        // foreach (DictionaryEntry e in original)
        //     swapped[e.Value] = e.Key;
        //
        // foreach (DictionaryEntry e in swapped)
        //     Console.WriteLine($"{e.Key} => {e.Value}");

        #endregion

        #region Question 10

        // HashSet<int> set1 = new() { 1, 2, 3 };
        // HashSet<int> set2 = new() { 3, 4, 5 };
        //
        // set1.UnionWith(set2); 
        //
        // foreach (int x in set1)
        //     Console.WriteLine(x);

        #endregion
        
        #region Question 11

        // Dictionary<string, int> dict = new()
        // {
        //     ["apple"] = 1,
        //     ["animal"] = 2,
        //     ["airport"] = 3,
        //     ["banana"] = 4
        // };
        // char targetChar = 'a';
        // int count = dict.Keys.Count(k => k.StartsWith(targetChar));
        // Console.WriteLine(count);

        #endregion
        
        #region Question 12

        // SortedSet<int> sorted = new() { 1, 3, 5, 7, 10 };
        // int target = 4;
        //
        // List<int> result = sorted.Where(x => x > target).ToList();
        // foreach (int x in result)
        //     Console.WriteLine(x);

        #endregion
        
        #region Question 13
        
        // SortedList<string, int> sl = new()
        // {
        //     ["one"] = 1,
        //     ["two"] = 2,
        //     ["three"] = 3,
        //     ["four"] = 4
        // };
        //
        // foreach (var kv in sl)
        // {
        //     if (kv.Value % 2 == 0)
        //         Console.WriteLine(kv.Key);
        // }
        
        #endregion
        
        
        #endregion
    }
}