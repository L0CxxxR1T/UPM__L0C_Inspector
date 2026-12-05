using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using XXXL0C.Inspector.Editor;

namespace XXXL0C.Inspector.Tests.EditMode
{
    public sealed class NumericBoundsUtilityTest
    {
        private ConditionTestAsset _asset;
        private SerializedObject _serializedObject;

        [SetUp]
        public void SetUp()
        {
            _asset = ScriptableObject.CreateInstance<ConditionTestAsset>();
            _serializedObject = new SerializedObject(_asset);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_asset);
        }

        [Test]
        public void 整数の下限は切り上げて丸める()
        {
            SerializedProperty property = _serializedObject.FindProperty("_count");
            property.longValue = 1;

            Assert.That(NumericBoundsUtility.TryFindViolation(property, 1.5, true, out string actual), Is.True);
            Assert.That(actual, Is.EqualTo("1"));
            Assert.That(NumericBoundsUtility.Clamp(property, 1.5, true), Is.True);
            Assert.That(property.longValue, Is.EqualTo(2));
        }

        [Test]
        public void doubleの境界値は保存精度で比較する()
        {
            SerializedProperty property = _serializedObject.FindProperty("_preciseRatio");
            property.doubleValue = 0.1;

            Assert.That(NumericBoundsUtility.TryFindViolation(property, 0.1, true, out _), Is.False);
        }
    }
}
