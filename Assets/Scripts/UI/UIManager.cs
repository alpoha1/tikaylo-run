using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TilkayoRun
{
    /// <summary>Главное меню, HUD, пауза, итоги забега, настройки. Всё строится из кода.</summary>
    public class UIManager : MonoBehaviour
    {
        GameController gc;
        Canvas canvas;
        RectTransform safe;
        Rect lastSafe;

        RectTransform menu, hud, pause, over, settings, loading;
        RectTransform levelBox, playBtnRt;
        Text menuBest, menuCoins, menuLevel, menuLevelSub, menuVersion;
        Text hudDist, hudCoins, countdown, toast, overTitle, overNew, overScore, overDist, overCoins, overBest;
        RectTransform bossBarRoot, bossHpFill, locBannerRoot;
        Text bossNameText, locBannerText;
        int lastDist = -1, lastCoins = -1;
        Coroutine toastRoutine, pulseRoutine, bannerRoutine;
        public ShopUI shop;

        public static Color Dark(Color c, float f) { return new Color(c.r * f, c.g * f, c.b * f, 1f); }

        public void Build(GameController controller)
        {
            gc = controller;

            var cgo = new GameObject("UI");
            cgo.transform.SetParent(transform, false);
            canvas = cgo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            var scaler = cgo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(720, 1280);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            scaler.referencePixelsPerUnit = 100f;
            cgo.AddComponent<GraphicRaycaster>();

            safe = UIKit.NewRect("SafeArea", cgo.transform);
            UIKit.Fill(safe);

            BuildMenu();
            BuildHud();
            BuildPause();
            BuildOver();
            BuildSettings();

            shop = new ShopUI();
            shop.Build(safe, this, gc);

            // тост и загрузка поверх всего
            var trt = UIKit.NewRect("Toast", safe);
            UIKit.At(trt, new Vector2(0.5f, 0), new Vector2(0, 190), new Vector2(640, 86));
            var tb = trt.gameObject.AddComponent<Image>();
            tb.sprite = UIKit.Round; tb.type = Image.Type.Sliced; tb.color = new Color(0, 0, 0, 0.85f); tb.raycastTarget = false;
            toast = UIKit.Label(trt, "", 28, Color.white);
            toast.resizeTextForBestFit = true; toast.resizeTextMinSize = 14; toast.resizeTextMaxSize = 28;
            toast.rectTransform.offsetMin = new Vector2(16, 6); toast.rectTransform.offsetMax = new Vector2(-16, -6);
            trt.gameObject.SetActive(false);

            loading = UIKit.Box(safe, "Loading", new Color32(16, 12, 30, 255), false);
            UIKit.Fill(loading);
            var lt = UIKit.Label(loading, "ТИЛКАЙО <color=#FFC53D>RUN</color>", 96, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold, true);
            lt.resizeTextForBestFit = true; lt.resizeTextMinSize = 40; lt.resizeTextMaxSize = 96;
            UIKit.At(lt.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 80), new Vector2(680, 160));
            var lt2 = UIKit.Label(loading, "Загрузка мира…", 38, new Color(1, 1, 1, 0.8f));
            UIKit.At(lt2.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -40), new Vector2(680, 70));

            HideAll();
        }

        void Update()
        {
            if (Time.frameCount % 30 == 0)
            {
                Rect sa = Screen.safeArea;
                if (sa != lastSafe && Screen.width > 0)
                {
                    lastSafe = sa;
                    safe.anchorMin = new Vector2(sa.xMin / Screen.width, sa.yMin / Screen.height);
                    safe.anchorMax = new Vector2(sa.xMax / Screen.width, sa.yMax / Screen.height);
                    safe.offsetMin = safe.offsetMax = Vector2.zero;
                }
            }
        }

        void HideAll()
        {
            menu.gameObject.SetActive(false); hud.gameObject.SetActive(false); pause.gameObject.SetActive(false);
            over.gameObject.SetActive(false); settings.gameObject.SetActive(false);
            if (shop != null) shop.Hide();
        }

        // ============================================================ меню
        void BuildMenu()
        {
            menu = UIKit.NewRect("Menu", safe); UIKit.Fill(menu);

            var title = UIKit.Label(menu, "ТИЛКАЙО <color=#FFC53D>RUN</color>", 106, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold, true);
            title.resizeTextForBestFit = true; title.resizeTextMinSize = 40; title.resizeTextMaxSize = 106;
            UIKit.At(title.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -210), new Vector2(680, 150));
            var sub = UIKit.Label(menu, "Беги по тропам миров, собирай монеты!", 28, new Color(1, 1, 1, 0.85f), TextAnchor.MiddleCenter, FontStyle.Normal, true);
            sub.resizeTextForBestFit = true; sub.resizeTextMinSize = 14; sub.resizeTextMaxSize = 28;
            UIKit.At(sub.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -300), new Vector2(680, 48));

            // рекорд
            var rec = UIKit.Box(menu, "RecordPill", new Color(0, 0, 0, 0.5f));
            UIKit.At(rec, new Vector2(0, 1), new Vector2(0, 1), new Vector2(20, -20), new Vector2(330, 70));
            menuBest = UIKit.Label(rec, "РЕКОРД: 0", 28, Color.white);
            menuBest.resizeTextForBestFit = true; menuBest.resizeTextMinSize = 14; menuBest.resizeTextMaxSize = 28;
            menuBest.rectTransform.offsetMin = new Vector2(12, 4); menuBest.rectTransform.offsetMax = new Vector2(-12, -4);

            // монеты
            var cp = UIKit.Box(menu, "CoinPill", new Color(0, 0, 0, 0.5f));
            UIKit.At(cp, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-20, -20), new Vector2(270, 70));
            var ci = UIKit.CoinIcon(cp, 44);
            UIKit.At(ci.rectTransform, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(16, 0), new Vector2(44, 44));
            menuCoins = UIKit.Label(cp, "0", 34, UIKit.Gold, TextAnchor.MiddleRight);
            menuCoins.resizeTextForBestFit = true; menuCoins.resizeTextMinSize = 16; menuCoins.resizeTextMaxSize = 34;
            menuCoins.rectTransform.offsetMin = new Vector2(70, 0); menuCoins.rectTransform.offsetMax = new Vector2(-20, 0);

            // кнопки
            var play = UIKit.MakeButton(menu, "НАЧАТЬ ЗАБЕГ", new Vector2(600, 150), UIKit.Green, () => gc.StartRun(), 52);
            playBtnRt = (RectTransform)play.transform;
            UIKit.At(playBtnRt, new Vector2(0.5f, 0), new Vector2(0, 515), new Vector2(600, 150));

            // выбор уровня (скрывается при autoLevel == true)
            levelBox = UIKit.Box(menu, "LevelBox", new Color(0, 0, 0, 0.55f));
            UIKit.At(levelBox, new Vector2(0.5f, 0), new Vector2(0, 368), new Vector2(600, 100));
            var prev = UIKit.MakeButton(levelBox, "<", new Vector2(80, 80), UIKit.Blue, () => gc.ChangeLevel(-1), 44);
            UIKit.At((RectTransform)prev.transform, new Vector2(0, 0.5f), new Vector2(10, 0), new Vector2(80, 80));
            var next = UIKit.MakeButton(levelBox, ">", new Vector2(80, 80), UIKit.Blue, () => gc.ChangeLevel(1), 44);
            UIKit.At((RectTransform)next.transform, new Vector2(1, 0.5f), new Vector2(-10, 0), new Vector2(80, 80));
            menuLevel = UIKit.Label(levelBox, "Уровень 1: Закатный лес", 28, Color.white);
            menuLevel.resizeTextForBestFit = true; menuLevel.resizeTextMinSize = 14; menuLevel.resizeTextMaxSize = 28;
            menuLevel.rectTransform.offsetMin = new Vector2(100, 34); menuLevel.rectTransform.offsetMax = new Vector2(-100, -4);
            menuLevelSub = UIKit.Label(levelBox, "", 20, new Color(1, 1, 1, 0.72f), TextAnchor.MiddleCenter, FontStyle.Normal);
            menuLevelSub.resizeTextForBestFit = true; menuLevelSub.resizeTextMinSize = 12; menuLevelSub.resizeTextMaxSize = 20;
            menuLevelSub.rectTransform.offsetMin = new Vector2(100, 4); menuLevelSub.rectTransform.offsetMax = new Vector2(-100, -64);

            var skins = UIKit.MakeButton(menu, "СКИНЫ И КЕЙСЫ", new Vector2(600, 108), UIKit.Orange, () => gc.OpenShop(), 40);
            UIKit.At((RectTransform)skins.transform, new Vector2(0.5f, 0), new Vector2(0, 244), new Vector2(600, 108));
            var set = UIKit.MakeButton(menu, "НАСТРОЙКИ", new Vector2(600, 98), UIKit.Blue, () => ShowSettings(true), 38);
            UIKit.At((RectTransform)set.transform, new Vector2(0.5f, 0), new Vector2(0, 124), new Vector2(600, 98));

            menuVersion = UIKit.Label(menu, "v" + GameConfig.Version, 24, new Color(1, 1, 1, 0.7f), TextAnchor.MiddleCenter, FontStyle.Normal, true);
            UIKit.At(menuVersion.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 38), new Vector2(400, 40));
        }

        public void RefreshMenu()
        {
            var d = SaveSystem.Data;
            menuBest.text = "РЕКОРД: " + d.bestScore;
            menuCoins.text = d.coins.ToString();

            bool auto = d.autoLevel;
            levelBox.gameObject.SetActive(!auto);
            playBtnRt.anchoredPosition = new Vector2(0, auto ? 440f : 515f);

            if (!auto)
            {
                var th = Themes.All[d.level];
                menuLevel.text = "Локация " + (d.level + 1) + ": " + th.name;
                int next = d.level + 1;
                if (next < Themes.All.Length && next > d.unlockedLevel)
                    menuLevelSub.text = "Следующая откроется на " + Themes.All[next].unlockDistance + " м (лучший: " + d.bestDistance + " м)";
                else
                    menuLevelSub.text = d.level == Themes.All.Length - 1 ? "Все локации открыты" : "Бесконечный режим";
            }
        }

        public void ShowMenu()
        {
            HideAll();
            RefreshMenu();
            menu.gameObject.SetActive(true);
        }

        // ============================================================ HUD
        void BuildHud()
        {
            hud = UIKit.NewRect("HUD", safe); UIKit.Fill(hud);
            hudDist = UIKit.Label(hud, "0 м", 60, Color.white, TextAnchor.MiddleLeft, FontStyle.Bold, true);
            hudDist.resizeTextForBestFit = true; hudDist.resizeTextMinSize = 26; hudDist.resizeTextMaxSize = 60;
            UIKit.At(hudDist.rectTransform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(28, -24), new Vector2(310, 86));

            var cp = UIKit.Box(hud, "CoinPill", new Color(0, 0, 0, 0.45f));
            UIKit.At(cp, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-128, -28), new Vector2(226, 70));
            var ci = UIKit.CoinIcon(cp, 42);
            UIKit.At(ci.rectTransform, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(14, 0), new Vector2(42, 42));
            hudCoins = UIKit.Label(cp, "0", 36, UIKit.Gold, TextAnchor.MiddleRight);
            hudCoins.resizeTextForBestFit = true; hudCoins.resizeTextMinSize = 18; hudCoins.resizeTextMaxSize = 36;
            hudCoins.rectTransform.offsetMin = new Vector2(60, 0); hudCoins.rectTransform.offsetMax = new Vector2(-18, 0);

            var pb = UIKit.MakeButton(hud, "II", new Vector2(88, 88), new Color(0.15f, 0.12f, 0.25f, 0.9f), () => gc.Pause(), 44);
            UIKit.At((RectTransform)pb.transform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-20, -21), new Vector2(88, 88));

            // Полоса HP босса
            bossBarRoot = UIKit.Box(hud, "BossBar", new Color(0, 0, 0, 0.65f));
            UIKit.At(bossBarRoot, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -128), new Vector2(540, 74));
            bossNameText = UIKit.Label(bossBarRoot, "БОСС", 26, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold, true);
            UIKit.At(bossNameText.rectTransform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -4), new Vector2(500, 32));
            var barBg = UIKit.Box(bossBarRoot, "Bg", new Color(0.2f, 0.08f, 0.1f, 0.9f));
            UIKit.At(barBg, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 10), new Vector2(490, 24));
            bossHpFill = UIKit.Box(barBg, "Fill", UIKit.Red);
            bossHpFill.anchorMin = new Vector2(0, 0); bossHpFill.anchorMax = new Vector2(1, 1);
            bossHpFill.offsetMin = new Vector2(2, 2); bossHpFill.offsetMax = new Vector2(-2, -2);
            bossBarRoot.gameObject.SetActive(false);

            // Баннер перехода локации
            locBannerRoot = UIKit.Box(hud, "LocBanner", new Color(0.08f, 0.06f, 0.16f, 0.88f));
            UIKit.At(locBannerRoot, new Vector2(0.5f, 0.5f), new Vector2(0, 220), new Vector2(620, 110));
            locBannerText = UIKit.Label(locBannerRoot, "", 40, UIKit.Gold, TextAnchor.MiddleCenter, FontStyle.Bold, true);
            locBannerText.resizeTextForBestFit = true; locBannerText.resizeTextMinSize = 18; locBannerText.resizeTextMaxSize = 40;
            locBannerText.rectTransform.offsetMin = new Vector2(20, 8); locBannerText.rectTransform.offsetMax = new Vector2(-20, -8);
            locBannerRoot.gameObject.SetActive(false);

            countdown = UIKit.Label(hud, "", 220, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold, true);
            UIKit.At(countdown.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 120), new Vector2(500, 300));
        }

        public void ShowHud()
        {
            HideAll();
            lastDist = -1; lastCoins = -1;
            UpdateHud(0, 0);
            countdown.text = "";
            if (bossBarRoot != null) bossBarRoot.gameObject.SetActive(false);
            if (locBannerRoot != null) locBannerRoot.gameObject.SetActive(false);
            hud.gameObject.SetActive(true);
        }

        public void UpdateHud(int dist, int coins)
        {
            if (dist != lastDist) { lastDist = dist; hudDist.text = dist + " м"; }
            if (coins != lastCoins) { lastCoins = coins; hudCoins.text = coins.ToString(); }
        }

        public void SetBossHud(bool active, string bossName, int hp, int maxHp)
        {
            if (bossBarRoot == null) return;
            bossBarRoot.gameObject.SetActive(active);
            if (active)
            {
                bossNameText.text = bossName + "  (" + hp + "/" + maxHp + ")";
                float f = maxHp > 0 ? Mathf.Clamp01((float)hp / maxHp) : 0f;
                bossHpFill.anchorMax = new Vector2(f, 1f);
            }
        }

        public void ShowLocationBanner(string locName, Color accent)
        {
            if (bannerRoutine != null) StopCoroutine(bannerRoutine);
            bannerRoutine = StartCoroutine(BannerRoutine(locName, accent));
        }

        IEnumerator BannerRoutine(string locName, Color accent)
        {
            locBannerText.text = "НОВАЯ ЛОКАЦИЯ\n" + locName.ToUpper();
            locBannerText.color = Color.Lerp(accent, Color.white, 0.35f);
            locBannerRoot.gameObject.SetActive(true);
            locBannerRoot.localScale = new Vector3(0.8f, 0.8f, 1f);
            float t = 0f;
            while (t < 0.25f)
            {
                t += Time.deltaTime;
                float s = Mathf.Lerp(0.8f, 1.05f, t / 0.25f);
                locBannerRoot.localScale = new Vector3(s, s, 1f);
                yield return null;
            }
            locBannerRoot.localScale = Vector3.one;
            yield return new WaitForSeconds(2.0f);
            locBannerRoot.gameObject.SetActive(false);
        }

        public void SetCountdown(string s) { countdown.text = s; }

        // ============================================================ пауза
        void BuildPause()
        {
            pause = UIKit.Box(safe, "Pause", new Color(0, 0, 0, 0.72f), false);
            UIKit.Fill(pause);
            var card = UIKit.Box(pause, "Card", UIKit.Panel);
            UIKit.At(card, new Vector2(0.5f, 0.5f), new Vector2(0, 0), new Vector2(600, 620));
            var t = UIKit.Label(card, "ПАУЗА", 76, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold, true);
            UIKit.At(t.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -80), new Vector2(560, 110));
            var a = UIKit.MakeButton(card, "ПРОДОЛЖИТЬ", new Vector2(480, 110), UIKit.Green, () => gc.Resume(), 40);
            UIKit.At((RectTransform)a.transform, new Vector2(0.5f, 1), new Vector2(0, -230), new Vector2(480, 110));
            var b = UIKit.MakeButton(card, "ЗАНОВО", new Vector2(480, 100), UIKit.Orange, () => gc.Restart(), 38);
            UIKit.At((RectTransform)b.transform, new Vector2(0.5f, 1), new Vector2(0, -370), new Vector2(480, 100));
            var c = UIKit.MakeButton(card, "В МЕНЮ", new Vector2(480, 100), UIKit.Blue, () => gc.GoMenu(), 38);
            UIKit.At((RectTransform)c.transform, new Vector2(0.5f, 1), new Vector2(0, -495), new Vector2(480, 100));
        }

        public void ShowPause(bool on) { pause.gameObject.SetActive(on); }

        // ============================================================ итоги забега (без наложений!)
        void BuildOver()
        {
            over = UIKit.Box(safe, "GameOver", new Color(0, 0, 0, 0.78f), false);
            UIKit.Fill(over);
            var card = UIKit.Box(over, "Card", UIKit.Panel);
            UIKit.At(card, new Vector2(0.5f, 0.5f), new Vector2(0, 0), new Vector2(640, 920));

            overTitle = UIKit.Label(card, "ЗАБЕГ ОКОНЧЕН", 54, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold, true);
            overTitle.resizeTextForBestFit = true; overTitle.resizeTextMinSize = 26; overTitle.resizeTextMaxSize = 54;
            UIKit.At(overTitle.rectTransform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -28), new Vector2(590, 74));

            overNew = UIKit.Label(card, "Новый рекорд!", 42, UIKit.Gold, TextAnchor.MiddleCenter, FontStyle.Bold, true);
            UIKit.At(overNew.rectTransform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -104), new Vector2(590, 56));

            var sl = UIKit.Label(card, "РЕЗУЛЬТАТ", 28, new Color(1, 1, 1, 0.7f));
            UIKit.At(sl.rectTransform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -168), new Vector2(500, 38));

            overScore = UIKit.Label(card, "0", 112, UIKit.Orange, TextAnchor.MiddleCenter, FontStyle.Bold, true);
            overScore.resizeTextForBestFit = true; overScore.resizeTextMinSize = 48; overScore.resizeTextMaxSize = 112;
            UIKit.At(overScore.rectTransform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -208), new Vector2(560, 130));

            overDist = Row(card, "Расстояние", -360);
            overCoins = Row(card, "Собрано монет", -428);
            overBest = Row(card, "Лучший рекорд", -496);

            var again = UIKit.MakeButton(card, "ИГРАТЬ СНОВА", new Vector2(520, 108), UIKit.Green, () => gc.Restart(), 40);
            UIKit.At((RectTransform)again.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 152), new Vector2(520, 108));
            var menuBtn = UIKit.MakeButton(card, "В МЕНЮ", new Vector2(520, 96), UIKit.Blue, () => gc.GoMenu(), 38);
            UIKit.At((RectTransform)menuBtn.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 36), new Vector2(520, 96));
        }

        Text Row(Transform p, string label, float topY)
        {
            var row = UIKit.NewRect("Row", p);
            UIKit.At(row, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, topY), new Vector2(540, 56));
            var l = UIKit.Label(row, label, 30, new Color(1, 1, 1, 0.85f), TextAnchor.MiddleLeft, FontStyle.Normal);
            l.resizeTextForBestFit = true; l.resizeTextMinSize = 16; l.resizeTextMaxSize = 30;
            l.rectTransform.anchorMin = new Vector2(0, 0); l.rectTransform.anchorMax = new Vector2(0.65f, 1);
            l.rectTransform.offsetMin = Vector2.zero; l.rectTransform.offsetMax = Vector2.zero;

            var v = UIKit.Label(row, "0", 34, Color.white, TextAnchor.MiddleRight, FontStyle.Bold);
            v.resizeTextForBestFit = true; v.resizeTextMinSize = 16; v.resizeTextMaxSize = 34;
            v.rectTransform.anchorMin = new Vector2(0.65f, 0); v.rectTransform.anchorMax = new Vector2(1, 1);
            v.rectTransform.offsetMin = Vector2.zero; v.rectTransform.offsetMax = Vector2.zero;
            return v;
        }

        public void ShowGameOver(int score, int dist, int coins, int best, bool isNew)
        {
            HideAll();
            overScore.text = score.ToString();
            overDist.text = dist + " м";
            overCoins.text = coins.ToString();
            overBest.text = best.ToString();
            overNew.gameObject.SetActive(isNew);
            overTitle.text = "ЗАБЕГ ОКОНЧЕН";
            over.gameObject.SetActive(true);
            if (pulseRoutine != null) StopCoroutine(pulseRoutine);
            if (isNew) pulseRoutine = StartCoroutine(Pulse(overNew.rectTransform));
        }

        IEnumerator Pulse(RectTransform rt)
        {
            float t = 0;
            while (rt != null && rt.gameObject.activeInHierarchy)
            {
                t += Time.unscaledDeltaTime;
                float s = 1f + Mathf.Sin(t * 7f) * 0.08f;
                rt.localScale = new Vector3(s, s, 1f);
                yield return null;
            }
        }

        // ============================================================ настройки
        void BuildSettings()
        {
            settings = UIKit.Box(safe, "Settings", new Color32(20, 16, 36, 250), false);
            UIKit.Fill(settings);
            var t = UIKit.Label(settings, "НАСТРОЙКИ", 68, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold, true);
            UIKit.At(t.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -90), new Vector2(660, 100));

            RectTransform content;
            var sr = UIKit.MakeScroll(settings, out content);
            var srt = (RectTransform)sr.transform;
            srt.anchorMin = Vector2.zero; srt.anchorMax = Vector2.one;
            srt.offsetMin = new Vector2(20, 190); srt.offsetMax = new Vector2(-20, -170);

            float y = -50;
            SwitchRow(content, y, "Звуки", () => SaveSystem.Data.sfxOn, v => { SaveSystem.Data.sfxOn = v; }); y -= 105;
            SliderRow(content, y, "Громкость эффектов", SaveSystem.Data.sfxVolume, v => { SaveSystem.Data.sfxVolume = v; }, true); y -= 130;
            SwitchRow(content, y, "Музыка", () => SaveSystem.Data.musicOn, v => { SaveSystem.Data.musicOn = v; gc.ApplyAudio(); }); y -= 105;
            SliderRow(content, y, "Громкость музыки", SaveSystem.Data.musicVolume, v => { SaveSystem.Data.musicVolume = v; gc.ApplyAudio(); }, false); y -= 130;
            SwitchRow(content, y, "Вибрация", () => SaveSystem.Data.vibration, v => { SaveSystem.Data.vibration = v; if (v) AudioManager.Vibrate(); }); y -= 115;
            SwitchRow(content, y, "Авто-смена локаций", () => SaveSystem.Data.autoLevel, v => { SaveSystem.Data.autoLevel = v; }); y -= 115;

            content.sizeDelta = new Vector2(0, Mathf.Abs(y) + 40);

            var back = UIKit.MakeButton(settings, "НАЗАД", new Vector2(420, 100), UIKit.Orange, () => ShowSettings(false), 42);
            UIKit.At((RectTransform)back.transform, new Vector2(0.5f, 0), new Vector2(0, 65), new Vector2(420, 100));
        }

        void SwitchRow(Transform parent, float y, string label, System.Func<bool> get, System.Action<bool> set)
        {
            var l = UIKit.Label(parent, label, 32, Color.white, TextAnchor.MiddleLeft);
            l.resizeTextForBestFit = true; l.resizeTextMinSize = 16; l.resizeTextMaxSize = 32;
            UIKit.At(l.rectTransform, new Vector2(0.5f, 1), new Vector2(-105, y), new Vector2(410, 74));
            Button b = null;
            UnityEngine.Events.UnityAction apply = null;
            b = UIKit.MakeButton(parent, get() ? "ВКЛ" : "ВЫКЛ", new Vector2(180, 74), get() ? UIKit.Green : UIKit.Red, null, 30);
            UIKit.At((RectTransform)b.transform, new Vector2(0.5f, 1), new Vector2(220, y), new Vector2(180, 74));
            var txt = b.GetComponentInChildren<Text>();
            var img = b.GetComponent<Image>();
            apply = () =>
            {
                bool nv = !get();
                set(nv);
                txt.text = nv ? "ВКЛ" : "ВЫКЛ";
                img.color = nv ? UIKit.Green : UIKit.Red;
                SaveSystem.Commit();
            };
            b.onClick.AddListener(apply);
        }

        void SliderRow(Transform parent, float y, string label, float value, System.Action<float> set, bool sfxTick)
        {
            var l = UIKit.Label(parent, label, 28, new Color(1, 1, 1, 0.9f), TextAnchor.MiddleLeft, FontStyle.Normal);
            UIKit.At(l.rectTransform, new Vector2(0.5f, 1), new Vector2(0, y + 12), new Vector2(610, 42));
            var s = UIKit.MakeSlider(parent, value, null, new Vector2(600, 56));
            UIKit.At((RectTransform)s.transform, new Vector2(0.5f, 1), new Vector2(0, y - 38), new Vector2(600, 56));
            float lastTick = 0;
            s.onValueChanged.AddListener(v =>
            {
                set(v);
                if (sfxTick && Time.unscaledTime - lastTick > 0.12f) { lastTick = Time.unscaledTime; AudioManager.I.Play(Sfx.Coin); }
            });
            s.gameObject.AddComponent<SliderCommit>();
        }

        public void ShowSettings(bool on)
        {
            if (on)
            {
                settings.gameObject.SetActive(true);
            }
            else
            {
                SaveSystem.Commit();
                settings.gameObject.SetActive(false);
                RefreshMenu();
            }
        }

        // ============================================================ прочее
        public void ShowShop(bool on)
        {
            if (on) { HideAll(); shop.Open(); }
            else { shop.Hide(); ShowMenu(); }
        }

        public void ShowLoading(bool on) { loading.gameObject.SetActive(on); }

        public void Toast(string msg)
        {
            if (toastRoutine != null) StopCoroutine(toastRoutine);
            toastRoutine = StartCoroutine(ToastRoutine(msg));
        }

        IEnumerator ToastRoutine(string msg)
        {
            var rt = toast.transform.parent;
            toast.text = msg;
            rt.gameObject.SetActive(true);
            yield return new WaitForSecondsRealtime(2.0f);
            rt.gameObject.SetActive(false);
        }
    }

    /// <summary>Сохраняет настройки, когда игрок отпускает ползунок.</summary>
    public class SliderCommit : MonoBehaviour, IPointerUpHandler
    {
        public void OnPointerUp(PointerEventData e) { SaveSystem.Commit(); }
    }
}
