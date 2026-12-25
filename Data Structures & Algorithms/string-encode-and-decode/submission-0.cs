public class Solution {

    public string Encode(IList<string> strs) {
        string result = "";
        foreach(string s in strs){
            result += $"{s.Length}#{s}";
        }
        return result;
    }

    public List<string> Decode(string s) {
        var result = new List<string>();
        for(int i=0;i<s.Length;){
            int hashPosition = s.IndexOf('#', i);
            int wordLength = int.Parse(s.AsSpan(i, hashPosition-i));
            
            result.Add(s.Substring(hashPosition+1, wordLength));
            i = hashPosition + 1 + wordLength;
        }
        return result;
   }
}
