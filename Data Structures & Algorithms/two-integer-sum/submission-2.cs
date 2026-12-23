public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        var map = new Dictionary<int, int>();
        for(int i=0; i<nums.Length; i++){
            var desired = target - nums[i];
            if(map.TryGetValue(desired, out int index)){
                return [index, i];
            }
            map.TryAdd(nums[i], i);
        }
        return [];
    }
}
