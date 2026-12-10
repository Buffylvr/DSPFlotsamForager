using System;
using BepInEx;
using HarmonyLib;
using BepInEx.Configuration;
using BepInEx.Logging;
using UnityEngine;

namespace FlotsamForager
{
    /// <summary>
    /// Finds the drifting space objects of the "Ultimate Planet Makeover" update (derelict freighters and space
    /// stations, meteorites, black monoliths, cosmic messages, the Dark Fog communicator), which give decorations.
    ///
    /// Ctrl+Shift+N opens a window listing every one in the galaxy, nearest first: found or not, distance, nearest
    /// star, what it gives and its cooldown. "Go" makes it the mecha's navigation target, the game's own arrow and
    /// star-map marker, exactly as clicking a planet or star does (PlayerNavigation.indicatorDoodadObjId). The game
    /// itself only lets you target objects already detected; this lets you target any of them.
    /// </summary>
    [BepInPlugin(Guid, Name, Version)]
    [BepInProcess("DSPGAME.exe")]
    public class Plugin : BaseUnityPlugin
    {
        public const string Guid = "buffylvr.dsp.flotsamforager";
        public const string Name = "FlotsamForager";
        public const string Version = "1.0.1";
        private const string ZhNote = "\n（中文由 AI 语言模型生成，作者不懂中文。）";

        internal static ManualLogSource Log;
        internal static float UiScale = 1f;
        private ConfigEntry<KeyboardShortcut> openKey;
        private ConfigEntry<float> uiScale;
        internal static ConfigEntry<string> KindFilter;
        internal static ConfigEntry<int> StatusFilter;

        private void Awake()
        {
            Log = Logger;
            openKey = Config.Bind("Keys", "OpenWindow", new KeyboardShortcut(KeyCode.N, KeyCode.LeftControl, KeyCode.LeftShift),
                "Opens (or closes) the window listing the space objects that give decorations.\n"
                + "打开（或关闭）列出可提供装饰物的太空物体的窗口。" + ZhNote);
            uiScale = Config.Bind("UI", "Scale", 1f, "Size of the window (0.5 - 3).\n窗口大小（0.5 - 3）。" + ZhNote);
            KindFilter = Config.Bind("UI", "Kind", "", "Kind shown in the window (empty = all). Set from the window.\n"
                + "窗口中显示的种类（空 = 全部）。由窗口设置。" + ZhNote);
            StatusFilter = Config.Bind("UI", "Status", 0, "0 all, 1 not found yet, 2 found, 3 ready to collect. Set from the window.\n"
                + "0 全部，1 尚未发现，2 已发现，3 可收集。由窗口设置。" + ZhNote);
            UiScale = Mathf.Clamp(uiScale.Value, 0.5f, 3f);
            uiScale.SettingChanged += (s, e) => UiScale = Mathf.Clamp(uiScale.Value, 0.5f, 3f);
            harmony = new Harmony(Guid);
            harmony.PatchAll(typeof(EscapeClose));
        }

        private Harmony harmony;

        private void OnDestroy() => harmony?.UnpatchSelf();

        private void Update()
        {
            try
            {
                InputBlocker.Sync(FinderWindow.ActiveRects(), UiScale);
                if (!GameMain.isRunning || GameMain.mainPlayer == null) return;
                FinderWindow.Tick();
                if (openKey.Value.IsDown()) FinderWindow.Toggle();
            }
            catch (Exception e)
            {
                Log.LogError(e);
            }
        }

        private void OnGUI()
        {
            try
            {
                FinderWindow.Draw();
            }
            catch (Exception e)
            {
                Log.LogError("FlotsamForager window failed: " + e);
            }
        }
    }
}
