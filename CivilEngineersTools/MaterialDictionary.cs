using System.Collections.Generic;

namespace CivilEngineersTools
{
    public static class MaterialDictionary
    {
        public static List<string> GetCommonMaterials()
        {
            return new List<string>
            {
                "Песок", "Щебень фр.20-40", "Гравий", "Цемент М500",
                "Вода", "Грунт", "Керамзит", "Торф"
            };
        }

        // Серверные материалы (из БД)
        public static List<string> GetServerMaterials()
        {
            return new List<string>(); // Загружаем из БД при необходимости
        }
    }
}