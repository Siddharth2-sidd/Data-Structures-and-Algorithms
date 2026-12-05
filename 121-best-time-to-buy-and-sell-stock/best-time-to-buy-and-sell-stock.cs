public class Solution {
    public int MaxProfit(int[] prices) {

        int buy = prices[0];
        int maxProfit = 0;
        for(int i=1; i<prices.Length; i++){
            maxProfit = Math.Max(maxProfit,(prices[i]-buy));
            if(buy > prices[i]){
                buy = prices[i];
            }
        }
        return maxProfit;
    }
}