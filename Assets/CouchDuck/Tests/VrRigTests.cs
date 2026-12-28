using CouchDuck.Game.Rig;
using NUnit.Framework;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.XR;

namespace CouchDuck.Tests
{
    public class VrRigTests
    {
        XRHMD headset;

        [SetUp]
        public void SetUp() => headset = InputSystem.AddDevice<XRHMD>();

        [TearDown]
        public void TearDown() => InputSystem.RemoveDevice(headset);

        // Recentring waits for this. It once got stuck on false while the headset was tracked all along.
        [Test]
        public void A_headset_that_was_already_tracked_counts_as_tracked()
        {
            Assert.That(VrRig.HeadIsTracked(), Is.False);
            using (StateEvent.From(headset, out var report))
            {
                headset.isTracked.WriteValueIntoEvent(1f, report);
                InputState.Change(headset, report);
            }

            Assert.That(VrRig.HeadIsTracked(), Is.True);
        }
    }
}
