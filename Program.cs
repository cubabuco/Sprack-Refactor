using System;

namespace Game_Game
{
    public static class Program
    {
        [STAThread]
        static void Main()
        {
            using (var game = new Sprack.Game1())
                game.Run();
        }
    }
}
