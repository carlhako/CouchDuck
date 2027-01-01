using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Content;
using CouchDuck.Core.Save;
using CouchDuck.Core.Stars;
using CouchDuck.Core.Waves;
using UnityEngine;

namespace CouchDuck.Editor.Balance
{
    /// <summary>How one level went.</summary>
    public sealed class BotResult
    {
        public bool Passed;
        public int Points;
        /// <summary>The wave it ended in. The first is 1.</summary>
        public int Wave;
        /// <summary>From the first duck to the end of the last wave.</summary>
        public float Seconds;
        /// <summary>How many ducks counted in every wave. 1 for a boss that is beaten.</summary>
        public readonly List<int> Killed = new List<int>();
        /// <summary>How many percent of its shots hit.</summary>
        public int Aim;
        /// <summary>New ones, without the one for passing.</summary>
        public readonly List<Star> Stars = new List<Star>();
        /// <summary>It went on for so long that something must be wrong.</summary>
        public bool Stuck;
        /// <summary>What to go on with.</summary>
        public SaveData Save;
    }

    /// <summary>Lets the bot play one level, by the rules of the game. The same seed always gives the same game.</summary>
    public sealed class BotGame
    {
        const float Step = 1f / 30f, Longest = 600f;

        readonly Dictionary<string, BotShape> shapes;
        readonly BotSkill skill;

        public GameContent Content { get; }

        public BotGame(GameContent content, Dictionary<string, BotShape> shapes, BotSkill skill) => (Content, this.shapes, this.skill) = (content, shapes, skill);

        /// <param name="firstGun">See BotPlayer.</param>
        public BotResult Play(LevelDef level, SaveData save, int seed, int firstGun = 0)
        {
            // The crowd of a boss uses the dice of Unity. Whoever else does gets them back as they were.
            var dice = Random.state;
            Random.InitState(seed);
            var hunt = new Hunt(Content, save, seed);
            var guns = Content.Shop.Select(item => hunt.AddWeapon(item.id)).ToList();
            var sky = new BotSky(hunt, Content, shapes);
            var player = new BotPlayer(hunt, Content, sky, skill, guns.Where(gun => hunt.Progress.Couch.Has(gun.Item)), firstGun, seed);
            var result = new BotResult();
            hunt.Events.Subscribe<WaveStarted>(wave => result.Wave = wave.Wave);
            hunt.Events.Subscribe<WaveEnded>(wave => result.Killed.Add(wave.Killed));
            hunt.Events.Subscribe<LevelEnded>(ended => (result.Passed, result.Points) = (ended.Passed, ended.Points));

            hunt.Events.Subscribe<StarEarned>(star => result.Stars.Add(star.Star));

            hunt.StartLevel(level, seed);
            while (hunt.InLevel && result.Seconds < Longest)
            {
                hunt.Tick(Step);
                sky.Move(Step);
                player.Play(Step);
                result.Seconds += Step;
            }

            result.Stuck = hunt.InLevel;
            result.Aim = hunt.Shots.Level.Total().Percent;
            result.Save = hunt.Progress.ToSave();
            Random.state = dice;
            return result;
        }
    }
}
