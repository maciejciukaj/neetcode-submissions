public class Solution {
    public bool IsValidSudoku(char[][] board) {
        var rows = new HashSet<char>[9];
        var cols = new HashSet<char>[9];
        var squares = new HashSet<char>[9];

        for(int i=0;i<9;i++){
            rows[i] = new HashSet<char>();
            cols[i] = new HashSet<char>();
            squares[i] = new HashSet<char>();
        }

        for(int i=0;i<9;i++){
            for(int j=0;j<9;j++){
                char value = board[i][j];
                if(board[i][j] == '.'){
                    continue;
                }

                int squareIndex = (i / 3) * 3 + (j / 3);

                if(!rows[i].Add(value) || !cols[j].Add(value) || !squares[squareIndex].Add(value)){
                    return false;
                }
            }
        }
        return true;
    }
}
