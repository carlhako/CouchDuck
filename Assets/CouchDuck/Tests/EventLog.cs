using System;
using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core;

namespace CouchDuck.Tests
{
    /// <summary>Writes down every Core event in the order it happened.</summary>
    sealed class EventLog
    {
        readonly List<object> all = new List<object>();

        public IEnumerable<Type> Order => all.Select(e => e.GetType());
        public List<T> Of<T>() => all.OfType<T>().ToList();
        public void Clear() => all.Clear();

        public EventLog(EventBus events)
        {
            void Record<T>() where T : struct => events.Subscribe<T>(e => all.Add(e));
            Record<ShotFired>();
            Record<DryFired>();
            Record<WeaponPumped>();
            Record<WeaponTaken>();
            Record<WeaponReloaded>();
            Record<OutOfAmmo>();
            Record<WeaponSplatted>();
            Record<WeaponStuck>();
            Record<WeaponCleaned>();
            Record<WeaponStolen>();
            Record<TheftFailed>();
            Record<WeaponReturned>();
            Record<DuckSpawned>();
            Record<DuckHit>();
            Record<DuckKilled>();
            Record<DuckExploded>();
            Record<DuckBlownUp>();
            Record<ShotBounced>();
            Record<BossHonk>();
            Record<EggHatched>();
            Record<SwarmFormed>();
            Record<SwarmBroke>();
            Record<BossDrivenOff>();
            Record<DuckEscaped>();
            Record<WaveStarted>();
            Record<WaveEnded>();
            Record<DucksFled>();
            Record<LevelStarted>();
            Record<LevelEnded>();
            Record<PointsChanged>();
            Record<ItemBought>();
            Record<CouchChanged>();
            Record<UpgradeBought>();
            Record<SpecialUnlocked>();
            Record<SpecialWentOff>();
            Record<DuckIgnited>();
            Record<DuckFrozen>();
            Record<CritterSpawned>();
            Record<CritterKilled>();
            Record<ShotLanded>();
            Record<KillStreak>();
            Record<AchievementEarned>();
            Record<StarEarned>();
        }
    }

    /// <summary>Small made-up content, so tuning the real JSON never breaks a rule test.</summary>
    static class TestContent
    {
        /// <summary>What the game really ships with.</summary>
        public static Core.Content.GameContent Real()
        {
            string Json(string file) => System.IO.File.ReadAllText($"Assets/CouchDuck/Content/{file}.json");
            return Game.Boot.ContentReader.Read(
                Json("weapons"), Json("ducks"), Json("levels"), Json("scoring"), Json("shop"), Json("controls"), Json("upgrades"), Json("specials"), Json("looks"), Json("critters"), Json("achievements"), Json("voice"));
        }

        public static Core.Content.GameContent Make() => new Core.Content.GameContent(
            new[]
            {
                new Core.Weapons.WeaponDef { id = "gun", damage = 1, pellets = 1, magazine = 3, ammoPerWave = 5, shotsPerSecond = 2f, kill = "drop" },
                new Core.Weapons.WeaponDef { id = "cannon", damage = 9, pellets = 1, magazine = 1, ammoPerWave = 1, shotsPerSecond = 1f, kill = "burst" },
            },
            new[]
            {
                new Core.Ducks.DuckDef { id = "plain", health = 1, points = 10, flight = Flight() },
                new Core.Ducks.DuckDef { id = "tough", health = 3, points = 30, flight = Flight() },
                new Core.Ducks.DuckDef { id = "helmet", health = 2, points = 30, hardHead = true, flight = Flight() },
                new Core.Ducks.DuckDef { id = "bomb", health = 1, points = 20, blastReach = 5f, blastDamage = 3, blastSeconds = 0.2f, flight = Flight() },
                new Core.Ducks.DuckDef { id = "zeppelin", health = 3, points = 50, airship = true, flight = Flight() },
                new Core.Ducks.DuckDef
                {
                    id = "cloud", health = 10, points = 200, flight = Flight(),
                    swarm = new Core.Ducks.SwarmDef
                    {
                        birds = 14, leader = "guide", leaders = 2, breakSeconds = 3f, breakLoss = 5, bulletLoss = 3, pelletLoss = 2, shapeSeconds = 6f, width = 10f,
                        shapes = new[] { Shape("box", "####", "@##@"), Shape("line", "@######@") },
                    },
                },
                new Core.Ducks.DuckDef
                {
                    id = "granny", health = 5, points = 300, flight = Flight(),
                    honk = new Core.Ducks.HonkDef { restSeconds = 4f, breathSeconds = 1f, honkSeconds = 2f, mostHits = 2 },
                },
                new Core.Ducks.DuckDef
                {
                    id = "egg", health = 1, points = 20, blastReach = 5f, blastDamage = 2, blastSeconds = 0.2f, flight = Flight(),
                    hatch = new Core.Ducks.HatchDef { duck = "plain", ducks = 3, seconds = 3f },
                },
                new Core.Ducks.DuckDef
                {
                    id = "raider", health = 2, points = 40, flight = Flight(),
                    drop = new Core.Ducks.DropDef { duck = "stinker", most = 2, firstSeconds = 2f, everySeconds = 3f },
                },
                new Core.Ducks.DuckDef { id = "stinker", health = 1, points = 5, splats = true, flight = new Core.Ducks.FlightDef { speed = 8f, fleeSpeed = 20f } },
                new Core.Ducks.DuckDef { id = "crook", health = 2, points = 50, steals = true, flight = Flight() },
                new Core.Ducks.DuckDef { id = "guide", health = 1, points = 20, flight = Flight() },
                new Core.Ducks.DuckDef { id = "prize", health = 1, points = 100, flight = Flight() },
            },
            new[]
            {
                new Core.Waves.LevelDef { id = "one", name = "One", look = "day", waves = new[] { Wave("plain", 3, 2) } },
                new Core.Waves.LevelDef { id = "two", name = "Two", look = "day", waves = new[] { Wave("plain", 3, 2) } },
                new Core.Waves.LevelDef { id = "three", name = "Three", look = "day", waves = new[] { Wave("plain", 3, 2) } },
            },
            new Core.Economy.ScoringDef { comboSeconds = 2f, comboMax = 3, perfectBonus = 50, headshotBonus = 5 },
            new[]
            {
                new Core.Economy.ItemDef { id = "gun", name = "Gun", weapon = "gun", slot = "left armrest" },
                new Core.Economy.ItemDef { id = "cannon", name = "Cannon", weapon = "cannon", slot = "right armrest", price = 100 },
            },
            new Core.Content.ControlsDef
            {
                grabReach = 0.2f, placeReach = 0.15f, returnSeconds = 0.2f, rescueSeconds = 0.5f, aimHelpRadius = 0.2f, headHelpRadius = 0.05f, shotRange = 100f,
                reloadDipDegrees = -40f, reloadRaiseDegrees = 0f, reloadFlickSeconds = 0.3f,
                pumpPullDistance = 0.06f, pumpPushDistance = 0.04f, scopeReach = 0.4f,
                shakeStrokes = 4, shakeSpeed = 1f, shakePauseSeconds = 0.5f,
            },
            new[]
            {
                Upgrade("gun", "magazine", "magazine", 1f), Upgrade("gun", "damage", "damage", 1f), Upgrade("cannon", "ammo", "ammoPerWave", 2f),
            },
            new[]
            {
                new Core.Weapons.SpecialDef { weapon = "gun", name = "Bang", effect = "Goes further", kind = "blast", reach = 5f, seconds = 1f, slowTo = 0.5f },
            },
            new[] { Look("day"), Look("night") });

        public static Core.Content.LookDef Look(string id) => new Core.Content.LookDef
        {
            id = id, name = char.ToUpperInvariant(id[0]) + id.Substring(1), sunHeight = 40f, sunStrength = 1f, hazeMetres = 1000f, wind = 1f,
            sunColour = "#ffffff", shadeSky = "#808080", shadeSide = "#808080", shadeGround = "#404040",
            skyHigh = "#4080c0", skyLow = "#c0e0ff", skyGlow = "#ffffff", cloudColour = "#ffffff",
            haze = "#c0e0ff", water = "#204040", farShore = "#304030",
        };

        static Core.Ducks.SwarmShapeDef Shape(string name, params string[] rows) => new Core.Ducks.SwarmShapeDef { name = name, rows = rows };

        /// <summary>Two steps, for 10 and 20.</summary>
        public static Core.Economy.UpgradeDef Upgrade(string weapon, string track, string stat, float add) => new Core.Economy.UpgradeDef
        {
            weapon = weapon, track = track, prices = new[] { 10, 20 },
            eachStep = new[] { new Core.Weapons.StatChange { stat = stat, add = add } },
        };

        public static Core.Ducks.FlightDef Flight() => new Core.Ducks.FlightDef
        {
            speed = 10f, fleeSpeed = 20f,
            sideDegrees = Range(50f, 80f), startDistance = Range(20f, 40f), startHeight = Range(1f, 10f),
            bendDegrees = Range(-30f, 30f), bendDistance = Range(10f, 20f), bendHeight = Range(1f, 12f),
            endDistance = Range(20f, 60f), endHeight = Range(1f, 20f), shrinkDistance = 5f,
        };

        public static Core.Waves.LevelDef Level(params Core.Waves.WaveDef[] waves) =>
            new Core.Waves.LevelDef { id = "test", restSeconds = 2f, waves = waves };

        static Core.Ducks.RangeDef Range(float min, float max) => new Core.Ducks.RangeDef { min = min, max = max };

        public static Core.Waves.WaveDef Wave(string duck, int count, int passMark) =>
            new Core.Waves.WaveDef
            {
                duck = duck, count = count, passMark = passMark, groupSize = 1, secondsBetweenGroups = 1f, duckSpeed = 1f,
            };
    }
}
