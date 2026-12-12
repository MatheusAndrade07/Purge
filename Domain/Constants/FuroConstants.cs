using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seltte.Purge.Domain.Constants
{
    public static class FuroConstants
    {
        public static readonly string[] FurosValidos = { "PAR1", "PAR2", "PAR3", "PAR4", "PAR5", "PAR6", "PAR7" };

        public static double ObterRaioBase(string nomeFuro)
        {
            switch (nomeFuro.ToUpper())
            {
                case "PAR1": return 16.0;
                case "PAR2": return 19.5;
                case "PAR3": return 22.5;
                case "PAR4": return 26.0;
                case "PAR5": return 20.0;
                case "PAR6": return 14.9952;
                case "PAR7": return 15.0;
                default: return 0.0;
            }
        }
    }
}
