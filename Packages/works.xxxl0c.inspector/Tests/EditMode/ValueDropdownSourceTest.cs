using System.Collections.Generic;
using NUnit.Framework;
using XXXL0C.Inspector.Editor;

namespace XXXL0C.Inspector.Tests.EditMode
{
    public sealed class ValueDropdownSourceTest
    {
        private static readonly ValueDropdownList<int> CANDIDATES = new ValueDropdownList<int>
        {
            { "少ない", 2 },
            { "多い", 5 }
        };

        [Test]
        public void staticReadonly候補の表示名と値を読み取る()
        {
            bool found = ValueDropdownSource.TryGetEntries(
                typeof(ValueDropdownSourceTest), typeof(int), new ValueDropdownAttribute(nameof(CANDIDATES)),
                out List<ValueDropdownEntry> entries, out string reason);

            Assert.That(found, Is.True, reason);
            Assert.That(entries.Count, Is.EqualTo(2));
            Assert.That(entries[0].Text, Is.EqualTo("少ない"));
            Assert.That(entries[1].Value, Is.EqualTo(5));
        }
    }
}
