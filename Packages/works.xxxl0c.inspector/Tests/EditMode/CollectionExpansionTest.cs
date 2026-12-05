using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using XXXL0C.Inspector.Editor;
using Object = UnityEngine.Object;

namespace XXXL0C.Inspector.Tests.EditMode
{
    public sealed class CollectionExpansionTest
    {
        private const string NOT_REFLECTED = "表示に反映されません";

        private CollectionTestAsset _asset;
        private SerializedObject _serializedObject;

        [SetUp]
        public void SetUp()
        {
            _asset = ScriptableObject.CreateInstance<CollectionTestAsset>();
            _serializedObject = new SerializedObject(_asset);
        }

        [TearDown]
        public void TearDown()
        {
            _serializedObject.Dispose();
            Object.DestroyImmediate(_asset);
        }

        [Test]
        public void 属性を持つクラスのListは要素を展開する()
        {
            FieldInfo field = FindField("_entries");

            Assert.That(CollectionExpansion.CanExpandElements(field, field.FieldType, 0), Is.True);
        }

        [Test]
        public void Drawerを持つ要素のListは展開しない()
        {
            FieldInfo field = FindField("_drawerEntries");

            Assert.That(CollectionExpansion.CanExpandElements(field, field.FieldType, 0), Is.False);
        }

        [Test]
        public void 深さの上限では展開しない()
        {
            FieldInfo field = FindField("_entries");

            Assert.That(
                CollectionExpansion.CanExpandElements(field, field.FieldType, InspectionLimits.MAX_NESTED_DEPTH - 1),
                Is.False);
        }

        [Test]
        public void 展開する要素の中の装飾は未反映の警告を出さない()
        {
            List<ValidationMessage> messages = Collect("_entries");

            Assert.That(messages.Exists(message => message.Text.Contains(NOT_REFLECTED)), Is.False);
            Assert.That(messages.Exists(message => message.Severity == ValidationSeverity.Error), Is.True);
        }

        [Test]
        public void 展開しない要素の中の装飾は孫のクラスまで未反映の警告を出す()
        {
            List<ValidationMessage> messages = Collect("_drawerEntries");

            Assert.That(messages.Exists(message => message.Text.Contains("_note") && message.Text.Contains(NOT_REFLECTED)), Is.True);
            Assert.That(messages.Exists(message => message.Text.Contains("_innerNote") && message.Text.Contains(NOT_REFLECTED)), Is.True);
        }

        private static FieldInfo FindField(string name)
            => SerializedFieldUtility.FindSerializedField(typeof(CollectionTestAsset), name);

        private List<ValidationMessage> Collect(string propertyPath)
        {
            List<ValidationMessage> messages = new List<ValidationMessage>();
            ValidationWalker.Collect(
                _serializedObject.FindProperty(propertyPath), FindField(propertyPath), messages, hasOwnRow: null);
            return messages;
        }
    }
}
