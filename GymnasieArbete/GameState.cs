using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymnasieArbete;

namespace GymnasieArbete
{
    public static class GameState
    {
        public static bool Level1Klar = false;
        public static bool Level2Klar = false;
        public static bool Level3Klar = false;
        public static bool Level4Klar = false;
        public static bool Level5Klar = false;

        public static bool SpeletKlarat = false;   
        public static bool VisaGenvägar = false;

        // Poängsystem
        public static int Score = 0;
    }
}

