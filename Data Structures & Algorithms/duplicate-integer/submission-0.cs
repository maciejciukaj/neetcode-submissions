public class Solution {
    public bool hasDuplicate(int[] nums) {
        var map = new Dictionary<int, int>();
        foreach(int elem in nums){
            if(!map.ContainsKey(elem)){
                map.Add(elem, 0);
            }else{
                return true;
            }
        }
        return false;
    }
}