using System.Collections.Generic;

namespace CivilEngineersTools
{
    public static class UnitDictionary
    {
        public static List<string> GetUnits()
        {
            return new List<string>
            {
                "м³", "м²", "м", "пог.м", "т", "кг", "шт", "компл", "м²·ч"
            };
        }
    }
}