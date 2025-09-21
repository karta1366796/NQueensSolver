using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        int n = 8;
        if (args.Length > 0 && int.TryParse(args[0], out var parsed))
            n = parsed;

        var solutions = SolveNQueens(n);

        Console.WriteLine($"N = {n}");
        Console.WriteLine($"Total solutions: {solutions.Count}");
        Console.WriteLine(new string('-', 24));

        for (int i = 0; i < solutions.Count; i++)
        {
            Console.WriteLine($"// Solution {i + 1}");
            foreach (var row in solutions[i])
                Console.WriteLine(row);
            Console.WriteLine(); // 結果之間分行
        }
    }

    // 回傳每個棋盤為一個 string[]（每列一行），'Q' 表皇后、'.' 表空格
    public static List<string[]> SolveNQueens(int n)
    {
        var results = new List<string[]>();

        // cols: 已佔用的欄
        var cols = new HashSet<int>();
        // diag1: "\" 對角線 (r - c)
        var diag1 = new HashSet<int>();
        // diag2: "/" 對角線 (r + c)
        var diag2 = new HashSet<int>();

        // 用來組裝棋盤：board[r] = 該列皇后所在欄位
        var board = new int[n];
        Array.Fill(board, -1);

        void Backtrack(int row)
        {
            if (row == n)
            {
                // 轉成字串棋盤
                var grid = new string[n];
                for (int r = 0; r < n; r++)
                {
                    var line = new char[n];
                    for (int c = 0; c < n; c++)
                        line[c] = (board[r] == c) ? 'Q' : '.';
                    grid[r] = new string(line);
                }
                results.Add(grid);
                return;
            }

            for (int c = 0; c < n; c++)
            {
                int d1 = row - c;
                int d2 = row + c;
                if (cols.Contains(c) || diag1.Contains(d1) || diag2.Contains(d2))
                    continue;

                // 放皇后
                board[row] = c;
                cols.Add(c);
                diag1.Add(d1);
                diag2.Add(d2);

                Backtrack(row + 1);

                // 撤銷
                board[row] = -1;
                cols.Remove(c);
                diag1.Remove(d1);
                diag2.Remove(d2);
            }
        }

        Backtrack(0);
        return results;
    }
}
