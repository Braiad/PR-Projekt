using GenshinOptimizer.Models;

namespace GenshinOptimizer.Services
{
    /// <summary>
    /// Calculates recommended weapon + artifact set combination for a character
    /// based on element synergy and chosen priority stat.
    /// </summary>
    public static class OptimizerService
    {
        // ── Priority options ─────────────────────────────────────────
        public const string PrioritaBurst  = "Elemental Burst DMG";
        public const string PrioritaCrit   = "CRIT Rate / DMG";
        public const string PrioritaER     = "Energy Recharge";
        public const string PrioritaReakce = "Elemental Reactions";

        // ── Base stat estimates by weapon type ───────────────────────
        private static readonly Dictionary<string, (double baseAtk, double subStat)> WeaponBaseStats = new()
        {
            ["Sword"]    = (46, 0.12),
            ["Claymore"] = (48, 0.10),
            ["Polearm"]  = (48, 0.12),
            ["Bow"]      = (46, 0.10),
            ["Catalyst"] = (42, 0.14),
        };

        // ── Set bonuses as DMG multiplier ────────────────────────────
        private static readonly Dictionary<string, double> SetDmgBonus = new()
        {
            ["Emblem of Severed Fate"]            = 0.18,
            ["Crimson Witch of Flames"]            = 0.22,
            ["Blizzard Strayer"]                   = 0.20,
            ["Thundering Fury"]                    = 0.15,
            ["Viridescent Venerer"]                = 0.16,
            ["Marechaussee Hunter"]                = 0.18,
            ["Husk of Opulent Dreams"]             = 0.17,
            ["Golden Troupe"]                      = 0.14,
            ["Deepwood Memories"]                  = 0.13,
            ["Gilded Dreams"]                      = 0.14,
            ["Noblesse Oblige"]                    = 0.12,
            ["Pale Flame"]                         = 0.16,
            ["Flower of Paradise Lost"]            = 0.20,
            ["Wanderer's Troupe"]                  = 0.13,
            ["Tenacity of the Millelith"]          = 0.08,
            ["Maiden Beloved"]                     = 0.06,
            ["Vourukasha's Glow"]                  = 0.15,
            ["Fragment of Harmonic Whimsy"]        = 0.15,
            ["Nighttime Whispers in the Echoing Woods"] = 0.16,
            ["Scroll of the Hero of Cinder City"]  = 0.14,
        };

        // ── Best sets by element ──────────────────────────────────────
        private static readonly Dictionary<string, List<string>> ElementBestSet = new()
        {
            ["Pyro"]    = ["Crimson Witch of Flames", "Fragment of Harmonic Whimsy", "Emblem of Severed Fate"],
            ["Hydro"]   = ["Marechaussee Hunter", "Emblem of Severed Fate", "Noblesse Oblige"],
            ["Cryo"]    = ["Blizzard Strayer", "Marechaussee Hunter", "Pale Flame"],
            ["Electro"] = ["Thundering Fury", "Emblem of Severed Fate", "Golden Troupe"],
            ["Anemo"]   = ["Viridescent Venerer", "Golden Troupe", "Wanderer's Troupe"],
            ["Geo"]     = ["Husk of Opulent Dreams", "Nighttime Whispers in the Echoing Woods", "Noblesse Oblige"],
            ["Dendro"]  = ["Deepwood Memories", "Gilded Dreams", "Flower of Paradise Lost"],
        };

        // ── Best sets by priority ────────────────────────────────────
        private static readonly Dictionary<string, List<string>> PriorityBestSet = new()
        {
            [PrioritaBurst]  = ["Emblem of Severed Fate", "Noblesse Oblige", "Golden Troupe"],
            [PrioritaCrit]   = ["Marechaussee Hunter", "Pale Flame", "Blizzard Strayer"],
            [PrioritaER]     = ["Emblem of Severed Fate", "Tenacity of the Millelith", "Noblesse Oblige"],
            [PrioritaReakce] = ["Gilded Dreams", "Flower of Paradise Lost", "Deepwood Memories"],
        };

        // ════════════════════════════════════════════════════════════
        public static OptimalizaceVysledek Optimalizuj(
            Postava postava,
            List<Zbran> dostupneZbrane,
            List<ArtefaktovySet> dostupneSety,
            string priorita)
        {
            // 1. Find best weapon ──────────────────────────────────────
            var vhodneZbrane = dostupneZbrane
                .Where(z => z.Typ == postava.ZbranTyp)
                .ToList();

            Zbran? bestZbran = null;
            double bestZbranScore = -1;

            foreach (var z in vhodneZbrane)
            {
                double score = z.Vzacnost * 20 + z.LvlZbrane * 0.1;

                // Bonus for ER weapons on Burst priority
                if (priorita == PrioritaBurst && IsERWeapon(z.Nazev))
                    score += 30;
                if (priorita == PrioritaER && IsERWeapon(z.Nazev))
                    score += 40;
                if (priorita == PrioritaCrit && IsCritWeapon(z.Nazev))
                    score += 25;

                if (score > bestZbranScore)
                {
                    bestZbranScore = score;
                    bestZbran = z;
                }
            }

            // 2. Find best artifact set ───────────────────────────────
            var preferredSets = GetPreferredSets(postava.Element, priorita);

            ArtefaktovySet? bestSet = null;
            double bestSetBonus = 0;

            foreach (var preferred in preferredSets)
            {
                var found = dostupneSety.FirstOrDefault(s =>
                    s.Nazev.Equals(preferred, StringComparison.OrdinalIgnoreCase));
                if (found != null)
                {
                    bestSet = found;
                    SetDmgBonus.TryGetValue(found.Nazev, out bestSetBonus);
                    break;
                }
            }

            // Fallback: highest bonus available
            if (bestSet == null)
            {
                foreach (var s in dostupneSety)
                {
                    if (SetDmgBonus.TryGetValue(s.Nazev, out double bonus) && bonus > bestSetBonus)
                    {
                        bestSetBonus = bonus;
                        bestSet = s;
                    }
                }
            }

            // 3. Compute estimated stats ──────────────────────────────
            WeaponBaseStats.TryGetValue(postava.ZbranTyp, out var wStats);
            double baseAtk  = bestZbran != null ? wStats.baseAtk + (bestZbran.LvlZbrane * 3.8) : 800;
            double erBonus  = (bestZbran != null && IsERWeapon(bestZbran.Nazev)) ? 0.55 : 0.32;
            double critRate = (bestZbran != null && IsCritWeapon(bestZbran.Nazev)) ? 0.65 : 0.55;
            double critDmg  = 1.40;

            if (priorita == PrioritaER)     erBonus  += 0.20;
            if (priorita == PrioritaCrit)   critRate += 0.10;
            if (priorita == PrioritaBurst)  erBonus  += 0.15;

            double dmgMultiplier = 1.0 + bestSetBonus;
            double estimatedDmg  = baseAtk * dmgMultiplier * (1 + critRate * critDmg);

            // 4. Build comparison list ────────────────────────────────
            var comparisons = new List<SetPorovnani>();
            foreach (var s in dostupneSety.Take(5))
            {
                SetDmgBonus.TryGetValue(s.Nazev, out double b);
                comparisons.Add(new SetPorovnani
                {
                    SetNazev    = s.Nazev,
                    DmgBonus    = b,
                    JeDoporuceny= bestSet != null && s.Id == bestSet.Id
                });
            }
            comparisons = comparisons.OrderByDescending(c => c.DmgBonus).ToList();

            // 5. Build explanation ────────────────────────────────────
            string vysv = BuildExplanation(postava, bestZbran, bestSet, priorita, erBonus, critRate);

            return new OptimalizaceVysledek
            {
                DoporucenaZbran  = bestZbran,
                DoporucenySety   = bestSet,
                OdhadovaneDmg    = Math.Round(estimatedDmg),
                VysledneER       = Math.Round(erBonus * 100, 1),
                VysledneCritRate = Math.Round(critRate * 100, 1),
                VysledneCritDmg  = Math.Round(critDmg * 100, 1),
                Vysvetleni       = vysv,
                Porovnani        = comparisons
            };
        }

        // ── Helpers ──────────────────────────────────────────────────
        private static List<string> GetPreferredSets(string element, string priorita)
        {
            var result = new List<string>();
            if (PriorityBestSet.TryGetValue(priorita, out var prio))
                result.AddRange(prio);
            if (ElementBestSet.TryGetValue(element, out var elem))
                result.AddRange(elem);
            return result.Distinct().ToList();
        }

        private static bool IsERWeapon(string nazev) =>
            nazev.Contains("Engulfing") || nazev.Contains("Favonius") ||
            nazev.Contains("Catch") || nazev.Contains("Skyward") ||
            nazev.Contains("Sacrificial");

        private static bool IsCritWeapon(string nazev) =>
            nazev.Contains("Jade Cutter") || nazev.Contains("Mistsplitter") ||
            nazev.Contains("Hunter") || nazev.Contains("Polar Star") ||
            nazev.Contains("Homa");

        private static string BuildExplanation(Postava p, Zbran? z, ArtefaktovySet? s,
                                                string priorita, double er, double crit)
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"Postava {p.Jmeno} ({p.Element}, {p.Role}) — priorita: {priorita}");
            sb.AppendLine();

            if (z != null)
                sb.AppendLine($"Zbraň: {z.Nazev} ({z.Stars}) zvolena kvůli " +
                    (IsERWeapon(z.Nazev) ? "vysokému Energy Recharge bonusu."
                   : IsCritWeapon(z.Nazev) ? "CRIT bonusu."
                   : "celkovému ATK výstupu."));

            if (s != null)
            {
                sb.AppendLine($"Set: {s.Nazev}");
                if (s.Bonus2ks != null) sb.AppendLine($"  2× {s.Bonus2ks}");
                if (s.Bonus4ks != null) sb.AppendLine($"  4× {s.Bonus4ks}");
            }

            sb.AppendLine();
            sb.AppendLine($"Odhadované stats: ER {er * 100:F0}% | CRIT {crit * 100:F0}%/{124}%");
            return sb.ToString();
        }
    }
}
