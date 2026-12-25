using System.Reflection;
using NUnit.Framework;
using Recreo.Gameplay;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Recreo.Tests
{
    /// A bin takes only a card that is really being dragged: a press on a missed or stolen card also reaches OnDrop.
    public class BinDropTests
    {
        GameObject binObject, cardObject;

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(binObject);
            Object.DestroyImmediate(cardObject);
        }

        [TestCase(true, 1)]
        [TestCase(false, 0)]
        public void OnDrop_CountsOnlyACardBeingDragged(bool dragging, int expected)
        {
            binObject = new GameObject("Bin", typeof(RectTransform));
            cardObject = new GameObject("Card", typeof(RectTransform));
            var bin = binObject.AddComponent<BinView>();
            var card = cardObject.AddComponent<DraggableItemView>();
            typeof(DraggableItemView).GetField("dragging", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(card, dragging);
            var drops = 0;
            bin.ItemDropped += (_, _) => drops++;

            bin.OnDrop(new PointerEventData(null) { pointerDrag = cardObject });

            Assert.AreEqual(expected, drops);
        }
    }
}
