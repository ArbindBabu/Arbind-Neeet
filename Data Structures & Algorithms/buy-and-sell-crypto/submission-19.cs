public class Solution {
    public int MaxProfit(int[] prices) {
        
        int i, j;
        int buy = 0;
        int sell = 0;
        int res = 0;

        for(i = 0; i <prices.Length; i++)
        {
            buy = prices[i];
            for(j = i+1; j <prices.Length; j++)
            {
                sell = prices[j];
                res = Math.Max(res, sell - buy);
            }
        }
        return res;
    }
}
