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
        TvPages pages;
        Func<TvPage> current;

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
            scoreboard = new TvScoreboard(hunt.Events, runner.Content);
            scoreboard.Changed += () => screen.Show(scoreboard.Page());
            pages = new TvPages(hunt, runner.Content)
            {
                Play = level => hunt.StartLevel(runner.Content.Level(level), seeds.Next()),
                OpenLevels = () => Open(pages.Levels),
                OpenShop = () => Open(pages.Shop),
                OpenGuns = () => Open(pages.Guns),
                OpenSlot = slot => Open(() => pages.Slot(slot)),
                OpenUpgrades = () => Open(pages.Upgrades),
                OpenWeapon = weapon => Open(() => pages.Weapon(weapon)),
            };

            hunt.Events.Subscribe<LevelEnded>(ended =>
                Open(() => pages.Result(ended, scoreboard.LastWave, scoreboard.WaveNumber), LockAfterLevel));
            hunt.Events.Subscribe<ItemBought>(_ =>
            {
                speaker.PlayOneShot(buy);
                Open(pages.Shop);
            });
            hunt.Events.Subscribe<UpgradeBought>(bought =>
            {
                speaker.PlayOneShot(buy);
                Open(() => pages.Weapon(bought.WeaponType), LockAfterUpgrade);
            });
            hunt.Events.Subscribe<SpecialUnlocked>(_ => speaker.PlayOneShot(unlock));
            screen.Pressed += works => speaker.PlayOneShot(works ? select : denied);
            // A little animal pays right away, also while you look at the shop.
            hunt.Events.Subscribe<CritterKilled>(_ =>
            {
                if (!hunt.InLevel) screen.Refresh(current());
            });
            Open(pages.Levels);
        }

        void Open(Func<TvPage> page, float lockSeconds = 0f)
        {
            current = page;
            screen.Show(page(), lockSeconds);
        }
    }
}
