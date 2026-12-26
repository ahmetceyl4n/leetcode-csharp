public class Solution {
    public bool IsAnagram(string s, string t) {
        
        if (s.Length != t.Length) return false;
        
        var sayac = new Dictionary<char, int>();

        foreach (char c in s)
        {
            if (sayac.ContainsKey(c)) sayac[c]++;
            else sayac[c] = 1;
        }

        foreach (char c in t)
        {
            if (!sayac.TryGetValue(c, out int adet) || adet == 0)
                return false;

            sayac[c] = adet - 1;
        }

        return true;

    }
}