using System.Collections;
using UnityEngine;

namespace TilkayoRun
{
    public enum ObsKind
    {
        Log = 0,        // Низкое 1 (прыжок)
        Rock = 1,       // Низкое 2 (прыжок)
        LowSpecial = 2, // Низкое 3 (прыжок, тематическое)
        Branch = 3,     // Верхнее 1 (подкат)
        Beam = 4,       // Верхнее 2 (подкат, тематическое)
        Wall = 5,       // Высокое (смена полосы)
        Gap = 6         // Яма / провал (прыжок)
    }

    /// <summary>Все процедурные меши выбранной темы: сегменты мира, препятствия, босс, портал, монета, небо.</summary>
    public class WorldMeshes
    {
        public const int SceneryVariants = 5;
        public const int ObsKindCount = 7;

        public Mesh[] scenery = new Mesh[SceneryVariants];
        public Mesh sky;
        public Mesh[][] obstacles = new Mesh[ObsKindCount][];
        public Mesh coin;
        public Mesh orb;
        public Mesh boss;
        public Mesh portal;
        public bool ready;

        static Color M(Color c, float f) { return MeshBuilder.Mul(c, f); }

        public void DestroyAll()
        {
            ready = false;
            for (int i = 0; i < scenery.Length; i++) if (scenery[i] != null) Object.Destroy(scenery[i]);
            if (sky != null) Object.Destroy(sky);
            if (coin != null) Object.Destroy(coin);
            if (orb != null) Object.Destroy(orb);
            if (boss != null) Object.Destroy(boss);
            if (portal != null) Object.Destroy(portal);
            for (int k = 0; k < obstacles.Length; k++)
                if (obstacles[k] != null)
                    for (int i = 0; i < obstacles[k].Length; i++) if (obstacles[k][i] != null) Object.Destroy(obstacles[k][i]);
        }

        /// <summary>Строит всё по одному мешу за кадр, чтобы не подвешивать телефон.</summary>
        public IEnumerator Build(ThemeDef th, float density)
        {
            ready = false;
            for (int i = 0; i < SceneryVariants; i++)
            {
                scenery[i] = Scenery(th, 100 + i * 31, density);
                yield return null;
            }
            sky = Sky(th);
            coin = Coin();
            orb = EnergyOrb(th);
            yield return null;
            obstacles[(int)ObsKind.Log] = new[] { Low1(th, 1), Low1(th, 2) };
            obstacles[(int)ObsKind.Rock] = new[] { Low2(th, 1), Low2(th, 2) };
            obstacles[(int)ObsKind.LowSpecial] = new[] { Low3(th, 1), Low3(th, 2) };
            yield return null;
            obstacles[(int)ObsKind.Branch] = new[] { High1(th, 1), High1(th, 2) };
            obstacles[(int)ObsKind.Beam] = new[] { High2(th, 1), High2(th, 2) };
            yield return null;
            obstacles[(int)ObsKind.Wall] = new[] { Wall1(th), Wall2(th), Wall3(th) };
            obstacles[(int)ObsKind.Gap] = new[] { Gap(th, 1), Gap(th, 2) };
            boss = BossMesh(th);
            portal = PortalMesh(th);
            yield return null;
            ready = true;
        }

        public Mesh GetObstacle(ObsKind k, int variant)
        {
            var arr = obstacles[(int)k];
            return arr[Mathf.Abs(variant) % arr.Length];
        }

        // ------------------------------------------------------------------ декорации окружения
        static Color LeafPick(MeshBuilder b, ThemeDef th)
        {
            float r = b.Rand();
            if (r < 0.18f) return th.leafC;
            return r < 0.6f ? th.leafA : th.leafB;
        }

        static void Pine(MeshBuilder b, Vector3 p, float sc, ThemeDef th, Color leaf, bool snowCap = false)
        {
            b.Frustum(p, 0.24f * sc, 0.16f * sc, 1.5f * sc, 6, M(th.trunk, 0.8f), th.trunk, 0f, 0.3f);
            for (int i = 0; i < 3; i++)
            {
                float y = (0.9f + i * 1.05f) * sc;
                float r = (1.6f - i * 0.42f) * sc;
                Color botC = M(leaf, 0.78f);
                Color topC = snowCap ? new Color(0.92f, 0.96f, 1f) : M(leaf, 1.12f);
                b.Frustum(p + new Vector3(0, y, 0), r, 0.02f, 1.75f * sc, 8, botC, topC, 0.5f + i * 0.15f, 1f);
            }
        }

        static void RoundTree(MeshBuilder b, Vector3 p, float sc, ThemeDef th, Color leaf)
        {
            b.Frustum(p, 0.3f * sc, 0.2f * sc, 2.3f * sc, 6, M(th.trunk, 0.8f), th.trunk, 0f, 0.4f);
            b.Blob(p + new Vector3(0, 3.0f * sc, 0), new Vector3(1.6f, 1.3f, 1.6f) * sc, 0.18f, leaf, 0.6f, 1f);
            b.Blob(p + new Vector3(0.95f * sc, 2.5f * sc, 0.3f * sc), new Vector3(1.0f, 0.85f, 1.0f) * sc, 0.2f, M(leaf, 0.92f), 0.6f, 1f);
            b.Blob(p + new Vector3(-0.9f * sc, 2.6f * sc, -0.2f * sc), new Vector3(1.0f, 0.85f, 1.0f) * sc, 0.2f, M(leaf, 1.05f), 0.6f, 1f);
        }

        static void DeadCharredTree(MeshBuilder b, Vector3 p, float sc, ThemeDef th)
        {
            Color bark = M(th.trunk, 0.75f);
            b.Frustum(p, 0.32f * sc, 0.14f * sc, 2.8f * sc, 6, bark, M(bark, 1.3f), 0f, 0.2f);
            for (int i = 0; i < 3; i++)
            {
                float ang = i * 2.1f + b.Rand(0f, 0.6f);
                b.PushTRS(p + new Vector3(0, (1.4f + i * 0.45f) * sc, 0), new Vector3(0, ang * Mathf.Rad2Deg, 42), Vector3.one);
                b.Frustum(Vector3.zero, 0.1f * sc, 0.02f, 1.2f * sc, 5, bark, th.leafC, 0.1f, 0.35f);
                b.Pop();
            }
        }

        static void IceCrystal(MeshBuilder b, Vector3 p, float sc, ThemeDef th)
        {
            Color iceA = new Color(0.55f, 0.85f, 1f);
            Color iceB = new Color(0.88f, 0.97f, 1f);
            b.Frustum(p, 0.45f * sc, 0.05f, 2.2f * sc, 5, iceA, iceB);
            b.PushTRS(p + new Vector3(0.35f * sc, 0, 0.1f * sc), new Vector3(0, 0, -24), Vector3.one);
            b.Frustum(Vector3.zero, 0.25f * sc, 0.04f, 1.4f * sc, 5, iceA, iceB);
            b.Pop();
        }

        static void Skyscraper(MeshBuilder b, Vector3 p, float w, float h, float d, ThemeDef th)
        {
            Color body = Color.Lerp(th.rock, th.trunk, b.Rand());
            b.Box(p + new Vector3(0, h * 0.5f, 0), new Vector3(w, h, d), body, 0, 0, M(body, 1.15f));
            // светящиеся окна на фасаде к дороге
            float faceX = p.x > 0 ? p.x - w * 0.5f - 0.03f : p.x + w * 0.5f + 0.03f;
            Color winCol = b.Rand() < 0.5f ? th.accent : new Color(0.35f, 0.88f, 1f);
            int floors = Mathf.Max(2, Mathf.FloorToInt(h / 2.2f));
            for (int f = 1; f < floors; f++)
            {
                if (b.Rand() < 0.3f) continue;
                float wy = p.y + f * 2.1f;
                b.Box(new Vector3(faceX, wy, p.z), new Vector3(0.05f, 0.55f, d * 0.68f), winCol);
            }
            // неоновая кромка крыши
            b.Box(p + new Vector3(0, h + 0.12f, 0), new Vector3(w * 0.95f, 0.2f, d * 0.95f), th.accent);
        }

        static void MarbleColumn(MeshBuilder b, Vector3 p, float h, ThemeDef th)
        {
            Color mar = th.roadB;
            b.Box(p + new Vector3(0, 0.2f, 0), new Vector3(0.9f, 0.4f, 0.9f), mar);
            b.Frustum(p + new Vector3(0, 0.4f, 0), 0.32f, 0.28f, h, 8, M(mar, 0.92f), mar);
            b.Box(p + new Vector3(0, h + 0.55f, 0), new Vector3(0.95f, 0.3f, 0.95f), th.accent);
        }

        static Mesh Scenery(ThemeDef th, int seed, float dens)
        {
            var b = new MeshBuilder(seed);
            float L = GameConfig.SegmentLength;
            float lw = GameConfig.LaneWidth;
            int style = th.worldStyle;

            // подложка дороги
            b.Box(new Vector3(0, -0.32f, L * 0.5f), new Vector3(lw * 3f + 0.5f, 0.2f, L + 0.1f), th.mortar);

            // дорога по стилю локации
            int rows = 10;
            float rl = L / rows;
            for (int r = 0; r < rows; r++)
            {
                for (int lane = -1; lane <= 1; lane++)
                {
                    float w = style == 4 ? lw - 0.04f : lw - 0.14f - b.Rand(0f, 0.08f);
                    float len = style == 4 ? rl - 0.02f : rl - 0.14f - b.Rand(0f, 0.06f);
                    Color c = Color.Lerp(th.roadA, th.roadB, b.Rand());
                    b.Box(new Vector3(lane * lw, -0.13f, r * rl + rl * 0.5f), new Vector3(w, 0.26f, len), c, 0, 0, M(c, 1.1f));
                }
                // разметка для города или золотая окантовка для рая
                if (style == 4 && r % 2 == 0)
                {
                    b.Box(new Vector3(-lw * 0.5f, 0.006f, r * rl + rl * 0.5f), new Vector3(0.12f, 0.01f, rl * 0.55f), Color.white);
                    b.Box(new Vector3(lw * 0.5f, 0.006f, r * rl + rl * 0.5f), new Vector3(0.12f, 0.01f, rl * 0.55f), Color.white);
                }
                else if (style == 3)
                {
                    b.Box(new Vector3(-lw * 1.5f - 0.15f, 0.02f, r * rl + rl * 0.5f), new Vector3(0.18f, 0.06f, rl * 0.9f), th.accent);
                    b.Box(new Vector3(lw * 1.5f + 0.15f, 0.02f, r * rl + rl * 0.5f), new Vector3(0.18f, 0.06f, rl * 0.9f), th.accent);
                }
            }

            for (int side = -1; side <= 1; side += 2)
            {
                // земля
                b.Box(new Vector3(side * (3.6f + 30f), -0.3f, L * 0.5f), new Vector3(60f, 0.5f, L + 0.1f), th.ground, 0, 0, th.groundAlt);
                for (int i = 0; i < 8; i++)
                {
                    float x = side * b.Rand(4.2f, 40f), z = b.Rand(0f, L);
                    float sx = b.Rand(2f, 5.5f), sz = b.Rand(2f, 6.5f);
                    Color patch = style == 2 && i % 3 == 0 ? th.accent : th.groundAlt;
                    b.Quad(new Vector3(x - sx, -0.045f, z - sz), new Vector3(x + sx, -0.045f, z - sz),
                        new Vector3(x + sx, -0.045f, z + sz), new Vector3(x - sx, -0.045f, z + sz), patch);
                }

                // бордюр / камни у кромки
                int curbs = Mathf.Max(4, Mathf.RoundToInt(10 * dens));
                for (int i = 0; i < curbs; i++)
                {
                    float x = side * b.Rand(3.85f, 4.5f), z = b.Rand(0f, L);
                    if (style == 4)
                    {
                        b.Box(new Vector3(x, 0.08f, z), new Vector3(0.35f, 0.18f, 1.4f), th.rock);
                    }
                    else
                    {
                        float r = b.Rand(0.25f, 0.5f);
                        b.Blob(new Vector3(x, 0.05f, z), new Vector3(r, r * 0.7f, r * 1.2f), 0.22f, th.rock, 0, 0, 1.1f, 0.7f);
                    }
                }

                if (style == 0) // ЛЕС
                {
                    for (int i = 0; i < Mathf.RoundToInt(9 * dens); i++)
                    {
                        float x = side * b.Rand(4.6f, 11f), z = b.Rand(0f, L), r = b.Rand(0.45f, 0.95f);
                        b.Blob(new Vector3(x, r * 0.55f, z), new Vector3(r * 1.2f, r * 0.8f, r * 1.2f), 0.22f, LeafPick(b, th), 0.2f, 0.7f);
                    }
                    for (int i = 0; i < Mathf.RoundToInt(10 * dens); i++)
                    {
                        float x = side * b.Rand(4.3f, 14f), z = b.Rand(0f, L);
                        b.Frustum(new Vector3(x, 0, z), 0.025f, 0.02f, 0.22f, 3, th.leafA, th.leafB, 0.2f, 0.5f);
                        b.Blob(new Vector3(x, 0.26f, z), new Vector3(0.09f, 0.07f, 0.09f), 0.1f, th.accent, 0.6f, 0.8f, 1.2f, 1f);
                    }
                    for (int i = 0; i < Mathf.RoundToInt(15 * dens); i++)
                    {
                        float x = side * (5.4f + Mathf.Pow(b.Rand(), 1.6f) * 30f), z = b.Rand(0f, L);
                        float sc = b.Rand(0.85f, 1.7f) * (1f + (Mathf.Abs(x) - 5f) / 60f);
                        bool pine = th.treeStyle == 0 || (th.treeStyle == 2 && b.Rand() < 0.5f);
                        if (pine) Pine(b, new Vector3(x, 0, z), sc, th, LeafPick(b, th));
                        else RoundTree(b, new Vector3(x, 0, z), sc, th, LeafPick(b, th));
                    }
                }
                else if (style == 1) // СНЕЖНАЯ
                {
                    for (int i = 0; i < Mathf.RoundToInt(8 * dens); i++)
                    {
                        float x = side * b.Rand(4.8f, 16f), z = b.Rand(0f, L), r = b.Rand(0.8f, 1.8f);
                        b.Blob(new Vector3(x, r * 0.25f, z), new Vector3(r * 1.4f, r * 0.55f, r * 1.4f), 0.15f, th.groundAlt);
                    }
                    for (int i = 0; i < Mathf.RoundToInt(7 * dens); i++)
                    {
                        float x = side * b.Rand(5.2f, 22f), z = b.Rand(0f, L);
                        IceCrystal(b, new Vector3(x, 0, z), b.Rand(0.7f, 1.4f), th);
                    }
                    for (int i = 0; i < Mathf.RoundToInt(13 * dens); i++)
                    {
                        float x = side * (5.6f + Mathf.Pow(b.Rand(), 1.5f) * 28f), z = b.Rand(0f, L);
                        float sc = b.Rand(0.9f, 1.7f);
                        Pine(b, new Vector3(x, 0, z), sc, th, LeafPick(b, th), true);
                    }
                }
                else if (style == 2) // АДСКАЯ
                {
                    for (int i = 0; i < Mathf.RoundToInt(8 * dens); i++)
                    {
                        float x = side * b.Rand(5f, 22f), z = b.Rand(0f, L);
                        float h = b.Rand(1.8f, 4.5f), r = b.Rand(0.4f, 0.9f);
                        b.Frustum(new Vector3(x, 0, z), r, 0.06f, h, 5, th.rock, th.accent);
                    }
                    for (int i = 0; i < Mathf.RoundToInt(10 * dens); i++)
                    {
                        float x = side * (5.4f + Mathf.Pow(b.Rand(), 1.4f) * 26f), z = b.Rand(0f, L);
                        DeadCharredTree(b, new Vector3(x, 0, z), b.Rand(0.9f, 1.5f), th);
                    }
                }
                else if (style == 3) // РАЙСКАЯ
                {
                    for (int i = 0; i < 4; i++)
                    {
                        float z = i * (L / 4f) + 4f;
                        MarbleColumn(b, new Vector3(side * 4.8f, 0, z), 3.8f, th);
                    }
                    for (int i = 0; i < Mathf.RoundToInt(12 * dens); i++)
                    {
                        float x = side * (6.2f + Mathf.Pow(b.Rand(), 1.5f) * 26f), z = b.Rand(0f, L);
                        RoundTree(b, new Vector3(x, 0, z), b.Rand(0.9f, 1.6f), th, LeafPick(b, th));
                    }
                    for (int i = 0; i < 5; i++)
                    {
                        float x = side * b.Rand(7f, 20f), z = b.Rand(0f, L);
                        b.Blob(new Vector3(x, b.Rand(4.5f, 8f), z), new Vector3(1.8f, 0.65f, 1.4f), 0.15f, Color.white);
                    }
                }
                else // ГОРОДСКАЯ (4)
                {
                    // фонари вдоль дороги
                    for (int i = 0; i < 3; i++)
                    {
                        float z = i * (L / 3f) + 5f;
                        b.Frustum(new Vector3(side * 4.2f, 0, z), 0.1f, 0.07f, 4.2f, 6, th.rock, th.rock);
                        b.Box(new Vector3(side * 3.7f, 4.2f, z), new Vector3(1.1f, 0.12f, 0.16f), th.rock);
                        b.Box(new Vector3(side * 3.3f, 4.08f, z), new Vector3(0.4f, 0.1f, 0.2f), th.accent);
                    }
                    // небоскрёбы
                    for (int i = 0; i < 5; i++)
                    {
                        float z = i * (L / 5f) + 4f;
                        float x = side * b.Rand(8.5f, 16f);
                        Skyscraper(b, new Vector3(x, 0, z), b.Rand(4.2f, 6.8f), b.Rand(9f, 22f), b.Rand(4.5f, 7f), th);
                    }
                }

                // валуны / дальние холмы
                int rocks = Mathf.RoundToInt(4 * dens);
                for (int i = 0; i < rocks; i++)
                {
                    float x = side * b.Rand(7f, 26f), z = b.Rand(0f, L), r = b.Rand(0.6f, 1.4f);
                    b.Blob(new Vector3(x, r * 0.45f, z), new Vector3(r, r * 0.75f, r * 1.1f), 0.25f, th.rock, 0, 0, 1.1f, 0.7f);
                }
                for (int i = 0; i < 2; i++)
                {
                    float x = side * b.Rand(42f, 58f), z = b.Rand(0f, L), r = b.Rand(10f, 16f);
                    b.Blob(new Vector3(x, -1f, z), new Vector3(r, r * 0.5f, r), 0.1f, M(th.ground, 0.85f), 0, 0, 1.15f, 0.8f);
                }
            }
            return b.ToMesh("scenery_" + style + "_" + seed);
        }

        // ------------------------------------------------------------------ ПРЕПЯТСТВИЯ (с учётом worldStyle!)
        static Mesh Low1(ThemeDef th, int v)
        {
            var b = new MeshBuilder(300 + v + th.worldStyle * 10);
            int st = th.worldStyle;
            if (st == 1) // Снег: ледяной барьер с сосульками
            {
                Color ice = new Color(0.65f, 0.9f, 1f);
                b.Box(new Vector3(0, 0.35f, 0), new Vector3(1.8f, 0.7f, 0.65f), ice, 0, 0, Color.white);
                for (int i = -2; i <= 2; i++)
                    b.Frustum(new Vector3(i * 0.36f, 0.65f, 0), 0.12f, 0.01f, b.Rand(0.25f, 0.42f), 5, ice, Color.white);
            }
            else if (st == 2) // Ад: огненная баррикада с шипами
            {
                b.Box(new Vector3(0, 0.32f, 0), new Vector3(1.85f, 0.64f, 0.7f), th.rock);
                for (int i = -2; i <= 2; i++)
                    b.Frustum(new Vector3(i * 0.38f, 0.6f, 0), 0.14f, 0.01f, 0.4f, 5, th.leafA, th.accent);
            }
            else if (st == 3) // Рай: мраморная изгородь с золотом
            {
                b.Box(new Vector3(0, 0.36f, 0), new Vector3(1.8f, 0.72f, 0.6f), th.roadB, 0, 0, th.accent);
                b.Blob(new Vector3(0, 0.78f, 0), new Vector3(0.85f, 0.22f, 0.35f), 0.15f, th.leafB);
            }
            else if (st == 4) // Город: дорожный барьер с полосами
            {
                b.Box(new Vector3(0, 0.38f, 0), new Vector3(1.85f, 0.76f, 0.55f), new Color(0.9f, 0.4f, 0.1f));
                b.Box(new Vector3(-0.45f, 0.55f, -0.29f), new Vector3(0.45f, 0.28f, 0.03f), Color.white);
                b.Box(new Vector3(0.45f, 0.55f, -0.29f), new Vector3(0.45f, 0.28f, 0.03f), Color.white);
            }
            else // Лес: бревно
            {
                float r = v == 1 ? 0.44f : 0.4f;
                Color bark = M(th.trunk, 1.1f);
                Color cut = Color.Lerp(th.trunk, new Color(0.95f, 0.8f, 0.55f), 0.65f);
                b.PushTRS(new Vector3(0, r, 0), new Vector3(0, 0, 90), Vector3.one);
                b.Frustum(new Vector3(0, -1f, 0), r, r, 2f, 9, M(bark, 0.85f), bark, 0, 0, true, true, cut);
                b.Pop();
                b.Blob(new Vector3(b.Rand(-0.5f, 0.5f), r * 1.9f, 0), new Vector3(0.35f, 0.1f, 0.3f), 0.2f, th.leafB, 0, 0.3f);
            }
            return b.ToMesh("low1_" + st + "_" + v);
        }

        static Mesh Low2(ThemeDef th, int v)
        {
            var b = new MeshBuilder(400 + v + th.worldStyle * 10);
            int st = th.worldStyle;
            if (st == 1) // Снег: ледяные кристаллы
            {
                IceCrystal(b, new Vector3(0, 0, 0), 0.55f, th);
                IceCrystal(b, new Vector3(-0.55f, 0, 0.1f), 0.4f, th);
                IceCrystal(b, new Vector3(0.55f, 0, -0.1f), 0.42f, th);
            }
            else if (st == 2) // Ад: обсидиановый алтарь с лавой
            {
                b.Blob(new Vector3(0, 0.38f, 0), new Vector3(0.92f, 0.52f, 0.72f), 0.2f, th.rock);
                b.Box(new Vector3(0, 0.65f, 0), new Vector3(1.1f, 0.24f, 0.45f), th.accent);
            }
            else if (st == 3) // Рай: золотой пьедестал
            {
                b.Frustum(Vector3.zero, 0.8f, 0.65f, 0.75f, 8, th.roadB, th.accent, 0, 0, true);
                b.Blob(new Vector3(0, 0.82f, 0), new Vector3(0.32f, 0.22f, 0.32f), 0.1f, Color.white);
            }
            else if (st == 4) // Город: ящики / генератор
            {
                b.Box(new Vector3(-0.42f, 0.4f, 0), new Vector3(0.8f, 0.8f, 0.8f), new Color(0.25f, 0.3f, 0.4f));
                b.Box(new Vector3(0.45f, 0.35f, 0.1f), new Vector3(0.75f, 0.7f, 0.75f), new Color(0.35f, 0.4f, 0.5f));
                b.Box(new Vector3(0, 0.5f, -0.43f), new Vector3(1.4f, 0.12f, 0.04f), th.accent);
            }
            else // Лес: камни
            {
                b.Blob(new Vector3(0, 0.4f, 0), new Vector3(0.95f, 0.58f, 0.72f), 0.2f, th.rock, 0, 0, 1.15f, 0.7f);
                b.Blob(new Vector3(v == 1 ? 0.75f : -0.75f, 0.24f, 0.15f), new Vector3(0.5f, 0.34f, 0.46f), 0.2f, M(th.rock, 0.9f), 0, 0, 1.15f, 0.7f);
                b.Blob(new Vector3(0.1f, 0.88f, 0), new Vector3(0.45f, 0.14f, 0.38f), 0.2f, th.leafB, 0, 0.2f);
            }
            return b.ToMesh("low2_" + st + "_" + v);
        }

        static Mesh Low3(ThemeDef th, int v)
        {
            var b = new MeshBuilder(450 + v + th.worldStyle * 10);
            int st = th.worldStyle;
            if (st == 1) // Снеговик-барьер
            {
                b.Blob(new Vector3(0, 0.38f, 0), new Vector3(0.55f, 0.45f, 0.55f), 0.1f, Color.white);
                b.Blob(new Vector3(0, 0.85f, 0), new Vector3(0.35f, 0.32f, 0.35f), 0.1f, Color.white);
                b.Box(new Vector3(-0.6f, 0.35f, 0), new Vector3(0.5f, 0.55f, 0.5f), new Color(0.65f, 0.9f, 1f));
                b.Box(new Vector3(0.6f, 0.35f, 0), new Vector3(0.5f, 0.55f, 0.5f), new Color(0.65f, 0.9f, 1f));
            }
            else if (st == 2) // Адские шипы / котёл
            {
                b.Frustum(Vector3.zero, 0.75f, 0.85f, 0.75f, 8, new Color(0.15f, 0.1f, 0.1f), th.rock, 0, 0, true, false, th.accent);
                b.Box(new Vector3(0, 0.8f, 0), new Vector3(1.5f, 0.18f, 0.4f), th.accent);
            }
            else if (st == 3) // Райский фонтан
            {
                b.Frustum(Vector3.zero, 0.9f, 0.95f, 0.65f, 10, th.roadB, Color.white, 0, 0, true, false, new Color(0.5f, 0.85f, 1f));
                b.Box(new Vector3(0, 0.7f, 0), new Vector3(1.5f, 0.15f, 0.5f), th.accent);
            }
            else if (st == 4) // Кибер-автомобиль
            {
                Color car = v == 1 ? new Color(0.85f, 0.2f, 0.35f) : new Color(0.2f, 0.65f, 0.95f);
                b.Box(new Vector3(0, 0.42f, 0), new Vector3(1.65f, 0.5f, 1.3f), car);
                b.Box(new Vector3(0, 0.78f, 0.1f), new Vector3(1.25f, 0.35f, 0.75f), M(car, 0.8f));
                b.Box(new Vector3(-0.55f, 0.42f, -0.66f), new Vector3(0.32f, 0.14f, 0.04f), th.accent);
                b.Box(new Vector3(0.55f, 0.42f, -0.66f), new Vector3(0.32f, 0.14f, 0.04f), th.accent);
            }
            else // Лес: колючий куст с ягодами
            {
                b.Blob(new Vector3(0, 0.42f, 0), new Vector3(0.95f, 0.5f, 0.65f), 0.25f, th.leafA);
                b.Blob(new Vector3(-0.45f, 0.55f, -0.2f), new Vector3(0.16f, 0.16f, 0.16f), 0.1f, th.accent);
                b.Blob(new Vector3(0.45f, 0.55f, -0.2f), new Vector3(0.16f, 0.16f, 0.16f), 0.1f, th.accent);
            }
            return b.ToMesh("low3_" + st + "_" + v);
        }

        static Mesh High1(ThemeDef th, int v)
        {
            var b = new MeshBuilder(500 + v + th.worldStyle * 10);
            int st = th.worldStyle;
            Color pillar = st == 4 ? new Color(0.25f, 0.25f, 0.35f) : (st == 3 ? th.roadB : th.trunk);
            for (int s = -1; s <= 1; s += 2)
                b.Frustum(new Vector3(s * 1.0f, 0, 0), 0.24f, 0.18f, 3.1f, 7, M(pillar, 0.8f), pillar);

            if (st == 1) // Снег: ледяная арка с сосульками
            {
                b.Box(new Vector3(0, 1.55f, 0), new Vector3(2.2f, 0.55f, 0.6f), new Color(0.7f, 0.92f, 1f), 0, 0, Color.white);
                for (int i = -2; i <= 2; i++)
                    b.Frustum(new Vector3(i * 0.4f, 1.28f, 0), 0.1f, 0.01f, -0.22f, 5, Color.white, new Color(0.7f, 0.92f, 1f));
            }
            else if (st == 2) // Ад: балка с лезвиями
            {
                b.Box(new Vector3(0, 1.58f, 0), new Vector3(2.2f, 0.55f, 0.55f), th.rock);
                b.Box(new Vector3(0, 1.58f, -0.29f), new Vector3(1.8f, 0.18f, 0.03f), th.accent);
            }
            else if (st == 3) // Рай: золотая арка
            {
                b.Box(new Vector3(0, 1.55f, 0), new Vector3(2.2f, 0.55f, 0.55f), th.accent, 0, 0, Color.white);
            }
            else if (st == 4) // Город: дорожный указатель с неоном
            {
                b.Box(new Vector3(0, 1.65f, 0), new Vector3(2.2f, 0.72f, 0.35f), new Color(0.12f, 0.18f, 0.28f));
                b.Box(new Vector3(0, 1.65f, -0.19f), new Vector3(1.9f, 0.22f, 0.03f), th.accent);
            }
            else // Лес: ветка
            {
                Color bark = M(th.trunk, 1.05f);
                b.PushTRS(new Vector3(0, 1.5f, 0), new Vector3(0, 0, 90), Vector3.one);
                Color cut = Color.Lerp(th.trunk, new Color(0.95f, 0.8f, 0.55f), 0.6f);
                b.Frustum(new Vector3(0, -1.25f, 0), 0.42f, 0.38f, 2.5f, 9, M(bark, 0.9f), bark, 0, 0, true, true, cut);
                b.Pop();
                b.Blob(new Vector3(0.1f, 2.0f, 0), new Vector3(0.95f, 0.35f, 0.5f), 0.22f, th.leafC, 0.3f, 0.7f);
            }
            b.Box(new Vector3(-0.55f, 1.5f, -0.35f), new Vector3(0.16f, 0.42f, 0.03f), th.accent);
            b.Box(new Vector3(0.55f, 1.5f, -0.35f), new Vector3(0.16f, 0.42f, 0.03f), th.accent);
            return b.ToMesh("high1_" + st + "_" + v);
        }

        static Mesh High2(ThemeDef th, int v)
        {
            var b = new MeshBuilder(550 + v + th.worldStyle * 10);
            int st = th.worldStyle;
            Color post = st == 4 ? new Color(0.2f, 0.22f, 0.3f) : th.rock;
            for (int s = -1; s <= 1; s += 2)
                b.Box(new Vector3(s * 1.02f, 1.6f, 0), new Vector3(0.28f, 3.2f, 0.35f), post);

            // верхняя перекладина / лазер / решётка
            Color barCol = st == 4 ? th.accent : (st == 2 ? new Color(0.85f, 0.15f, 0.1f) : th.leafB);
            b.Box(new Vector3(0, 1.9f, 0), new Vector3(2.15f, 1.15f, 0.38f), post);
            b.Box(new Vector3(0, 1.55f, -0.21f), new Vector3(1.85f, 0.24f, 0.04f), barCol);
            b.Box(new Vector3(0, 2.15f, -0.21f), new Vector3(1.85f, 0.16f, 0.04f), th.accent);
            return b.ToMesh("high2_" + st + "_" + v);
        }

        static Mesh Wall1(ThemeDef th)
        {
            var b = new MeshBuilder(600 + th.worldStyle * 10);
            int st = th.worldStyle;
            if (st == 4) // Город: рекламный щит / колонна
            {
                b.Box(new Vector3(0, 1.75f, 0), new Vector3(1.8f, 3.5f, 1.4f), new Color(0.22f, 0.25f, 0.35f));
                b.Box(new Vector3(0, 2.1f, -0.72f), new Vector3(1.45f, 1.8f, 0.04f), th.accent);
            }
            else if (st == 3) // Рай: мраморная статуя-колонна
            {
                MarbleColumn(b, Vector3.zero, 3.2f, th);
                b.Box(new Vector3(0, 1.4f, 0), new Vector3(1.6f, 2.8f, 1.2f), th.roadB);
            }
            else if (st == 1) // Снег: ледяной монолит
            {
                b.Frustum(Vector3.zero, 0.95f, 0.45f, 3.5f, 6, new Color(0.5f, 0.8f, 1f), Color.white);
            }
            else
            {
                b.Blob(new Vector3(0, 1.4f, 0), new Vector3(1.0f, 1.55f, 0.95f), 0.16f, th.rock, 0, 0, 1.2f, 0.65f);
                b.Box(new Vector3(0, 1.0f, -0.88f), new Vector3(0.5f, 0.9f, 0.02f), th.accent);
            }
            return b.ToMesh("wall1_" + st);
        }

        static Mesh Wall2(ThemeDef th)
        {
            var b = new MeshBuilder(700 + th.worldStyle * 10);
            Color bark = M(th.trunk, 1.0f);
            b.Frustum(Vector3.zero, 0.85f, 0.6f, 3.2f, 8, M(bark, 0.75f), bark, 0, 0.1f, true, false, th.accent);
            b.Box(new Vector3(0, 1.3f, -0.7f), new Vector3(0.5f, 0.7f, 0.02f), th.accent);
            return b.ToMesh("wall2_" + th.worldStyle);
        }

        static Mesh Wall3(ThemeDef th)
        {
            var b = new MeshBuilder(800 + th.worldStyle * 10);
            if (th.worldStyle == 4)
            {
                Skyscraper(b, new Vector3(0, 0, 0), 1.85f, 4.5f, 1.6f, th);
            }
            else
            {
                Color bark = M(th.trunk, 1.0f);
                b.Frustum(Vector3.zero, 0.8f, 0.55f, 3.4f, 8, M(bark, 0.75f), bark, 0, 0.2f);
                b.Blob(new Vector3(0, 5.0f, 0), new Vector3(1.9f, 1.5f, 1.9f), 0.18f, th.leafA, 0.5f, 1f);
                b.Box(new Vector3(0, 1.3f, -0.8f), new Vector3(0.5f, 0.7f, 0.02f), th.accent);
            }
            return b.ToMesh("wall3_" + th.worldStyle);
        }

        static Mesh Gap(ThemeDef th, int v)
        {
            var b = new MeshBuilder(900 + v + th.worldStyle * 10);
            float w = 2.0f, len = 3.0f;
            Color edge = M(th.pit, 2.2f);
            b.Quad(new Vector3(-w / 2, 0.012f, -len / 2), new Vector3(w / 2, 0.012f, -len / 2),
                new Vector3(w / 2, 0.012f, len / 2), new Vector3(-w / 2, 0.012f, len / 2), edge);
            Color inner = th.worldStyle == 2 ? new Color(1f, 0.3f, 0.05f) : th.pit;
            b.Quad(new Vector3(-w / 2 + 0.2f, 0.016f, -len / 2 + 0.25f), new Vector3(w / 2 - 0.2f, 0.016f, -len / 2 + 0.25f),
                new Vector3(w / 2 - 0.2f, 0.016f, len / 2 - 0.25f), new Vector3(-w / 2 + 0.2f, 0.016f, len / 2 - 0.25f), inner);
            Color glow = M(th.accent, 0.65f);
            b.Quad(new Vector3(-0.6f, 0.02f, -0.07f), new Vector3(0.6f, 0.02f, -0.07f), new Vector3(0.6f, 0.02f, 0.07f), new Vector3(-0.6f, 0.02f, 0.07f), glow);
            return b.ToMesh("gap_" + th.worldStyle + "_" + v);
        }

        // ------------------------------------------------------------------ БОСС И ПОРТАЛ
        static Mesh BossMesh(ThemeDef th)
        {
            var b = new MeshBuilder(1200 + th.worldStyle * 10);
            int st = th.worldStyle;
            Color body = st == 1 ? new Color(0.45f, 0.8f, 1f) :
                         st == 2 ? new Color(0.35f, 0.08f, 0.08f) :
                         st == 3 ? new Color(1f, 0.92f, 0.65f) :
                         st == 4 ? new Color(0.18f, 0.2f, 0.35f) : th.trunk;
            Color core = th.accent;

            // массивный торс + голова
            b.Blob(new Vector3(0, 2.2f, 0), new Vector3(1.5f, 1.3f, 1.1f), 0.14f, body);
            b.Blob(new Vector3(0, 3.6f, 0), new Vector3(0.85f, 0.8f, 0.85f), 0.1f, M(body, 1.15f));
            // светящиеся глаза и ядро
            b.Box(new Vector3(-0.32f, 3.65f, -0.78f), new Vector3(0.24f, 0.14f, 0.08f), core);
            b.Box(new Vector3(0.32f, 3.65f, -0.78f), new Vector3(0.24f, 0.14f, 0.08f), core);
            b.Blob(new Vector3(0, 2.25f, -0.95f), new Vector3(0.42f, 0.42f, 0.2f), 0.05f, core);

            // рога / крылья / пушки по стилю
            for (int s = -1; s <= 1; s += 2)
            {
                if (st == 3) // крылья ангела/серафима
                {
                    b.Box(new Vector3(s * 2.1f, 2.7f, 0.3f), new Vector3(1.8f, 0.9f, 0.18f), Color.white);
                    b.Box(new Vector3(s * 2.4f, 2.1f, 0.35f), new Vector3(1.4f, 0.55f, 0.15f), core);
                }
                else if (st == 4) // кибер-плечи и пушки
                {
                    b.Box(new Vector3(s * 1.85f, 2.5f, -0.2f), new Vector3(0.75f, 0.75f, 1.4f), M(body, 1.25f));
                    b.Box(new Vector3(s * 1.85f, 2.5f, -0.95f), new Vector3(0.35f, 0.35f, 0.1f), core);
                }
                else // рога / ледяные шипы / ветви
                {
                    b.PushTRS(new Vector3(s * 0.65f, 4.1f, 0), new Vector3(0, 0, -s * 28f), Vector3.one);
                    b.Frustum(Vector3.zero, 0.22f, 0.02f, 1.15f, 6, body, core);
                    b.Pop();
                    b.Blob(new Vector3(s * 1.75f, 2.1f, -0.2f), new Vector3(0.55f, 0.75f, 0.55f), 0.18f, M(body, 0.9f));
                }
            }
            return b.ToMesh("boss_" + st);
        }

        static Mesh PortalMesh(ThemeDef th)
        {
            var b = new MeshBuilder(1300);
            Color rim = th.accent;
            Color pillar = M(th.rock, 1.2f);
            float w = GameConfig.LaneWidth * 1.65f;
            b.Frustum(new Vector3(-w, 0, 0), 0.5f, 0.42f, 4.8f, 8, pillar, rim);
            b.Frustum(new Vector3(w, 0, 0), 0.5f, 0.42f, 4.8f, 8, pillar, rim);
            b.Box(new Vector3(0, 4.8f, 0), new Vector3(w * 2.2f, 0.65f, 0.7f), rim, 0, 0, Color.white);
            // внутренняя светящаяся завеса
            b.Quad(new Vector3(-w + 0.3f, 0.1f, 0), new Vector3(w - 0.3f, 0.1f, 0),
                new Vector3(w - 0.3f, 4.5f, 0), new Vector3(-w + 0.3f, 4.5f, 0),
                Color.Lerp(rim, Color.white, 0.5f));
            return b.ToMesh("portal");
        }

        static Mesh EnergyOrb(ThemeDef th)
        {
            var b = new MeshBuilder(1050);
            b.Shade = 0.02f;
            b.Blob(Vector3.zero, new Vector3(0.45f, 0.45f, 0.45f), 0.05f, new Color(0.25f, 0.95f, 1f));
            b.Box(Vector3.zero, new Vector3(0.7f, 0.14f, 0.14f), Color.white);
            b.Box(Vector3.zero, new Vector3(0.14f, 0.7f, 0.14f), Color.white);
            return b.ToMesh("orb");
        }

        // ------------------------------------------------------------------ монета
        static Mesh Coin()
        {
            var b = new MeshBuilder(1000);
            b.Shade = 0.03f;
            Color gold = new Color(1f, 0.78f, 0.12f);
            Color rim = new Color(1f, 0.93f, 0.55f);
            Color inner = new Color(1f, 0.62f, 0.08f);
            b.PushTRS(Vector3.zero, new Vector3(90, 0, 0), Vector3.one);
            b.Frustum(new Vector3(0, -0.05f, 0), 0.34f, 0.34f, 0.1f, 14, gold, gold, 0, 0, true, true, rim);
            b.Frustum(new Vector3(0, 0.05f, 0), 0.2f, 0.2f, 0.02f, 12, inner, inner, 0, 0, true, false, inner);
            b.Frustum(new Vector3(0, -0.07f, 0), 0.2f, 0.2f, 0.02f, 12, inner, inner, 0, 0, false, true, inner);
            b.Pop();
            return b.ToMesh("coin");
        }

        // ------------------------------------------------------------------ небо
        static Mesh Sky(ThemeDef th)
        {
            var b = new MeshBuilder(1100);
            b.Shade = 0f;
            float W = 700f;
            Color bot = th.skyBottom, mid = th.skyMid, top = th.skyTop;
            float y0 = -80f, y1 = 6f, y2 = 45f, y3 = 150f, y4 = 520f;
            b.Quad(new Vector3(-W, y0, 0), new Vector3(W, y0, 0), new Vector3(W, y1, 0), new Vector3(-W, y1, 0), bot, bot, bot, bot);
            b.Quad(new Vector3(-W, y1, 0), new Vector3(W, y1, 0), new Vector3(W, y2, 0), new Vector3(-W, y2, 0), bot, bot, mid, mid);
            b.Quad(new Vector3(-W, y2, 0), new Vector3(W, y2, 0), new Vector3(W, y3, 0), new Vector3(-W, y3, 0), mid, mid, top, top);
            b.Quad(new Vector3(-W, y3, 0), new Vector3(W, y3, 0), new Vector3(W, y4, 0), new Vector3(-W, y4, 0), top, top, top, top);

            Vector3 sp = new Vector3(-70f, 52f, -1f);
            b.Disc(sp, 62f, 28, Color.Lerp(mid, th.sun, 0.18f));
            b.Disc(sp + new Vector3(0, 0, -0.5f), 42f, 28, Color.Lerp(mid, th.sun, 0.4f));
            b.Disc(sp + new Vector3(0, 0, -1f), 26f, 28, th.sun);

            if (th.stars)
            {
                for (int i = 0; i < 90; i++)
                {
                    float x = b.Rand(-300f, 300f), y = b.Rand(40f, 260f);
                    float r = b.Rand(0.5f, 1.4f);
                    b.Disc(new Vector3(x, y, -1.5f), r, 5, Color.Lerp(Color.white, th.skyTop, b.Rand(0f, 0.4f)));
                }
            }

            for (int layer = 0; layer < 2; layer++)
            {
                float z = -3f - layer * 3f;
                Color mc = Color.Lerp(bot, th.ground, 0.45f + layer * 0.3f);
                mc = M(mc, 0.95f - layer * 0.12f);
                float xPrev = -W;
                float hPrev = 6f + b.Rand(0f, 30f);
                for (float x = -W + 45f; x <= W + 45f; x += 45f)
                {
                    float h = 6f + b.Rand(0f, 34f) + layer * 4f;
                    b.Quad(new Vector3(xPrev, -20f, z), new Vector3(x, -20f, z), new Vector3(x, h, z), new Vector3(xPrev, hPrev, z), mc);
                    xPrev = x; hPrev = h;
                }
            }
            return b.ToMesh("sky");
        }
    }
}
