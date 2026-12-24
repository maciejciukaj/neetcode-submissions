public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        var map = new Dictionary<string, List<string>>(); 
        foreach(string elem in strs){
            char[] wordAsList = elem.ToCharArray();
            Array.Sort(wordAsList);
            var sortedKey = new string(wordAsList);
            
            if(!map.TryGetValue(sortedKey, out var list)){
                list = new List<string>();
                map[sortedKey] = list; 
            }

            list.Add(elem);

        }
        return new List<List<string>>(map.Values);
    }
}
