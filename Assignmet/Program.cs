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
        #endregion
    }
}