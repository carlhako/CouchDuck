using System;
using System.Threading.Tasks;
using CouchDuck.Core.Save;
using UnityEngine;

namespace CouchDuck.Game.Save
{
    /// <summary>
    /// Writes saves while the game goes on, because waiting for the disk would make the picture stutter.
    /// One at a time, and only the newest: whatever is overtaken by a newer save is never written.
    /// </summary>
    public sealed class BackgroundSaver
    {
        readonly Action<SaveData> write;
        // Whoever holds this may look at the three below.
        readonly object door = new object();
        SaveData waiting;
        bool busy;
        Task work = Task.CompletedTask;

        /// <param name="write">Runs outside the main thread, so it may not touch the scene.</param>
        public BackgroundSaver(Action<SaveData> write) => this.write = write;

        /// <summary>Returns at once. Do not change the save after this.</summary>
        public void Save(SaveData save)
        {
            lock (door)
            {
                waiting = save;
                if (busy) return;
                busy = true;
                work = Task.Run(WriteAll);
            }
        }

        /// <summary>Waits until everything is on the disk. Call it before the game stops.</summary>
        public void Finish()
        {
            Task last;
            lock (door) last = work;
            last.Wait();
        }

        void WriteAll()
        {
            while (true)
            {
                SaveData next;
                lock (door)
                {
                    next = waiting;
                    waiting = null;
                    busy = next != null;
                    if (!busy) return;
                }

                try
                {
                    write(next);
                }
                catch (Exception e)
                {
                    // Whatever it was, the next save has to get its chance.
                    Debug.LogError($"CouchDuck: could not save. {e.Message}");
                }
            }
        }
    }
}
