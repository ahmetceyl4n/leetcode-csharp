public class Solution {
    public int FirstUniqChar(string s) {
        
        var sayac = new Dictionary<char,int>();

        foreach(char c in s)
        {
            if(sayac.ContainsKey(c)) sayac[c]++;
            else sayac[c] = 1;
        }

        for(int i = 0; i < s.Length; i++)
        {
            if(sayac[s[i]] ==1) return i;
        }

        return -1;
    }
}