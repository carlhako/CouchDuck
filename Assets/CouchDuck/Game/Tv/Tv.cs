using System;
using CouchDuck.Core;
using CouchDuck.Game.Boot;
using UnityEngine;

namespace CouchDuck.Game.Tv
{
    /// <summary>The TV in front of the couch. Picks the page to show and starts the level you shoot.</summary>
    public sealed class Tv : MonoBehaviour
    {
        const float LockAfterLevel = 1.5f;
        // The same button is there again with the next step, and a quick second shot should not pay for that too.
        const float LockAfterUpgrade = 0.5f;

        [SerializeField] HuntRunner runner;
        [SerializeField] TvScreen screen;
        [SerializeField] AudioSource speaker;
        [SerializeField] AudioClip select;
        [SerializeField] AudioClip denied;
        [SerializeField] AudioClip buy;
        [SerializeField] AudioClip unlock;

        readonly System.Random seeds = new System.Random();
        TvScoreboard scoreboard;
        TvLevels levels;
        TvGuns guns;
        TvRecords records;
        Func<TvPage> current;
        int unlockedInFrame = -1;

        public AudioClip[] Clips => new[] { select, denied, buy, unlock };

        public void Configure(HuntRunner huntRunner, TvScreen tvScreen, AudioSource source, AudioClip selectClip, AudioClip deniedClip, AudioClip buyClip,
            AudioClip unlockClip)
        {
            runner = huntRunner;
            screen = tvScreen;
            speaker = source;
            select = selectClip;
            denied = deniedClip;
            buy = buyClip;
            unlock = unlockClip;
        }

        // Everything here listens to the Hunt or to a part of this TV, so it all goes away together with the scene.
        void Start()
        {
            var hunt = runner.Hunt;
            scoreboard = new TvScoreboard(hunt, runner.Content);
            scoreboard.Changed += () => screen.Show(scoreboard.Page());
            levels = new TvLevels(hunt, runner.Content)
            {
                Play = level => hunt.StartLevel(runner.Content.Level(level), seeds.Next()),
                OpenLevels = OpenLevels,
                OpenLevel = level => Open(() => levels.Level(level)),
                OpenShop = () => Open(guns.Shop),
                OpenGuns = () => Open(guns.Guns),
                OpenUpgrades = () => Open(guns.Upgrades),
                OpenStats = OpenStats,
            };
            guns = new TvGuns(hunt, runner.Content)
            {
                OpenLevels = OpenLevels,
                OpenShop = () => Open(guns.Shop),
                OpenGuns = () => Open(guns.Guns),
                OpenSlot = slot => Open(() => guns.Slot(slot)),
                OpenUpgrades = () => Open(guns.Upgrades),
                OpenWeapon = weapon => Open(() => guns.Weapon(weapon)),
            };
            records = new TvRecords(hunt, runner.Content)
            {
                OpenLevels = OpenLevels,
                OpenStats = OpenStats,
                OpenAchievements = () => Open(records.Achievements),
            };

            hunt.Events.Subscribe<LevelEnded>(ended =>
                Open(() => levels.Result(ended, scoreboard.LastWave, scoreboard.WaveNumber, scoreboard.Earned, scoreboard.Stars), LockAfterLevel));
            hunt.Events.Subscribe<ItemBought>(_ =>
            {
                speaker.PlayOneShot(buy);
                Open(guns.Shop);
            });
            hunt.Events.Subscribe<UpgradeBought>(bought =>
            {
                speaker.PlayOneShot(buy);
                Open(() => guns.Weapon(bought.WeaponType), LockAfterUpgrade);
            });
            hunt.Events.Subscribe<AchievementEarned>(_ => PlayUnlock());
            hunt.Events.Subscribe<SpecialUnlocked>(_ => PlayUnlock());
            hunt.Events.Subscribe<StarEarned>(_ => PlayUnlock());
            screen.Pressed += works => speaker.PlayOneShot(works ? select : denied);
            // A little animal pays right away, also while you look at the shop.
            hunt.Events.Subscribe<CritterKilled>(_ =>
            {
                if (!hunt.InLevel) screen.Refresh(current());
            });
            OpenLevels();
        }

        // Once, however many come at the same moment. They would only add up to one very loud sound.
        void PlayUnlock()
        {
            if (unlockedInFrame == Time.frameCount) return;
            unlockedInFrame = Time.frameCount;
            speaker.PlayOneShot(unlock);
        }

        void OpenLevels() => Open(levels.Levels);

        // There is only one player in front of this TV.
        void OpenStats() => Open(() => records.Stats(PlayerId.First));

        void Open(Func<TvPage> page, float lockSeconds = 0f)
        {
            current = page;
            screen.Show(page(), lockSeconds);
        }
    }
}
