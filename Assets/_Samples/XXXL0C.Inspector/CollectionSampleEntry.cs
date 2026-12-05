// サンプルなので、参照していないフィールドがある
#pragma warning disable CS0169, CS0414

using System;
using UnityEngine;

namespace XXXL0C.Inspector.Samples
{
    /// <summary>配列 / List の要素の中で装飾と検証が効くことを確かめるためのデータ。</summary>
    [Serializable]
    public sealed class CollectionSampleEntry
    {
        private const string GROUP_DETAIL = "詳細";

        [ReadOnly]
        [SerializeField] private string _id = "entry";

        [SerializeField] private bool _useTarget;

        // 要素の中でも兄弟フィールドを条件にできる。非表示のあいだは [Required] を評価しない
        [ShowIf(nameof(_useTarget))]
        [Required]
        [SerializeField] private Transform _target;

        [FoldoutGroup(GROUP_DETAIL)]
        [MinValue(0)]
        [Suffix("秒")]
        [SerializeField] private float _delay;

        [FoldoutGroup(GROUP_DETAIL)]
        [Label("メモ")]
        [SerializeField] private string _note;
    }
}
