public class Solution {
    public int LongestConsecutive(int[] nums) {
        var set = new HashSet<int>(nums);
        int maxSeq = 0;
        foreach(int elem in set){
            if(set.Contains(elem-1)){
                continue;
            }
            int counter = 1;
            int current = elem;
            while(set.Contains(current+1)){
                counter++;
                current++;
            }
            if(counter>maxSeq){
                maxSeq=counter;
            }
        }
        return maxSeq;
    }
}
