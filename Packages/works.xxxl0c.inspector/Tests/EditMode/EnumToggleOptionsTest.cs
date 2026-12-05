using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using XXXL0C.Inspector.Editor;

namespace XXXL0C.Inspector.Tests.EditMode
{
    public sealed class EnumToggleOptionsTest
    {
        private enum AliasedKind
        {
            None = 0,
            [InspectorName("主選択")] First = 1,
            FirstAlias = 1,
            Second = 2
        }

        [Flags]
        private enum FlagsKind
        {
            None = 0,
            First = 1,
            Second = 2,
            Combined = First | Second
        }

        [Test]
        public void enumの別名は最初のメンバーだけを表示する()
        {
            List<EnumToggleOption> options = EnumToggleOptions.Build(typeof(AliasedKind));

            Assert.That(options.Count, Is.EqualTo(3));
            Assert.That(options[1].DisplayName, Is.EqualTo("主選択"));
        }

        [Test]
        public void Flagsは単一ビットだけ表示し未表示ビットを保持する()
        {
            List<EnumToggleOption> options = EnumToggleOptions.Build(typeof(FlagsKind));
            List<bool> selection = EnumToggleOptions.ToSelection(options, 5, true);

            Assert.That(options.ConvertAll(option => option.Value), Is.EqualTo(new long[] { 1, 2 }));
            Assert.That(selection, Is.EqualTo(new[] { true, false }));
            Assert.That(EnumToggleOptions.FromSelection(options, new[] { false, true }, 5, true), Is.EqualTo(6));
        }
    }
}
