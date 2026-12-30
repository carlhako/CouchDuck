using CouchDuck.Core.Weapons;

namespace CouchDuck.Core.Ducks
{
    /// <summary>The state of a boss that can only be hurt while it honks: what its beak does now, and how much this honk has cost it.</summary>
    sealed class Honker : IBossRules
    {
        readonly HonkDef def;
        readonly int duck;
        readonly string type;
        readonly EventBus events;
        HonkPhase phase = HonkPhase.Quiet;
        // When the next phase begins.
        double until;
        int hits;
        (int weapon, double at) lastShot = (-1, 0);

        /// <param name="duck">Its number.</param>
        public Honker(HonkDef def, int duck, string type, EventBus events, double now)
        {
            this.def = def;
            this.duck = duck;
            this.type = type;
            this.events = events;
            until = now + def.restSeconds;
        }

        public void Tick(double now)
        {
            if (now < until) return;
            switch (phase)
            {
                case HonkPhase.Quiet:
                    Begin(HonkPhase.Breath, def.breathSeconds, now);
                    break;
                case HonkPhase.Breath:
                    hits = 0;
                    Begin(HonkPhase.Honk, def.honkSeconds, now);
                    break;
                default:
                    Begin(HonkPhase.Quiet, def.restSeconds, now);
                    break;
            }
        }

        void Begin(HonkPhase next, float seconds, double now)
        {
            phase = next;
            until = now + seconds;
            events.Publish(new BossHonk(duck, next, seconds));
        }

        /// <returns>1 for a shot in the open beak, however many pellets it has. Everything else gets stuck in the feathers.</returns>
        public int Shoot(PlayerId player, Weapon weapon, bool head, double now, out bool special)
        {
            special = false;
            if (!head || phase != HonkPhase.Honk || hits >= def.mostHits)
            {
                events.Publish(new ShotBounced(player, weapon.Id, duck, type));
                return 0;
            }

            if (lastShot == (weapon.Id, now)) return 0;
            lastShot = (weapon.Id, now);
            special = true;
            // That was enough. It shuts on the next tick, so whoever listens hears about this hit first.
            if (++hits == def.mostHits) until = now;
            return 1;
        }

        // An egg that explodes next to it does hurt. That takes a quick shot, a special does not.
        public bool Shelters(int other, bool fromBlast) => other == duck && !fromBlast;
    }
}
