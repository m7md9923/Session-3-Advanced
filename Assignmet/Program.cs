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
        
        #endregion
    }
}