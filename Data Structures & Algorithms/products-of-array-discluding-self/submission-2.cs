public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        var output = new int[nums.Length];
        int left = 1, right = 1;

        for(int i=0; i<nums.Length; i++){
            output[i] = left;
            left *= nums[i];
        }

        for(int i=nums.Length-1; i>=0; i--){
            output[i] *= right;
            right *= nums[i];
        }
        return output;
    }
}
