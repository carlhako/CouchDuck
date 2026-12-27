using System.Linq;
using CouchDuck.Core;
using NUnit.Framework;

namespace CouchDuck.Tests
{
    public class ArchitectureTests
    {
        [Test]
        public void Core_does_not_know_Unity_exists()
        {
            var unity = typeof(PlayerId).Assembly.GetReferencedAssemblies()
                .Select(a => a.Name).Where(n => n.StartsWith("Unity"));
            Assert.That(unity, Is.Empty);
        }

        [Test]
        public void Players_are_told_apart_by_seat()
        {
            Assert.That(new PlayerId(0), Is.EqualTo(PlayerId.First));
            Assert.That(new PlayerId(1) == PlayerId.First, Is.False);
            Assert.Throws<System.ArgumentOutOfRangeException>(() => new PlayerId(-1));
        }
    }
}
