using CrystalSiege;
using System;

namespace CrystalSiege
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            using (var game = new GameMain())
                game.Run();
        }
    }
}
