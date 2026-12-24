public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        var map = new Dictionary<int, int>();
        foreach (int elem in nums) {
            if (!map.TryGetValue(elem, out int val)) {
                map[elem] = 1;
            } else {
                map[elem]++;
            }
        }

        var bucket = new List<int>[nums.Length + 1];
        foreach (var pair in map) {
            int count = pair.Value;
            bucket[count] ??= new List<int>();
            bucket[count].Add(pair.Key);
        }

        var result = new int[k];
        int index = 0;
        for (int i = bucket.Length - 1; i >= 0; i--) {
            if (bucket[i] is null) {
                continue;
            }
            foreach (int digit in bucket[i]) {
                result[index] = digit;
                if (index+1 == k) {
                    return result;
                }else{
                    index++;
                }
            }
        }
        return result;
    }
}