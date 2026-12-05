// サンプルなので、参照していないフィールドがある
#pragma warning disable CS0169, CS0414

using System.Collections.Generic;
using UnityEngine;

namespace XXXL0C.Inspector.Samples
{
    /// <summary>
    /// 配列 / List の要素の中の装飾と検証の確認用。
    /// _entries と _entryArray の要素の中で [ReadOnly] / [ShowIf] / [Label] / [Suffix] / グループが効くこと。
    /// 要素の中の未設定の [Required] が要素の見出しとリストの見出しにエラーバッジとして出ること。
    /// 要素の追加・削除・並べ替えをしても、表示と検証が要素の位置に追従すること。
    /// _drawerOwnedList は Drawer 側で描かれ、中の [ReadOnly] が反映されない旨の Warning が出ること。
    /// </summary>
    public sealed class CollectionSampleBehaviour : MonoBehaviour
    {
        [SerializeField] private List<CollectionSampleEntry> _entries = new List<CollectionSampleEntry>();

        // リストに付けた [Label] は見出しを差し替える
        [Label("配列")]
        [SerializeField] private CollectionSampleEntry[] _entryArray = new CollectionSampleEntry[0];

        // 要素の型が Drawer を持つので、要素は展開されず標準のリスト表示のまま
        [SerializeField] private List<DrawerOwnedSampleData> _drawerOwnedList = new List<DrawerOwnedSampleData>();
    }
}
