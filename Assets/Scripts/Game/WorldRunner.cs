using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TilkayoRun
{
    public enum Hit { None, Crash, Fall }

    /// <summary>
    /// Бесконечная дорога: игрок стоит на месте, мир едет навстречу.
    /// Управляет сегментами, препятствиями, монетами, тематическим боссом и порталом перехода.
    /// </summary>
    public class WorldRunner : MonoBehaviour
    {
        class Seg { public Transform t; public MeshFilter mf; }

        class Obs
        {
            public Transform t; public MeshFilter mf; public GameObject go;
            public ObsKind kind; public float halfW, halfD, bottom, top;
        }

        class CoinObj { public Transform t; public GameObject go; public MeshFilter mf; public float phase; public float y; }

        public WorldMeshes meshes = new WorldMeshes();
        public WorldMeshes nextMeshes = new WorldMeshes();
        public Action<Vector3> onCoin;
        public Action<Vector3> onOrb;
        public Action onPortalCrossed;
        public bool Busy { get; private set; }
        public bool BossActive { get; private set; }
        public int BossHp { get; private set; }
        public int BossMaxHp { get; private set; }
        public string BossName { get; private set; }
        public Vector3 BossWorldPos { get { return bossObj != null ? bossObj.transform.position : new Vector3(0, 2, 22); } }

        readonly List<Seg> segs = new List<Seg>();
        readonly List<Obs> obsPool = new List<Obs>();
        readonly List<Obs> obsActive = new List<Obs>();
        readonly List<CoinObj> coinPool = new List<CoinObj>();
        readonly List<CoinObj> coinActive = new List<CoinObj>();
        readonly List<CoinObj> orbPool = new List<CoinObj>();
        readonly List<CoinObj> orbActive = new List<CoinObj>();

        Transform skyRoot;
        MeshFilter skyFilter;
        GameObject bossObj;
        MeshFilter bossMf;
        GameObject portalObj;
        MeshFilter portalMf;
        bool portalActive;

        float segOffset, spawnZ;
        System.Random rng = new System.Random();
        float baseSpeed = GameConfig.StartSpeed, maxSpeed = GameConfig.MaxSpeed;
        float currentSpeed = GameConfig.StartSpeed;
        float bossTimer, bossAttackTimer;

        public void Init()
        {
            for (int i = 0; i < GameConfig.SegmentCount; i++)
            {
                var go = new GameObject("Seg" + i);
                go.transform.SetParent(transform, false);
                var s = new Seg { t = go.transform, mf = go.AddComponent<MeshFilter>() };
                var mr = go.AddComponent<MeshRenderer>();
                mr.sharedMaterial = Fx.World;
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                mr.receiveShadows = false;
                segs.Add(s);
            }
            for (int i = 0; i < 42; i++) obsPool.Add(MakeObs(i));
            for (int i = 0; i < 100; i++) coinPool.Add(MakeCoin("Coin" + i, i, Fx.Glow));
            for (int i = 0; i < 12; i++) orbPool.Add(MakeCoin("Orb" + i, i, Fx.Glow));

            var sk = new GameObject("Sky");
            skyRoot = sk.transform;
            skyFilter = sk.AddComponent<MeshFilter>();
            var smr = sk.AddComponent<MeshRenderer>();
            smr.sharedMaterial = Fx.Sky;
            smr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            smr.receiveShadows = false;

            bossObj = new GameObject("Boss");
            bossObj.transform.SetParent(transform, false);
            bossMf = bossObj.AddComponent<MeshFilter>();
            var bmr = bossObj.AddComponent<MeshRenderer>();
            bmr.sharedMaterial = Fx.Glow;
            bmr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            bmr.receiveShadows = false;
            bossObj.SetActive(false);

            portalObj = new GameObject("Portal");
            portalObj.transform.SetParent(transform, false);
            portalMf = portalObj.AddComponent<MeshFilter>();
            var pmr = portalObj.AddComponent<MeshRenderer>();
            pmr.sharedMaterial = Fx.Glow;
            pmr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            pmr.receiveShadows = false;
            portalObj.SetActive(false);
        }

        public Transform SkyTransform { get { return skyRoot; } }

        Obs MakeObs(int i)
        {
            var go = new GameObject("Obs" + i);
            go.transform.SetParent(transform, false);
            var o = new Obs { go = go, t = go.transform, mf = go.AddComponent<MeshFilter>() };
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = Fx.World;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = false;
            go.SetActive(false);
            return o;
        }

        CoinObj MakeCoin(string name, int i, Material mat)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            var mf = go.AddComponent<MeshFilter>();
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = false;
            go.SetActive(false);
            return new CoinObj { go = go, t = go.transform, mf = mf, phase = i * 0.37f };
        }

        // ------------------------------------------------------------ тема
        public IEnumerator BuildTheme(ThemeDef th, float density = 1f)
        {
            Busy = true;
            meshes.DestroyAll();
            yield return StartCoroutine(meshes.Build(th, density));
            ApplyMeshesToPool(meshes);
            Fx.SetThemeGlobals(th);
            Busy = false;
        }

        public IEnumerator PrebuildNextTheme(ThemeDef th)
        {
            nextMeshes.DestroyAll();
            yield return StartCoroutine(nextMeshes.Build(th, 1f));
        }

        public void SwapToNextTheme(ThemeDef th)
        {
            if (!nextMeshes.ready) return;
            var old = meshes;
            meshes = nextMeshes;
            nextMeshes = old;
            nextMeshes.DestroyAll();
            skyFilter.sharedMesh = meshes.sky;
            for (int i = 0; i < coinPool.Count; i++) coinPool[i].mf.sharedMesh = meshes.coin;
            for (int i = 0; i < orbPool.Count; i++) orbPool[i].mf.sharedMesh = meshes.orb;
            // дальние сегменты впереди камеры сразу получат новую геометрию при прокрутке
            for (int i = segs.Count / 2; i < segs.Count; i++)
                segs[i].mf.sharedMesh = meshes.scenery[i % WorldMeshes.SceneryVariants];
        }

        void ApplyMeshesToPool(WorldMeshes m)
        {
            skyFilter.sharedMesh = m.sky;
            for (int i = 0; i < segs.Count; i++) segs[i].mf.sharedMesh = m.scenery[i % WorldMeshes.SceneryVariants];
            for (int i = 0; i < coinPool.Count; i++) coinPool[i].mf.sharedMesh = m.coin;
            for (int i = 0; i < orbPool.Count; i++) orbPool[i].mf.sharedMesh = m.orb;
        }

        public void SetDifficulty(float startSpeed, float maxSpd) { baseSpeed = startSpeed; maxSpeed = maxSpd; }

        // ------------------------------------------------------------ босс и портал
        public static string GetBossName(int worldStyle)
        {
            switch (worldStyle)
            {
                case 1: return "Ледяной Титан";
                case 2: return "Повелитель Пепла";
                case 3: return "Хранитель Небес";
                case 4: return "Кибер-Мех";
                default: return "Лесной Страж";
            }
        }

        public void StartBoss(ThemeDef th)
        {
            BossActive = true;
            BossMaxHp = 5;
            BossHp = BossMaxHp;
            BossName = GetBossName(th.worldStyle);
            bossTimer = 0f;
            bossAttackTimer = 1.2f;
            bossMf.sharedMesh = meshes.boss;
            bossObj.transform.position = new Vector3(0f, 1.5f, 26f);
            bossObj.SetActive(true);
        }

        public void StopBoss()
        {
            BossActive = false;
            if (bossObj != null) bossObj.SetActive(false);
            for (int i = orbActive.Count - 1; i >= 0; i--) ReleaseOrb(i);
        }

        public bool DamageBoss(int dmg)
        {
            if (!BossActive) return false;
            BossHp = Mathf.Max(0, BossHp - dmg);
            if (BossHp <= 0)
            {
                StopBoss();
                return true;
            }
            return false;
        }

        public void SpawnPortal(float z)
        {
            if (meshes.portal == null) return;
            portalMf.sharedMesh = meshes.portal;
            portalObj.transform.position = new Vector3(0f, 0f, z);
            portalObj.SetActive(true);
            portalActive = true;
        }

        // ------------------------------------------------------------ запуск
        public void ResetWorld(bool withGrace)
        {
            for (int i = obsActive.Count - 1; i >= 0; i--) ReleaseObs(i);
            for (int i = coinActive.Count - 1; i >= 0; i--) ReleaseCoin(i);
            for (int i = orbActive.Count - 1; i >= 0; i--) ReleaseOrb(i);
            StopBoss();
            portalActive = false;
            if (portalObj != null) portalObj.SetActive(false);

            segOffset = -20f;
            spawnZ = withGrace ? 75f : 9999f;
            currentSpeed = baseSpeed;
            LayoutSegments();
        }

        void LayoutSegments()
        {
            for (int i = 0; i < segs.Count; i++)
                segs[i].t.position = new Vector3(0, 0, segOffset + i * GameConfig.SegmentLength);
        }

        // ------------------------------------------------------------ тик
        public void Tick(float dt, float speed, bool spawn)
        {
            if (!meshes.ready) return;
            currentSpeed = speed;
            float dz = speed * dt;

            segOffset -= dz;
            while (segOffset < -(GameConfig.SegmentLength + GameConfig.SegmentBack))
            {
                segOffset += GameConfig.SegmentLength;
                var first = segs[0];
                segs.RemoveAt(0);
                segs.Add(first);
                first.mf.sharedMesh = meshes.scenery[rng.Next(WorldMeshes.SceneryVariants)];
            }
            LayoutSegments();

            for (int i = obsActive.Count - 1; i >= 0; i--)
            {
                var o = obsActive[i];
                var p = o.t.position; p.z -= dz; o.t.position = p;
                if (p.z < -14f) ReleaseObs(i);
            }

            float time = Time.time;
            for (int i = coinActive.Count - 1; i >= 0; i--)
            {
                var c = coinActive[i];
                var p = c.t.position; p.z -= dz;
                p.y = c.y + Mathf.Sin(time * 3f + c.phase) * 0.06f;
                c.t.position = p;
                c.t.rotation = Quaternion.Euler(0f, time * 220f + c.phase * 57f, 0f);
                if (p.z < -14f) ReleaseCoin(i);
            }

            for (int i = orbActive.Count - 1; i >= 0; i--)
            {
                var c = orbActive[i];
                var p = c.t.position; p.z -= dz;
                p.y = c.y + Mathf.Sin(time * 5f + c.phase) * 0.1f;
                c.t.position = p;
                c.t.rotation = Quaternion.Euler(time * 180f, time * 260f, 0f);
                if (p.z < -14f) ReleaseOrb(i);
            }

            if (portalActive)
            {
                var pp = portalObj.transform.position;
                pp.z -= dz;
                portalObj.transform.position = pp;
                if (pp.z <= 0.5f)
                {
                    portalActive = false;
                    portalObj.SetActive(false);
                    if (onPortalCrossed != null) onPortalCrossed();
                }
            }

            if (BossActive)
            {
                bossTimer += dt;
                float bx = Mathf.Sin(bossTimer * 1.5f) * GameConfig.LaneWidth;
                float by = 0.6f + Mathf.Sin(bossTimer * 3.2f) * 0.35f;
                bossObj.transform.position = new Vector3(bx, by, 24f);

                bossAttackTimer -= dt;
                if (bossAttackTimer <= 0f)
                {
                    bossAttackTimer = Mathf.Lerp(1.85f, 1.3f, Mathf.Clamp01((speed - baseSpeed) / 15f));
                    SpawnBossWave();
                }
            }
            else if (spawn && !portalActive)
            {
                spawnZ -= dz;
                float diff = Mathf.Clamp01((speed - baseSpeed) / Mathf.Max(1f, maxSpeed - baseSpeed));
                int guard = 0;
                while (spawnZ < GameConfig.SpawnAhead && guard++ < 4)
                {
                    float timeGap = Mathf.Lerp(1.9f, 1.05f, diff) + Rand(0f, 0.45f * (1f - diff));
                    float spacing = Mathf.Max(13f, timeGap * speed);
                    SpawnRow(spawnZ, spacing, diff);
                    spawnZ += spacing;
                }
            }
        }

        void SpawnBossWave()
        {
            int safeLane = rng.Next(3);
            for (int l = 0; l < 3; l++)
            {
                if (l == safeLane)
                {
                    PlaceOrb(l - 1, 38f, 0.85f);
                }
                else
                {
                    ObsKind k = rng.NextDouble() < 0.5 ? ObsKind.LowSpecial : (rng.NextDouble() < 0.5 ? ObsKind.Branch : ObsKind.Rock);
                    PlaceObs(k, l - 1, 38f);
                }
            }
        }

        float Rand(float a, float b) { return a + (b - a) * (float)rng.NextDouble(); }

        // ------------------------------------------------------------ пулы
        Obs GetObs()
        {
            for (int i = 0; i < obsPool.Count; i++)
                if (!obsPool[i].go.activeSelf) return obsPool[i];
            return null;
        }

        void ReleaseObs(int activeIdx)
        {
            var o = obsActive[activeIdx];
            o.go.SetActive(false);
            obsActive.RemoveAt(activeIdx);
        }

        void ReleaseCoin(int activeIdx)
        {
            var c = coinActive[activeIdx];
            c.go.SetActive(false);
            coinActive.RemoveAt(activeIdx);
        }

        void ReleaseOrb(int activeIdx)
        {
            var c = orbActive[activeIdx];
            c.go.SetActive(false);
            orbActive.RemoveAt(activeIdx);
        }

        void PlaceObs(ObsKind kind, int lane, float z)
        {
            var o = GetObs();
            if (o == null) return;
            o.kind = kind;
            o.halfW = 0.85f;
            int variant = rng.Next(3);
            switch (kind)
            {
                case ObsKind.Log:
                case ObsKind.LowSpecial:
                    o.halfD = 0.58f; o.bottom = 0f; o.top = 0.88f; break;
                case ObsKind.Rock:
                    o.halfD = 0.72f; o.bottom = 0f; o.top = 0.94f; break;
                case ObsKind.Branch:
                case ObsKind.Beam:
                    o.halfD = 0.45f; o.bottom = 1.05f; o.top = 3.4f; break;
                case ObsKind.Wall:
                    o.halfD = 0.85f; o.bottom = 0f; o.top = 3.5f; break;
                default:
                    o.halfD = 1.5f; o.bottom = 0f; o.top = 0f; break;
            }
            o.mf.sharedMesh = meshes.GetObstacle(kind, variant);
            o.t.position = new Vector3(lane * GameConfig.LaneWidth, 0f, z);
            o.t.rotation = Quaternion.identity;
            o.go.SetActive(true);
            obsActive.Add(o);
        }

        void PlaceCoin(int lane, float z, float y)
        {
            CoinObj c = null;
            for (int i = 0; i < coinPool.Count; i++) if (!coinPool[i].go.activeSelf) { c = coinPool[i]; break; }
            if (c == null) return;
            c.y = y;
            c.t.position = new Vector3(lane * GameConfig.LaneWidth, y, z);
            c.go.SetActive(true);
            coinActive.Add(c);
        }

        void PlaceOrb(int lane, float z, float y)
        {
            CoinObj c = null;
            for (int i = 0; i < orbPool.Count; i++) if (!orbPool[i].go.activeSelf) { c = orbPool[i]; break; }
            if (c == null) return;
            c.y = y;
            c.t.position = new Vector3(lane * GameConfig.LaneWidth, y, z);
            c.go.SetActive(true);
            orbActive.Add(c);
        }

        // ------------------------------------------------------------ генерация рядов
        static readonly ObsKind[] Passable =
        {
            ObsKind.Log, ObsKind.Rock, ObsKind.LowSpecial,
            ObsKind.Branch, ObsKind.Beam, ObsKind.Gap
        };

        ObsKind RandomKind(bool allowWall)
        {
            float r = (float)rng.NextDouble();
            if (allowWall && r < 0.16f) return ObsKind.Wall;
            return Passable[rng.Next(Passable.Length)];
        }

        static bool IsJumpable(ObsKind k)
        {
            return k == ObsKind.Log || k == ObsKind.Rock || k == ObsKind.LowSpecial || k == ObsKind.Gap;
        }

        static bool IsSlideable(ObsKind k)
        {
            return k == ObsKind.Branch || k == ObsKind.Beam;
        }

        void SpawnRow(float z, float spacing, float diff)
        {
            var kinds = new int[3] { -1, -1, -1 };
            float r = (float)rng.NextDouble();
            float p1 = 0.40f - 0.14f * diff;
            float p2 = p1 + 0.34f;
            int pattern = r < p1 ? 1 : (r < p2 ? 2 : 3);
            if (pattern == 3 && diff < 0.12f) pattern = 2;

            int free = -1;
            if (pattern == 1)
            {
                kinds[rng.Next(3)] = (int)RandomKind(true);
            }
            else if (pattern == 2)
            {
                free = rng.Next(3);
                for (int l = 0; l < 3; l++) if (l != free) kinds[l] = (int)RandomKind(true);
            }
            else
            {
                bool same = rng.NextDouble() < 0.22;
                ObsKind k0 = Passable[rng.Next(Passable.Length)];
                for (int l = 0; l < 3; l++) kinds[l] = (int)(same ? k0 : Passable[rng.Next(Passable.Length)]);
            }

            int walls = 0;
            for (int l = 0; l < 3; l++) if (kinds[l] == (int)ObsKind.Wall) walls++;
            if (walls >= 3) kinds[rng.Next(3)] = (int)ObsKind.Log;

            for (int l = 0; l < 3; l++)
                if (kinds[l] >= 0) PlaceObs((ObsKind)kinds[l], l - 1, z);

            // Монеты: по свободной полосе + точная парабола прыжка над нижними препятствиями!
            int coinLane = free;
            if (coinLane < 0)
            {
                for (int l = 0; l < 3; l++) if (kinds[l] < 0) { coinLane = l; break; }
            }
            if (coinLane < 0)
            {
                for (int l = 0; l < 3; l++) if (kinds[l] != (int)ObsKind.Wall) { coinLane = l; break; }
            }

            if (rng.NextDouble() < 0.7 && spacing > 15f && coinLane >= 0)
            {
                float z0 = z + 4.5f, z1 = z + spacing - 4.5f;
                for (float cz = z0; cz <= z1; cz += 1.8f) PlaceCoin(coinLane - 1, cz, 0.72f);
            }

            float tUp = GameConfig.JumpVelocity / GameConfig.Gravity;
            for (int l = 0; l < 3; l++)
            {
                if (kinds[l] < 0) continue;
                var k = (ObsKind)kinds[l];
                if (IsJumpable(k) && rng.NextDouble() < 0.55)
                {
                    // Точная траектория прыжка при текущей скорости
                    for (int i = -2; i <= 2; i++)
                    {
                        float tRel = (i / 2f) * tUp * 0.85f;
                        float tFromStart = tUp + tRel;
                        float py = GameConfig.JumpVelocity * tFromStart - 0.5f * GameConfig.Gravity * tFromStart * tFromStart;
                        PlaceCoin(l - 1, z + tRel * currentSpeed, py + 0.55f);
                    }
                }
                else if (IsSlideable(k) && rng.NextDouble() < 0.55)
                {
                    for (int i = -1; i <= 1; i++) PlaceCoin(l - 1, z + i * 1.5f, 0.42f);
                }
            }
        }

        // ------------------------------------------------------------ столкновения, монеты, сферы
        public Hit CheckHit(PlayerController p)
        {
            for (int i = 0; i < obsActive.Count; i++)
            {
                var o = obsActive[i];
                var pos = o.t.position;
                float dz = Mathf.Abs(pos.z);
                if (dz > o.halfD + 0.4f) continue;
                float dx = Mathf.Abs(pos.x - p.X);
                if (dx > o.halfW + p.HalfW) continue;

                if (o.kind == ObsKind.Gap)
                {
                    if (dz < o.halfD - 0.3f && p.Y < 0.12f) return Hit.Fall;
                    continue;
                }
                float pBottom = p.Y;
                float pTop = p.Y + (p.Sliding ? 0.55f : 1.25f);
                if (pBottom < o.top - 0.05f && pTop > o.bottom + 0.05f) return Hit.Crash;
            }
            return Hit.None;
        }

        public int CollectCoins(PlayerController p)
        {
            int n = 0;
            for (int i = coinActive.Count - 1; i >= 0; i--)
            {
                var c = coinActive[i];
                var pos = c.t.position;
                if (Mathf.Abs(pos.z) > 0.85f) continue;
                if (Mathf.Abs(pos.x - p.X) > 0.85f) continue;
                float mid = p.Y + (p.Sliding ? 0.3f : 0.65f);
                if (Mathf.Abs(pos.y - mid) > 1.0f) continue;
                if (onCoin != null) onCoin(pos);
                ReleaseCoin(i);
                n++;
            }
            return n;
        }

        public int CollectOrbs(PlayerController p)
        {
            int n = 0;
            for (int i = orbActive.Count - 1; i >= 0; i--)
            {
                var c = orbActive[i];
                var pos = c.t.position;
                if (Mathf.Abs(pos.z) > 0.9f) continue;
                if (Mathf.Abs(pos.x - p.X) > 0.9f) continue;
                float mid = p.Y + (p.Sliding ? 0.3f : 0.65f);
                if (Mathf.Abs(pos.y - mid) > 1.1f) continue;
                if (onOrb != null) onOrb(pos);
                ReleaseOrb(i);
                n++;
            }
            return n;
        }
    }
}
