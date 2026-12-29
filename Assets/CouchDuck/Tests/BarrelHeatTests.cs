using CouchDuck.Game.Weapons;
using NUnit.Framework;

namespace CouchDuck.Tests
{
    public class BarrelHeatTests
    {
        const float Frame = 1f / 90f;

        [Test]
        public void A_cold_barrel_does_not_smoke() => Assert.That(Wisps(new BarrelHeat(1f), 5f), Is.Zero);

        [Test]
        public void It_smokes_after_a_shot_and_stops_when_it_is_cold()
        {
            var barrel = new BarrelHeat(1f);
            barrel.Shoot();
            Assert.That(Wisps(barrel, BarrelHeat.CoolSeconds + 0.5f), Is.GreaterThan(10));
            Assert.That(barrel.Heat, Is.Zero);
            Assert.That(Wisps(barrel, 5f), Is.Zero);
        }

        [Test]
        public void More_shots_smoke_longer()
        {
            var one = new BarrelHeat(0.1f);
            one.Shoot();
            var five = new BarrelHeat(0.1f);
            for (var i = 0; i < 5; i++) five.Shoot();
            Assert.That(Wisps(five, 5f), Is.GreaterThan(Wisps(one, 5f) * 3));
        }

        // The puffs of the shots are enough, and more would hide the ducks.
        [Test]
        public void An_automatic_gun_only_smokes_once_you_stop_firing()
        {
            foreach (var gun in TestContent.Real().Weapons)
            {
                if (!gun.automatic) continue;
                var barrel = new BarrelHeat(0.1f);
                for (var i = 0; i < gun.magazine; i++)
                {
                    barrel.Shoot();
                    Assert.That(Wisps(barrel, 1f / gun.shotsPerSecond), Is.Zero, gun.id);
                }

                Assert.That(barrel.Heat, Is.EqualTo(1f), gun.id);
                Assert.That(Wisps(barrel, 1f), Is.Positive, gun.id);
            }
        }

        static int Wisps(BarrelHeat barrel, float seconds)
        {
            var all = 0;
            for (var passed = 0f; passed < seconds; passed += Frame) all += barrel.Step(Frame);
            return all;
        }
    }
}
