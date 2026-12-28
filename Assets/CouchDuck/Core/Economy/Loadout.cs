using System;
using System.Linq;

namespace CouchDuck.Core.Economy
{
    /// <summary>Which gun sits in which slot of the couch. Only Hunt changes it, anyone may read it.</summary>
    public sealed class Loadout
    {
        // In the order of ItemDef.Slots. Null is an empty slot.
        readonly string[] items = new string[ItemDef.Slots.Length];

        /// <summary>The item in that slot, or null.</summary>
        public string In(string slot) => items[IndexOf(slot)];

        /// <summary>The slot this item is in, or null if it is not on the couch.</summary>
        public string SlotOf(string item)
        {
            var index = Array.IndexOf(items, item);
            return item == null || index < 0 ? null : ItemDef.Slots[index];
        }

        public bool Has(string item) => SlotOf(item) != null;

        /// <summary>Moves the item there. Whatever was in that slot goes where the item came from, or off the couch.</summary>
        internal void Put(string item, string slot)
        {
            var to = IndexOf(slot);
            var from = Array.IndexOf(items, item);
            if (from >= 0) items[from] = items[to];
            items[to] = item;
        }

        /// <summary>Uses the item's own slot if it is empty, else any empty one. False if the couch is full.</summary>
        internal bool PutInEmpty(ItemDef item)
        {
            var slot = ItemDef.Slots.OrderBy(s => s == item.slot ? 0 : 1).FirstOrDefault(s => In(s) == null);
            if (slot != null) Put(item.id, slot);
            return slot != null;
        }

        // The save file cannot hold a null inside a list.
        internal string[] ToSave() => items.Select(item => item ?? "").ToArray();

        static int IndexOf(string slot)
        {
            var index = Array.IndexOf(ItemDef.Slots, slot);
            return index >= 0 ? index : throw new ArgumentException($"There is no slot called '{slot}'");
        }
    }
}
