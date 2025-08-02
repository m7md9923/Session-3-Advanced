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
        
        #endregion
    }
}