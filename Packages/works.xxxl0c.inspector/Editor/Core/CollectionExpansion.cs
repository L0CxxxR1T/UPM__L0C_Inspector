using System;
using System.Reflection;
using UnityEngine;

namespace XXXL0C.Inspector.Editor
{
    /// <summary>
    /// 配列 / List の要素をインスペクタで自前展開するかの判定。
    /// InspectorBuilder と ValidationWalker が同じ基準を使わないと、「反映されない」警告の有無が3層で食い違う。
    /// </summary>
    internal static class CollectionExpansion
    {
        /// <summary>
        /// コレクションの要素を1つずつ自前展開してよいか。判定できない場合は展開しない側に倒れる。
        /// </summary>
        /// <param name="field">コレクションを宣言しているフィールド。</param>
        /// <param name="collectionType">配列 / List の型。</param>
        /// <param name="depth">コレクションの行の深さ。要素の中身はさらに2段深い扱いになる。</param>
        public static bool CanExpandElements(FieldInfo field, Type collectionType, int depth)
        {
            // 要素1段 + 要素の中身1段。ネストクラスの展開と同じ深さで打ち切るため、要素の段も数える
            if (depth + 1 >= InspectionLimits.MAX_NESTED_DEPTH) return false;
            if (field == null) return false;

            // 具象型が要素ごとに変わり、ツリーの作り直しが要るので展開しない（ネストクラスと同じ扱い）
            if (field.IsDefined(typeof(SerializeReference), false)) return false;

            Type elementType = SerializedFieldUtility.GetCollectionElementType(collectionType);
            if (!SerializedFieldUtility.CanContainSerializedFields(elementType)) return false;
            if (!InspectedTypeCache.ContainsHandledAttributes(elementType)) return false;

            // 他人の Drawer の描画を奪わない。属性の Drawer は Unity が要素ごとに当てるので、これも対象
            if (PropertyDrawerRegistry.HasDrawer(elementType)) return false;
            if (PropertyDrawerRegistry.HasAttributeDrawer(field)) return false;

            return !HasFieldFactory(field);
        }

        /// <summary>本体を差し替える属性が付いていれば、展開はそのファクトリに任せる。</summary>
        private static bool HasFieldFactory(FieldInfo field)
        {
            foreach (object candidate in field.GetCustomAttributes(false))
            {
                if (candidate is Attribute attribute && ExtensionRegistry.FindFieldFactory(attribute.GetType()) != null)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
