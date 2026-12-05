using System;
using UnityEditor;
using UnityEngine.UIElements;

namespace XXXL0C.Inspector.Editor
{
    /// <summary>
    /// 要素のクラスを自前展開する配列 / List の本体。
    /// 見た目と操作（追加・削除・並べ替え・サイズ欄）は PropertyField が作るリストに揃え、
    /// 要素の中身だけを InspectorBuilder の行で組む。
    /// </summary>
    internal sealed class CollectionField : ListView
    {
        private readonly SerializedObject _serializedObject;
        private readonly string _propertyPath;

        private Func<SerializedProperty, VisualElement, Action> _buildElement;

        /// <summary>リストの見出しのうち、表示名の並び。バッジを置く場所に使う。</summary>
        public VisualElement BadgeHost { get; }

        public CollectionField(SerializedProperty property, bool reorderable)
        {
            _serializedObject = property.serializedObject;
            _propertyPath = property.propertyPath;

            // PropertyField が配列に組む ListView と同じ設定にする
            bindingPath = property.propertyPath;
            viewDataKey = property.propertyPath;
            headerTitle = property.displayName;
            showFoldoutHeader = true;
            showBoundCollectionSize = true;
            showAddRemoveFooter = true;
            showBorder = true;
            showAlternatingRowBackgrounds = AlternatingRowBackground.None;
            virtualizationMethod = CollectionVirtualizationMethod.DynamicHeight;
            this.reorderable = reorderable;
            reorderMode = ListViewReorderMode.Animated;
            AddToClassList(InspectorClassNames.COLLECTION);

            // サイズ欄が見出しの右端に重なるので、バッジは表示名の直後に置く（USS で表示名を伸ばさない）
            Foldout header = this.Q<Foldout>(className: foldoutHeaderUssClassName);
            BadgeHost = header?.Q(className: Toggle.inputUssClassName) ?? (VisualElement)this;

            makeItem = () => new VisualElement();
            unbindItem = (item, _) => Teardown(item);
            destroyItem = Teardown;
        }

        /// <summary>
        /// 要素の中身を組む処理を渡す。処理は要素の入れ物に中身を足し、片付けの処理を返す。
        /// バインド前（InspectorBuilder.Build の中）に1回だけ呼ぶ。
        /// </summary>
        public void SetElementBuilder(Func<SerializedProperty, VisualElement, Action> buildElement)
        {
            _buildElement = buildElement;
            bindItem = BindElement;
        }

        private void BindElement(VisualElement item, int index)
        {
            // unbindItem を経ずに再利用されても、前の中身の行が残らないようにする
            Teardown(item);

            SerializedProperty collection = _serializedObject.FindProperty(_propertyPath);

            // 複数選択編集では短い方の長さに揃うので、範囲外の添字は来ない想定。来たら空のままにする
            if (collection == null || index >= collection.arraySize) return;

            item.userData = _buildElement(collection.GetArrayElementAtIndex(index), item);
        }

        private static void Teardown(VisualElement item)
        {
            if (item.userData is Action teardown) teardown();

            item.userData = null;
            item.Clear();
        }
    }
}
