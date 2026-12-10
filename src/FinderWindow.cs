using System;
using System.Collections.Generic;
using UnityEngine;

namespace FlotsamForager
{
    /// <summary>
    /// The window (Ctrl+Shift+N): every space object, nearest first, with filters by kind and by state (not found,
    /// found, ready to collect), and a Go button per row that makes it the navigation target. Drawn with the shared
    /// game-style skin.
    /// </summary>
    internal static class FinderWindow
    {
        private const int WindowId = 0x5EB3AD;
        private const float Width = 860;
        private const int MaxRows = 200;

        private static bool open;
        private static Rect rect = new Rect(0, 120, Width, 560);
        private static bool placed;
        private static List<Objects.Row> all = new List<Objects.Row>();
        private static readonly List<string> kinds = new List<string>();
        private static readonly Dictionary<string, int> kindProto = new Dictionary<string, int>();
        private static float nextRefresh;
        private static Vector2 scroll;
        private static GUIStyle dim, right, good, header2;

        private static float Scale => Mathf.Max(0.5f, Plugin.UiScale);

        public static bool Open => open;

        public static void Toggle()
        {
            open = !open;
            if (!open) return;
            Refresh();
            if (!placed)
            {
                rect.x = Mathf.Max(20, (Screen.width / Scale - Width) / 2);
                placed = true;
            }
        }

        public static void Tick()
        {
            if (open && Time.unscaledTime >= nextRefresh) Refresh();
        }

        private static void Refresh()
        {
            all = Objects.Survey();
            kinds.Clear();
            kindProto.Clear();
            foreach (Objects.Row r in all)
                if (!kindProto.ContainsKey(r.Kind)) { kindProto[r.Kind] = r.ProtoId; kinds.Add(r.Kind); }
            kinds.Sort(StringComparer.CurrentCulture);
            nextRefresh = Time.unscaledTime + 1f;
        }

        public static List<Rect> ActiveRects()
        {
            var list = new List<Rect>();
            if (open && Visible()) list.Add(rect);
            return list;
        }

        private static bool Visible() =>
            GameMain.data != null && GameMain.isRunning && UIRoot.instance != null && UIRoot.instance.uiGame.active;

        public static void Draw()
        {
            if (!open || !Visible()) return;
            GUISkin oldSkin = GUI.skin;
            GUI.skin = GameSkin.Skin;
            Matrix4x4 old = GUI.matrix;
            float s = Scale;
            GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(s, s, 1));
            try
            {
                if (dim == null)
                {
                    dim = new GUIStyle(GameSkin.DimLabel) { wordWrap = true };
                    right = new GUIStyle(GameSkin.DimLabel) { alignment = TextAnchor.MiddleRight };
                    good = new GUIStyle(GameSkin.DimLabel);
                    good.normal.textColor = new Color(0.55f, 1f, 0.6f, 1f);
                    header2 = new GUIStyle(GameSkin.DimLabel) { fontStyle = FontStyle.Bold };
                }
                float sw = Screen.width / s, sh = Screen.height / s;
                rect.width = Mathf.Min(Width, sw - 20);
                rect.height = Mathf.Min(sh - 40, 640);
                rect.x = Mathf.Clamp(rect.x, 0, Mathf.Max(0, sw - rect.width));
                rect.y = Mathf.Clamp(rect.y, 0, Mathf.Max(0, sh - rect.height));
                rect = GUI.Window(WindowId, rect, DrawWindow, "Flotsam Forager: " + L.T("small celestial bodies", "小天体"));
            }
            finally
            {
                GUI.matrix = old;
                GUI.skin = oldSkin;
            }
        }

        private static void DrawWindow(int id)
        {
            int found = 0;
            foreach (Objects.Row r in all) if (r.Found) found++;
            int target = Objects.Target;
            Objects.Row t = all.Find(r => r.ObjId == target);

            GUILayout.BeginHorizontal();
            GUILayout.Label(L.T($"Found {found} of {all.Count}.", $"已发现 {found} / {all.Count}。"), GameSkin.Header);
            GUILayout.FlexibleSpace();
            if (t != null)
            {
                GUILayout.Label(L.T($"Target: {t.Kind}, {Objects.Distance(t.Dist)}", $"目标：{t.Kind}，{Objects.Distance(t.Dist)}"), good);
                if (GUILayout.Button(L.T("Clear", "清除"), GUILayout.Width(70))) Objects.Navigate(0);
            }
            GUILayout.EndHorizontal();

            // kind filter
            string kind = Plugin.KindFilter.Value;
            if (kind.Length > 0 && !kindProto.ContainsKey(kind)) kind = "";
            var labels = new List<string> { L.T("All", "全部") };
            labels.AddRange(kinds);
            int sel = kind.Length == 0 ? 0 : kinds.IndexOf(kind) + 1;
            int nsel = GUILayout.SelectionGrid(sel, labels.ToArray(), 5);
            if (nsel != sel) { Plugin.KindFilter.Value = nsel == 0 ? "" : kinds[nsel - 1]; scroll = Vector2.zero; }

            // state filter + star map setting
            GUILayout.BeginHorizontal();
            int st = Mathf.Clamp(Plugin.StatusFilter.Value, 0, 3);
            int nst = GUILayout.Toolbar(st, new[] { L.T("All", "全部"), L.T("Not found", "未发现"), L.T("Found", "已发现"), L.T("Ready to collect", "可收集") },
                                        GUILayout.Width(470));
            if (nst != st) { Plugin.StatusFilter.Value = nst; scroll = Vector2.zero; }
            GUILayout.FlexibleSpace();
            bool showAll = Objects.MapMode == EStarmapDoodadDisplayMode.AllDetected;
            bool nshow = GameSkin.Toggle(showAll, L.T("Star map: show all detected small celestial bodies", "星图：显示所有已探测的小天体"));
            if (nshow != showAll) Objects.MapMode = nshow ? EStarmapDoodadDisplayMode.AllDetected : EStarmapDoodadDisplayMode.CurrentDetectedOnly;
            GUILayout.EndHorizontal();

            if (kind.Length > 0)
            {
                int pid = kindProto[kind];
                long cd = Objects.Cooldown(pid);
                string again = cd < 0 ? L.T("once only", "仅一次") : cd == 0 ? L.T("no cooldown", "无冷却")
                                      : L.T($"again after {Objects.GameTime(cd)}", $"{Objects.GameTime(cd)} 后可再次收集");
                GUILayout.Label(L.T($"Each collection gives: {Objects.Gives(pid)} ({again}).", $"每次收集获得：{Objects.Gives(pid)}（{again}）。"), dim);
            }

            // header
            GUILayout.BeginHorizontal();
            GUILayout.Label("", GUILayout.Width(64));
            GUILayout.Label(L.T("Object", "物体"), header2, GUILayout.Width(200));
            GUILayout.Label(L.T("State", "状态"), header2, GUILayout.Width(100));
            GUILayout.Label(L.T("Distance", "距离"), header2, GUILayout.Width(90));
            GUILayout.Label(L.T("Near star", "附近恒星"), header2, GUILayout.Width(250));
            GUILayout.Label(L.T("Collect", "收集"), header2, GUILayout.ExpandWidth(true));
            GUILayout.EndHorizontal();

            scroll = GUILayout.BeginScrollView(scroll, false, false, GUIStyle.none, GUI.skin.verticalScrollbar, GUILayout.ExpandHeight(true));
            int shown = 0, matching = 0;
            foreach (Objects.Row r in all)
            {
                if (kind.Length > 0 && r.Kind != kind) continue;
                if (st == 1 && r.Found) continue;
                if (st == 2 && !r.Found) continue;
                if (st == 3 && r.CooldownTicks != 0) continue;
                matching++;
                if (shown >= MaxRows) continue;
                shown++;
                GUILayout.BeginHorizontal();
                bool isTarget = r.ObjId == target;
                if (GUILayout.Button(isTarget ? L.T("Target", "目标") : L.T("Go", "前往"),
                                     isTarget ? GameSkin.SelectedButton : GUI.skin.button, GUILayout.Width(60)))
                    Objects.Navigate(isTarget ? 0 : r.ObjId);
                GUILayout.Label(r.Kind, GUILayout.Width(200));
                GUILayout.Label(r.Found ? L.T("found", "已发现") : r.Detected ? L.T("detected", "已探测") : L.T("not found", "未发现"),
                                r.Found ? good : dim, GUILayout.Width(100));
                GUILayout.Label(Objects.Distance(r.Dist), GUILayout.Width(90));
                GUILayout.Label(L.T($"{r.Star} ({Objects.Distance(r.StarDist)})", $"{r.Star}（{Objects.Distance(r.StarDist)}）"), dim, GUILayout.Width(250));
                string col = r.CanCollect ? L.T("collect now", "现在可收集")
                           : r.CooldownTicks == long.MaxValue ? L.T("collected", "已收集")
                           : r.CooldownTicks > 0 ? L.T($"in {Objects.GameTime(r.CooldownTicks)}", $"{Objects.GameTime(r.CooldownTicks)} 后")
                           : L.T("ready", "就绪");
                GUILayout.Label(col, r.CanCollect || r.CooldownTicks == 0 ? good : dim, GUILayout.ExpandWidth(true));
                GUILayout.EndHorizontal();
            }
            if (matching == 0) GUILayout.Label(L.T("Nothing matches.", "没有符合条件的物体。"), dim);
            GUILayout.EndScrollView();

            GUILayout.BeginHorizontal();
            GUILayout.Label(matching > shown ? L.T($"Showing the nearest {shown} of {matching}.", $"显示最近的 {shown} 个（共 {matching} 个）。")
                                             : L.T($"{matching} shown, nearest first. Collect within 500 m.", $"显示 {matching} 个，由近到远。在 500 米内收集。"), dim);
            GUILayout.FlexibleSpace();
            if (GUILayout.Button(L.T("Close", "关闭"), GUILayout.Width(90))) open = false;
            GUILayout.EndHorizontal();
            L.DrawNote();
            GUI.DragWindow();
        }
    }
}
