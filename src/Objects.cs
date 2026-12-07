using System;
using System.Collections.Generic;

namespace FlotsamForager
{
    /// <summary>
    /// Reads the game's space objects (DoodadManager.doodadObjPool: deep-space doodads, cosmic messages and the Dark Fog
    /// communicator) into rows for the window. Read only, except <see cref="Navigate"/>.
    /// </summary>
    internal static class Objects
    {
        internal const double AU = 40000.0, LY = 2400000.0;

        internal sealed class Row
        {
            public int ObjId;
            public int ProtoId;
            public string Kind;          // proto name: "Derelict Freighter", "Black Monolith"...
            public bool Found, Detected;
            public double Dist;          // metres from the mecha
            public string Star;          // star it orbits, or the nearest star
            public double StarDist;      // metres from that star
            public long CooldownTicks;   // 0 = ready, long.MaxValue = never again
            public bool CanCollect;      // the game's own check (in range, ready)
        }

        private static readonly Dictionary<int, string> gives = new Dictionary<int, string>();
        private static readonly Dictionary<int, long> cooldown = new Dictionary<int, long>();

        internal static DoodadManager Manager => GameMain.gameScenario?.doodadManager;

        /// <summary>All objects with their current state, nearest first.</summary>
        internal static List<Row> Survey()
        {
            var list = new List<Row>();
            DoodadManager m = Manager;
            DoodadData[] pool = m?.doodadObjPool;
            GameData data = GameMain.data;
            if (pool == null || data?.mainPlayer == null) return list;
            StarData[] stars = data.galaxy?.stars;
            VectorLF3 you = data.mainPlayer.uPosition;
            for (int i = 1; i < pool.Length; i++)
            {
                DoodadData d = pool[i];
                if (d == null || d.protoId <= 0) continue;
                if (DoodadManager.GetObjType(d) == EDoodadObjType.None) continue;
                VectorLF3 pos = d.uPosition;
                if (pos.x == 0 && pos.y == 0 && pos.z == 0) pos = d.birthPosition;
                var r = new Row
                {
                    ObjId = i,
                    ProtoId = d.protoId,
                    Kind = LDB.doodads.Select(d.protoId)?.name ?? d.protoId.ToString(),
                    Found = m.IsDoodadObjFounded(d),
                    Detected = m.IsDoodadObjDetected(d),
                    Dist = (pos - you).magnitude,
                    CooldownTicks = m.GetDecorationCooldownRemainingTicks(d),
                    CanCollect = m.CanCollectDecoration(d),
                };
                StarData near = d.nearStar;
                if (near != null) r.StarDist = (near.uPosition - pos).magnitude;
                else if (stars != null)
                {
                    double best = double.MaxValue;
                    foreach (StarData s in stars)
                    {
                        if (s == null) continue;
                        double dd = (s.uPosition - pos).magnitude;
                        if (dd < best) { best = dd; near = s; }
                    }
                    r.StarDist = best;
                }
                r.Star = near?.displayName ?? "";
                list.Add(r);
            }
            list.Sort((a, b) => a.Dist.CompareTo(b.Dist));
            return list;
        }

        /// <summary>What one collection gives: "100 Holographic Railing, 20 Fireworks Launcher".</summary>
        internal static string Gives(int protoId)
        {
            if (gives.TryGetValue(protoId, out string s)) return s;
            var parts = new List<string>();
            DoodadProto p = LDB.doodads.Select(protoId);
            if (p?.DecorationVegeIds != null && p.DecorationCounts != null)
                for (int k = 0; k < p.DecorationVegeIds.Length && k < p.DecorationCounts.Length; k++)
                {
                    int id = p.DecorationVegeIds[k], n = p.DecorationCounts[k];
                    if (id > 0 && id < 9999 && n > 0) parts.Add(n + " " + (LDB.veges.Select(id)?.name ?? id.ToString()));
                }
            s = string.Join(", ", parts.ToArray());
            gives[protoId] = s;
            return s;
        }

        /// <summary>Ticks between collections (0 none, negative once only).</summary>
        internal static long Cooldown(int protoId)
        {
            if (cooldown.TryGetValue(protoId, out long c)) return c;
            c = LDB.doodads.Select(protoId)?.DecorationCoolDown ?? 0;
            cooldown[protoId] = c;
            return c;
        }

        internal static int Target => GameMain.mainPlayer?.navigation?.indicatorDoodadObjId ?? 0;

        /// <summary>The game's own navigation indicator (arrow, distance, star-map marker), as when clicking a
        /// planet or star; 0 clears it.</summary>
        internal static void Navigate(int objId)
        {
            PlayerNavigation nav = GameMain.mainPlayer?.navigation;
            if (nav == null) return;
            nav.indicatorDoodadObjId = objId;
        }

        /// <summary>The star map's own doodad setting: show everything detected or found (the default only shows
        /// what is in range right now).</summary>
        internal static EStarmapDoodadDisplayMode MapMode
        {
            get => GameMain.data?.preferences?.starmapDoodadDisplayMode ?? EStarmapDoodadDisplayMode.CurrentDetectedOnly;
            set { if (GameMain.data?.preferences != null) GameMain.data.preferences.starmapDoodadDisplayMode = value; }
        }

        internal static string Distance(double m)
        {
            if (m < 0.1 * LY) return L.T($"{m / AU:0.0} AU", $"{m / AU:0.0} AU");
            return L.T($"{m / LY:0.00} LY", $"{m / LY:0.00} 光年");
        }

        /// <summary>Game time from ticks: "12 min", "1 h 05 min".</summary>
        internal static string GameTime(long ticks)
        {
            long min = (ticks + 3599) / 3600;
            if (min < 60) return L.T($"{min} min", $"{min} 分钟");
            return L.T($"{min / 60} h {min % 60:00} min", $"{min / 60} 小时 {min % 60:00} 分钟");
        }
    }
}
