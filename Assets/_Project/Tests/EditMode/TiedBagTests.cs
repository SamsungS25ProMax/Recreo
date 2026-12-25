using System.Collections.Generic;
using NUnit.Framework;
using Recreo.Data;
using Recreo.Gameplay;
using UnityEngine;

namespace Recreo.Tests
{
    /// The tied bag's items (D117): reserved from the source, then on the field all at once.
    public class TiedBagTests
    {
        [Test]
        public void Reserve_ThenSpill_ShowsEveryItemOnce_AndHoldsNewOnesBack()
        {
            var source = new Queue<WasteItemData>();
            for (var i = 0; i < 5; i++) source.Enqueue(ScriptableObject.CreateInstance<WasteItemData>());
            var field = new ItemField(() => source.Count > 0 ? source.Dequeue() : null, 2, 10f, 1f);
            var spawned = 0;
            field.Spawned += _ => spawned++;

            field.Tick(0.1f);
            var bag = field.Reserve(3);
            Assert.AreEqual(3, bag.Count);
            Assert.AreEqual(1, spawned, "reserved items must not show yet");

            var spilled = field.Spill(bag);
            Assert.AreEqual(3, spilled.Count);
            Assert.AreEqual(4, field.Active.Count, "past MaxOnScreen");
            field.Tick(2f);
            Assert.AreEqual(4, spawned, "no new item while the field is over its limit");

            foreach (var item in spilled) field.Remove(item);
            field.Tick(1.5f);
            Assert.AreEqual(5, spawned);
        }

        [Test]
        public void Reserve_TakesWhatIsLeft()
        {
            var one = ScriptableObject.CreateInstance<WasteItemData>();
            var field = new ItemField(() => { var next = one; one = null; return next; }, 2, 10f, 1f);
            Assert.AreEqual(1, field.Reserve(3).Count);
            Assert.AreEqual(0, field.Reserve(3).Count);
        }
    }
}
