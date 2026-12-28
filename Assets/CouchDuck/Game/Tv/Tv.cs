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
                OpenLevels = () => screen.Show(pages.Levels()),
                OpenShop = () => screen.Show(pages.Shop()),
                OpenGuns = () => screen.Show(pages.Guns()),
                OpenSlot = slot => screen.Show(pages.Slot(slot)),
                OpenUpgrades = () => screen.Show(pages.Upgrades()),
                OpenWeapon = weapon => screen.Show(pages.Weapon(weapon)),
            };

            hunt.Events.Subscribe<LevelEnded>(ended =>
                screen.Show(pages.Result(ended, scoreboard.LastWave, scoreboard.WaveNumber), LockAfterLevel));
            hunt.Events.Subscribe<ItemBought>(_ =>
            {
                speaker.PlayOneShot(buy);
                screen.Show(pages.Shop());
            });
            hunt.Events.Subscribe<UpgradeBought>(bought =>
            {
                speaker.PlayOneShot(buy);
                screen.Show(pages.Weapon(bought.WeaponType), LockAfterUpgrade);
            });
            hunt.Events.Subscribe<SpecialUnlocked>(_ => speaker.PlayOneShot(unlock));
            screen.Pressed += works => speaker.PlayOneShot(works ? select : denied);
            screen.Show(pages.Levels());
        }
    }
}
