namespace Leetcode292
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("石頭數量");
            int a = int.Parse(Console.ReadLine());
            Console.WriteLine(CanWinNim(a));

            //int a = int.Parse(Console.ReadLine());
            //Console.WriteLine(CanWinNim(a));

            //函式 回傳bool 輸入 int n石頭數量
            //你先拿 一次拿1~3顆石頭
            bool CanWinNim(int n)
            {
                //1.輸入
                // int n石頭數

                //2.處理
                bool willWin;
                int remainder;
                remainder = n % 4;

                if (remainder == 0)
                {
                    willWin = false;
                }
                else
                {
                    willWin = true;
                }

                //3. 輸出
                //判斷最後一回合是否等於4
                bool result;
                result = willWin;
                return result;
            }
        }
    }
}
