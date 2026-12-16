public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        Dictionary<int,int> seen = new Dictionary<int,int>();
        for(int i = 0; i <nums.Length; i++)
        {
            int res = target - nums[i];
            if(seen.ContainsKey(res))
            {
                return new int[]{seen[res],i};
            }
            seen[nums[i]] = i;
        }
        return new int[]{};
    }
}
