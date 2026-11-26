using System;
using System.Collections.Generic;
using UnityEngine;

namespace TilkayoRun
{
    public enum Accessory
    {
        None, Glasses, Sunglasses, PartyHat, Bow, TopHat, WizardHat, Horns,
        Crown, Halo, Headphones, CowboyHat, PirateHat, Headband,
        LeafCrown, FrostCrown, DemonWings, AngelWings, CyberVisor, SamuraiHelmet, PhoenixWings, MythicHalo
    }

    public enum AuraKind
    {
        None, Sparkle, Fire, Snow, Ghost, Neon, Gold, Rainbow,
        Lightning, Sakura, Void, Starlight, Cyber
    }

    /// <summary>Скин = перекраска спрайта + контур + 3D-аксессуар + аура частиц.</summary>
    public class SkinDef
    {
        public int id;
        public string name;
        public Rarity rarity;
        public float hue;
        public float sat = 1f;
        public float bright = 1f;
        public Color tint = Color.white;
        public float alpha = 1f;
        public bool rainbow;
        public Color outline = new Color(0, 0, 0, 0);
        public Accessory accessory;
        public Color accColor = Color.white;
        public AuraKind aura;
        public Color auraColor = Color.white;
    }

    public class CaseDef
    {
        public string name;
        public string subtitle;
        public int price;
        public float[] chance;     // [Common, Uncommon, Rare, Legendary, Mythic]
        public Color color;
    }

    public static class SkinDatabase
    {
        public static readonly List<SkinDef> All = new List<SkinDef>();
        public static readonly CaseDef[] Cases;

        static Color C(string hex)
        {
            Color c;
            if (!ColorUtility.TryParseHtmlString(hex, out c)) c = Color.white;
            return c;
        }

        static SkinDef Add(string name, Rarity r, float hue, float sat, float bright, string tint,
            Accessory acc = Accessory.None, string accColor = "#ffffff", AuraKind aura = AuraKind.None, string auraColor = "#ffffff", string outlineHex = null)
        {
            var s = new SkinDef
            {
                id = All.Count, name = name, rarity = r, hue = hue, sat = sat, bright = bright,
                tint = C(tint), accessory = acc, accColor = C(accColor), aura = aura, auraColor = C(auraColor)
            };
            if (!string.IsNullOrEmpty(outlineHex)) s.outline = C(outlineHex);
            All.Add(s);
            return s;
        }

        static SkinDatabase()
        {
            // ---------- Обычные ----------
            Add("Классический Тилкайо", Rarity.Common, 0, 1f, 1f, "#ffffff");
            Add("Рыжий закат", Rarity.Common, -6, 1.45f, 1.05f, "#fff0dd");
            Add("Лесной мох", Rarity.Common, 75, 1.1f, 0.95f, "#ffffff");
            Add("Снежок", Rarity.Common, 0, 0.12f, 1.5f, "#f4f8ff");
            Add("Уголёк", Rarity.Common, 0, 0.25f, 0.5f, "#ffffff");
            Add("Лазурный", Rarity.Common, 175, 1.2f, 1.05f, "#ffffff");
            Add("Малина", Rarity.Common, -55, 1.3f, 1f, "#ffffff");
            Add("Песчаный", Rarity.Common, 5, 0.55f, 1.3f, "#fff4d6");
            Add("Снежный барс", Rarity.Common, 195, 0.25f, 1.42f, "#e6f4ff");
            Add("Пепельный", Rarity.Common, -10, 0.35f, 0.65f, "#ffd8d0");

            // ---------- Необычные ----------
            Add("Очкарик", Rarity.Uncommon, 0, 1f, 1f, "#ffffff", Accessory.Glasses, "#2b2b33");
            Add("Именинник", Rarity.Uncommon, 28, 1.2f, 1.05f, "#ffffff", Accessory.PartyHat, "#ff4fa0");
            Add("Модник", Rarity.Uncommon, -22, 1.2f, 1f, "#ffffff", Accessory.Bow, "#e0243c");
            Add("Меломан", Rarity.Uncommon, 120, 1.1f, 1f, "#ffffff", Accessory.Headphones, "#ff7a1a");
            Add("Мятный франт", Rarity.Uncommon, 100, 0.9f, 1.25f, "#d8fff0", Accessory.Sunglasses, "#101018");
            Add("Ковбой", Rarity.Uncommon, 0, 1.1f, 1f, "#ffffff", Accessory.CowboyHat, "#8a5a2b");
            // Тематические необычные
            Add("Лесной дух", Rarity.Uncommon, 80, 1.15f, 1.05f, "#d8ffd8", Accessory.LeafCrown, "#4cd964", AuraKind.Sparkle, "#9dffb0");
            Add("Снеговик", Rarity.Uncommon, 0, 0.08f, 1.55f, "#ffffff", Accessory.TopHat, "#1c2840", AuraKind.Snow, "#e0f6ff");
            Add("Бесёнок", Rarity.Uncommon, -30, 1.55f, 0.95f, "#ff9a8a", Accessory.Horns, "#4a080c", AuraKind.Fire, "#ff6820");
            Add("Облачный пушистик", Rarity.Uncommon, 190, 0.2f, 1.5f, "#fff9ec", Accessory.Halo, "#ffe98a", AuraKind.Sparkle, "#fff6c8");
            Add("Уличный рейсер", Rarity.Uncommon, -95, 1.25f, 0.95f, "#d8c8ff", Accessory.Sunglasses, "#ff30c0", AuraKind.Neon, "#b040ff");

            // ---------- Редкие ----------
            Add("Джентльмен", Rarity.Rare, 0, 0.8f, 1f, "#ffffff", Accessory.TopHat, "#1a1a22");
            Add("Маг Леса", Rarity.Rare, -100, 1.2f, 1f, "#ffffff", Accessory.WizardHat, "#5b3fd0", AuraKind.Sparkle, "#c89bff");
            Add("Пират", Rarity.Rare, 0, 0.8f, 0.9f, "#ffffff", Accessory.PirateHat, "#16161c");
            Add("Ниндзя", Rarity.Rare, 0, 0.3f, 0.42f, "#ffffff", Accessory.Headband, "#e02030");
            Add("Светлячок", Rarity.Rare, 62, 1.2f, 1.25f, "#fff7b0", Accessory.None, "#ffffff", AuraKind.Sparkle, "#f4ff7a", "#f7ff5a70");
            // Тематические редкие
            Add("Дриада", Rarity.Rare, 95, 1.25f, 1.1f, "#e2ffda", Accessory.LeafCrown, "#ff9ad5", AuraKind.Sakura, "#ffb8e8", "#6eff9a60");
            Add("Морозный дух", Rarity.Rare, 180, 0.7f, 1.38f, "#d5f4ff", Accessory.FrostCrown, "#70e8ff", AuraKind.Snow, "#d8f4ff", "#6fe0ff80");
            Add("Инферно", Rarity.Rare, -24, 1.85f, 1.1f, "#ff8040", Accessory.DemonWings, "#7a0f18", AuraKind.Fire, "#ff6010", "#ff3a1a90");
            Add("Серафим", Rarity.Rare, 15, 0.35f, 1.5f, "#fff8e0", Accessory.AngelWings, "#ffe890", AuraKind.Gold, "#ffe890", "#fff2a080");
            Add("Кибер-Тилкайо", Rarity.Rare, 165, 1.4f, 1.1f, "#90f5ff", Accessory.CyberVisor, "#00f0ff", AuraKind.Cyber, "#00f0ff", "#00d8ff90");

            // ---------- Легендарные ----------
            Add("Король Леса", Rarity.Legendary, 22, 1.7f, 1.2f, "#ffe9a0", Accessory.Crown, "#ffcc1a", AuraKind.Gold, "#ffd84a", "#ffc21a90");
            Add("Призрак", Rarity.Legendary, 180, 0.3f, 1.4f, "#bfeeff", Accessory.None, "#ffffff", AuraKind.Ghost, "#a8f0ff", "#7be8ff80").alpha = 0.62f;
            var rb = Add("Радуга", Rarity.Legendary, 0, 1.6f, 1.2f, "#ffffff", Accessory.PartyHat, "#ffffff", AuraKind.Rainbow, "#ffffff", "#ffffff60");
            rb.rainbow = true;
            // Тематические легендарные
            Add("Ледяной император", Rarity.Legendary, 185, 0.9f, 1.45f, "#c8f0ff", Accessory.FrostCrown, "#e0faff", AuraKind.Lightning, "#70e8ff", "#60d8ffcc");
            Add("Повелитель Бездны", Rarity.Legendary, -35, 1.9f, 0.95f, "#ff5530", Accessory.DemonWings, "#ff3010", AuraKind.Void, "#ff4020", "#ff2a10cc");
            Add("Золотой Херувим", Rarity.Legendary, 25, 2.1f, 1.55f, "#ffe280", Accessory.AngelWings, "#ffd230", AuraKind.Gold, "#ffe27a", "#ffd24acc");
            Add("Неоновый Самурай", Rarity.Legendary, -120, 1.3f, 0.75f, "#d080ff", Accessory.SamuraiHelmet, "#ff2fd0", AuraKind.Neon, "#ff3fe0", "#d53cffcc");

            // ---------- Мифические (очень редкие и детализированные) ----------
            Add("Космический Владыка", Rarity.Mythic, -135, 1.5f, 1.15f, "#b8a0ff", Accessory.MythicHalo, "#70f0ff", AuraKind.Starlight, "#a0f0ff", "#9070ffee");
            Add("Феникс Возрождения", Rarity.Mythic, -12, 2.2f, 1.35f, "#ffaa30", Accessory.PhoenixWings, "#ff5010", AuraKind.Fire, "#ffcc30", "#ff6600ee");
            Add("Кибер-Божество", Rarity.Mythic, 170, 1.8f, 1.25f, "#70ffff", Accessory.CyberVisor, "#ff00e0", AuraKind.Cyber, "#00ffff", "#ff00e0ee");
            var etern = Add("Хранитель Вечности", Rarity.Mythic, 0, 1.4f, 1.4f, "#ffffff", Accessory.AngelWings, "#ffe880", AuraKind.Starlight, "#ffffff", "#ffffffaa");
            etern.rainbow = true;

            Cases = new[]
            {
                new CaseDef { name = "Обычный кейс", subtitle = "Только обычные скины", price = 150,
                    chance = new[] { 100f, 0f, 0f, 0f, 0f }, color = C("#6a7485") },
                new CaseDef { name = "Редкий кейс", subtitle = "Только редкие скины", price = 600,
                    chance = new[] { 0f, 0f, 100f, 0f, 0f }, color = C("#3b82f6") },
                new CaseDef { name = "Легендарный кейс", subtitle = "Только легендарные скины", price = 2000,
                    chance = new[] { 0f, 0f, 0f, 100f, 0f }, color = C("#f59e0b") },
                new CaseDef { name = "Таинственный кейс", subtitle = "Шанс на Мифический скин!", price = 450,
                    chance = new[] { 45f, 34f, 15f, 4.8f, 1.2f }, color = C("#a855f7") },
            };
        }

        public static SkinDef Get(int id)
        {
            if (id < 0 || id >= All.Count) return All[0];
            return All[id];
        }

        public static List<SkinDef> ByRarity(Rarity r)
        {
            var list = new List<SkinDef>();
            for (int i = 0; i < All.Count; i++) if (All[i].rarity == r) list.Add(All[i]);
            return list;
        }

        public static List<SkinDef> UnownedByRarity(Rarity r)
        {
            var list = new List<SkinDef>();
            for (int i = 0; i < All.Count; i++)
                if (All[i].rarity == r && !SaveSystem.Owns(All[i].id)) list.Add(All[i]);
            return list;
        }

        public static bool HasUnownedForCase(CaseDef c)
        {
            for (int r = 0; r < 5; r++)
            {
                if (c.chance[r] > 0f && UnownedByRarity((Rarity)r).Count > 0) return true;
            }
            return false;
        }

        /// <summary>Выбирает неполученный скин из доступных редкостей кейса (без повторов).</summary>
        public static SkinDef RollUnownedSkin(CaseDef c, System.Random rng)
        {
            double totalWeight = 0;
            for (int r = 0; r < 5; r++)
            {
                if (c.chance[r] > 0f && UnownedByRarity((Rarity)r).Count > 0)
                    totalWeight += c.chance[r];
            }
            if (totalWeight <= 0) return null;

            double roll = rng.NextDouble() * totalWeight;
            double acc = 0;
            Rarity picked = Rarity.Common;
            for (int r = 0; r < 5; r++)
            {
                if (c.chance[r] <= 0f || UnownedByRarity((Rarity)r).Count == 0) continue;
                picked = (Rarity)r;
                acc += c.chance[r];
                if (roll < acc) break;
            }
            var pool = UnownedByRarity(picked);
            return pool[rng.Next(pool.Count)];
        }

        /// <summary>Случайный скин из таблицы шансов кейса (для ленты рулетки).</summary>
        public static SkinDef RollVisualSkin(CaseDef c, System.Random rng)
        {
            double roll = rng.NextDouble() * 100.0;
            double acc = 0;
            Rarity last = Rarity.Common;
            for (int i = 0; i < 5; i++)
            {
                if (c.chance[i] <= 0f) continue;
                last = (Rarity)i;
                acc += c.chance[i];
                if (roll < acc) break;
            }
            var pool = ByRarity(last);
            return pool[rng.Next(pool.Count)];
        }
    }
}
