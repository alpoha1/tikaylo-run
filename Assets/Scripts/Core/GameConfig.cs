using UnityEngine;

namespace TilkayoRun
{
    /// <summary>Все игровые константы в одном месте.</summary>
    public static class GameConfig
    {
        public const string Version = "2.0.0";
        public const string SaveKey = "tilkayo_run_save_v2";

        // Дорога
        public const float LaneWidth = 2.2f;
        public const float SegmentLength = 40f;
        public const int SegmentCount = 7;
        public const float SegmentBack = 25f;
        public const float SpawnAhead = 135f;

        // Скорость
        public const float StartSpeed = 14f;
        public const float MaxSpeed = 34f;
        public const float SpeedGain = 0.20f;
        public const float MenuSpeed = 5f;

        // Физика персонажа
        public const float JumpVelocity = 11.2f;
        public const float Gravity = 30f;
        public const float FastFallVelocity = -32f;
        public const float SlideTime = 0.65f;
        public const float LaneChangeSpeed = 24f;

        // Очки
        public const int CoinScore = 5;

        // Босс
        public const float BossZoneLength = 30f;

        // Вычисляемая высота прыжка
        public static float MaxJumpHeight { get { return JumpVelocity * JumpVelocity / (2f * Gravity); } }
    }

    public enum Rarity { Common = 0, Uncommon = 1, Rare = 2, Legendary = 3, Mythic = 4 }

    public static class RarityInfo
    {
        public static string Name(Rarity r)
        {
            switch (r)
            {
                case Rarity.Common: return "Обычный";
                case Rarity.Uncommon: return "Необычный";
                case Rarity.Rare: return "Редкий";
                case Rarity.Legendary: return "Легендарный";
                default: return "Мифический";
            }
        }

        public static Color Tint(Rarity r)
        {
            switch (r)
            {
                case Rarity.Common: return new Color32(170, 178, 190, 255);
                case Rarity.Uncommon: return new Color32(96, 214, 110, 255);
                case Rarity.Rare: return new Color32(76, 160, 255, 255);
                case Rarity.Legendary: return new Color32(255, 176, 32, 255);
                default: return new Color32(255, 50, 200, 255);
            }
        }

        /// <summary>Дубликатов больше нет — возврат не используется.</summary>
        public static int DuplicateRefund(Rarity r)
        {
            switch (r)
            {
                case Rarity.Common: return 60;
                case Rarity.Uncommon: return 120;
                case Rarity.Rare: return 300;
                case Rarity.Legendary: return 800;
                default: return 1500;
            }
        }
    }

    /// <summary>Описание уровня (темы леса/мира).</summary>
    public class ThemeDef
    {
        public string name;
        public int unlockDistance;
        public int bossDistance = 200;      // метров до спавна босса
        public Color skyTop, skyMid, skyBottom;
        public Color ground, groundAlt, roadA, roadB, mortar;
        public Color trunk, leafA, leafB, leafC, rock, accent, pit;
        public Color sun, ambient, sunLight, dust;
        public Vector3 sunDir = new Vector3(-0.35f, 0.85f, -0.4f);
        public bool stars;
        public float fogStart = 40f, fogEnd = 150f;
        public int treeStyle;
        public float speedBonus;
        public int worldStyle;             // 0=лес, 1=снег, 2=ад, 3=рай, 4=город
    }

    public static class Themes
    {
        static Color H(string hex)
        {
            Color c;
            if (!ColorUtility.TryParseHtmlString(hex, out c)) c = Color.magenta;
            return c;
        }

        public static readonly ThemeDef[] All = new ThemeDef[]
        {
            // 0 — Закатный лес
            new ThemeDef
            {
                name = "Закатный лес", unlockDistance = 0, bossDistance = 250,
                skyTop = H("#3b2a6b"), skyMid = H("#d0587a"), skyBottom = H("#ff9d5c"),
                ground = H("#27503b"), groundAlt = H("#2f6a48"), roadA = H("#8d8478"), roadB = H("#a39a8c"), mortar = H("#3a342e"),
                trunk = H("#5a3d2b"), leafA = H("#2f7a4a"), leafB = H("#3f9a52"), leafC = H("#e0a43a"),
                rock = H("#7a736d"), accent = H("#ffd166"), pit = H("#120d14"),
                sun = H("#ffd98a"), ambient = new Color(0.52f, 0.44f, 0.5f, 1), sunLight = new Color(0.62f, 0.52f, 0.4f, 1),
                dust = H("#ffd36b"), treeStyle = 2, speedBonus = 0f, worldStyle = 0
            },
            // 1 — Ночной лес
            new ThemeDef
            {
                name = "Ночной лес", unlockDistance = 600, bossDistance = 220,
                skyTop = H("#060a22"), skyMid = H("#14214f"), skyBottom = H("#24376e"),
                ground = H("#10261f"), groundAlt = H("#17352b"), roadA = H("#4a5163"), roadB = H("#5b6378"), mortar = H("#151a26"),
                trunk = H("#2c2230"), leafA = H("#1d5a55"), leafB = H("#2b7a6e"), leafC = H("#4056b8"),
                rock = H("#3b4254"), accent = H("#9dffb0"), pit = H("#05060c"),
                sun = H("#e6efff"), ambient = new Color(0.4f, 0.44f, 0.62f, 1), sunLight = new Color(0.34f, 0.42f, 0.62f, 1),
                dust = H("#baff7a"), stars = true, treeStyle = 0, speedBonus = 1.5f, fogStart = 35f, fogEnd = 140f, worldStyle = 0
            },
            // 2 — Туманный рассвет
            new ThemeDef
            {
                name = "Туманный рассвет", unlockDistance = 1500, bossDistance = 200,
                skyTop = H("#7b6fb3"), skyMid = H("#e7a6c2"), skyBottom = H("#f6d2c8"),
                ground = H("#4a7a68"), groundAlt = H("#5a9078"), roadA = H("#9a9a9e"), roadB = H("#b0b0b4"), mortar = H("#4a4a52"),
                trunk = H("#6b5649"), leafA = H("#5c9a7e"), leafB = H("#7bb592"), leafC = H("#f0a6c0"),
                rock = H("#8a8a92"), accent = H("#fff3b0"), pit = H("#1a1624"),
                sun = H("#fff0c4"), ambient = new Color(0.6f, 0.56f, 0.62f, 1), sunLight = new Color(0.5f, 0.45f, 0.45f, 1),
                dust = H("#ffffff"), treeStyle = 1, speedBonus = 3f, fogStart = 18f, fogEnd = 115f, worldStyle = 0
            },
            // 3 — Осенняя чаща
            new ThemeDef
            {
                name = "Осенняя чаща", unlockDistance = 3000, bossDistance = 190,
                skyTop = H("#4a2b3d"), skyMid = H("#c4623f"), skyBottom = H("#f0a057"),
                ground = H("#5a4320"), groundAlt = H("#6e5128"), roadA = H("#8a7458"), roadB = H("#a08a68"), mortar = H("#3a2c1e"),
                trunk = H("#4a2f20"), leafA = H("#c9461f"), leafB = H("#e8892b"), leafC = H("#d9b23a"),
                rock = H("#7a6a58"), accent = H("#ff9f40"), pit = H("#140d0a"),
                sun = H("#ffcf85"), ambient = new Color(0.55f, 0.45f, 0.42f, 1), sunLight = new Color(0.65f, 0.5f, 0.35f, 1),
                dust = H("#ffa24a"), treeStyle = 1, speedBonus = 4.5f, worldStyle = 0
            },
            // 4 — Снежная тундра
            new ThemeDef
            {
                name = "Снежная тундра", unlockDistance = 5000, bossDistance = 180,
                skyTop = H("#1a2a4a"), skyMid = H("#6090c0"), skyBottom = H("#b0d0e8"),
                ground = H("#c8d8e8"), groundAlt = H("#e0ecf4"), roadA = H("#8898a8"), roadB = H("#a0b0c0"), mortar = H("#506070"),
                trunk = H("#4a3828"), leafA = H("#205848"), leafB = H("#307060"), leafC = H("#80c0e0"),
                rock = H("#7888a0"), accent = H("#80e0ff"), pit = H("#101828"),
                sun = H("#e0f0ff"), ambient = new Color(0.6f, 0.65f, 0.75f, 1), sunLight = new Color(0.5f, 0.55f, 0.65f, 1),
                dust = H("#e0f0ff"), treeStyle = 0, speedBonus = 5.5f, fogStart = 25f, fogEnd = 100f, worldStyle = 1
            },
            // 5 — Адский разлом
            new ThemeDef
            {
                name = "Адский разлом", unlockDistance = 8000, bossDistance = 150,
                skyTop = H("#0a0004"), skyMid = H("#4a0808"), skyBottom = H("#c03010"),
                ground = H("#1a0a04"), groundAlt = H("#2a1208"), roadA = H("#3a2820"), roadB = H("#4a3828"), mortar = H("#100804"),
                trunk = H("#2a1208"), leafA = H("#8a2010"), leafB = H("#c04020"), leafC = H("#ff6a20"),
                rock = H("#3a2020"), accent = H("#ff4020"), pit = H("#040000"),
                sun = H("#ff6020"), ambient = new Color(0.5f, 0.25f, 0.2f, 1), sunLight = new Color(0.7f, 0.3f, 0.15f, 1),
                dust = H("#ff6030"), treeStyle = 2, speedBonus = 7f, fogStart = 15f, fogEnd = 90f, worldStyle = 2,
                sunDir = new Vector3(-0.3f, 0.6f, -0.5f)
            },
            // 6 — Райский сад
            new ThemeDef
            {
                name = "Райский сад", unlockDistance = 12000, bossDistance = 170,
                skyTop = H("#4060c0"), skyMid = H("#80b0ff"), skyBottom = H("#f0e8d0"),
                ground = H("#60b060"), groundAlt = H("#80d080"), roadA = H("#e0d8c0"), roadB = H("#f0ead0"), mortar = H("#a0a090"),
                trunk = H("#8a7050"), leafA = H("#40c060"), leafB = H("#60e080"), leafC = H("#ffc0e0"),
                rock = H("#c0b8a0"), accent = H("#ffe080"), pit = H("#202018"),
                sun = H("#fff8d0"), ambient = new Color(0.7f, 0.68f, 0.65f, 1), sunLight = new Color(0.75f, 0.7f, 0.6f, 1),
                dust = H("#fff0c0"), treeStyle = 1, speedBonus = 8f, fogStart = 50f, fogEnd = 180f, worldStyle = 3
            },
            // 7 — Ночной город
            new ThemeDef
            {
                name = "Ночной город", unlockDistance = 18000, bossDistance = 140,
                skyTop = H("#06060e"), skyMid = H("#101830"), skyBottom = H("#1a2040"),
                ground = H("#181818"), groundAlt = H("#222222"), roadA = H("#383838"), roadB = H("#484848"), mortar = H("#101010"),
                trunk = H("#303040"), leafA = H("#404060"), leafB = H("#505080"), leafC = H("#8040c0"),
                rock = H("#404050"), accent = H("#c040ff"), pit = H("#040408"),
                sun = H("#e0d0ff"), ambient = new Color(0.35f, 0.3f, 0.5f, 1), sunLight = new Color(0.4f, 0.35f, 0.6f, 1),
                dust = H("#c060ff"), stars = true, treeStyle = 2, speedBonus = 9.5f, fogStart = 20f, fogEnd = 120f, worldStyle = 4,
                sunDir = new Vector3(-0.2f, 0.9f, -0.3f)
            }
        };
    }
}
