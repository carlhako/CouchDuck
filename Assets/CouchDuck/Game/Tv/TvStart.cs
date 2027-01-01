using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

namespace CouchDuck.Game.Tv
{
    /// <summary>
    /// Keeps the TV from starting without text. Unity has one list for the names of all styles, without a lock. While the scene loads,
    /// the main thread fills it from Tv.tss, and the loading thread adds the name UIDocument brings along. Now and then they damaged the list,
    /// and then the TV was broken until the next start. So UIDocument adds its name here, before there is a loading thread.
    /// </summary>
    static class TvStart
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void NameStylesEarly() => RuntimeHelpers.RunClassConstructor(typeof(UIDocument).TypeHandle);
    }
}
