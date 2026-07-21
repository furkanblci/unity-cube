namespace UnityLearn.Progression
{
    /// <summary>
    /// XP → Level → Rütbe hesapları. Level n'den n+1'e geçiş maliyeti
    /// 100 + 50*(n-1) XP: eğri yumuşak başlar, kararlı büyür.
    /// </summary>
    public static class LevelSystem
    {
        public static readonly (int level, string rank)[] Ranks =
        {
            (1,  "Çaylak Küp"),
            (3,  "Kod Çırağı"),
            (5,  "Script Kalfası"),
            (8,  "Prototip Ustası"),
            (12, "Sahne Hakimi"),
            (16, "Motor Mühendisi"),
            (20, "Unity Cube Ustası"),
        };

        /// <summary>Bir sonraki levele geçmek için gereken XP (o levelde).</summary>
        public static int XpToNext(int level) => 100 + 50 * (level - 1);

        public static int LevelFor(int xp)
        {
            var level = 1;
            var remaining = xp;
            while (remaining >= XpToNext(level))
            {
                remaining -= XpToNext(level);
                level++;
            }
            return level;
        }

        /// <summary>Mevcut level içinde biriken XP (ilerleme çubuğu için).</summary>
        public static int XpIntoLevel(int xp)
        {
            var level = 1;
            var remaining = xp;
            while (remaining >= XpToNext(level))
            {
                remaining -= XpToNext(level);
                level++;
            }
            return remaining;
        }

        public static string RankFor(int level)
        {
            var rank = Ranks[0].rank;
            foreach (var (minLevel, name) in Ranks)
                if (level >= minLevel) rank = name;
            return rank;
        }
    }
}
