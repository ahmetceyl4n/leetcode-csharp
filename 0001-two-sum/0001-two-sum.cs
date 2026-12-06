public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        var gorduklerim = new Dictionary<int,int>();

        for (int i = 0 ; i < nums.Length; i++)
        {
            int x = nums[i];
            int aranan = target - x;

            if(gorduklerim.TryGetValue(aranan,out int eskiIndeks))
                return new int[] {eskiIndeks, i};

            gorduklerim[x] = i;    
        }
        
        return new int[0];
        
    }
}