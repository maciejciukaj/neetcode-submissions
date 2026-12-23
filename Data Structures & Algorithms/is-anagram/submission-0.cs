public class Solution {
    public bool IsAnagram(string s, string t) {
        if(s.Length != t.Length){
            return false;
        }

        var map = new Dictionary<char, int>();
        for(int i=0;i <s.Length; i++){
            if(!map.ContainsKey(s[i])){
                map.Add(s[i], 1);
            }else{
                map[s[i]]++;
            }

            if(!map.ContainsKey(t[i])){
                map.Add(t[i], -1);
            }else{
                map[t[i]]--;
            }
        }

        foreach(var elem in map.Values){
            if(elem != 0){
                return false;
            }
        }
        return true;
    }
}
