// サンプルなので、参照していないフィールドがある
#pragma warning disable CS0169, CS0414

using System;
using UnityEngine;

namespace XXXL0C.Inspector.Samples
{
    /// <summary>ネストしたクラス内の検証を確認するためのデータ。</summary>
    [Serializable]
    public sealed class NestedSampleData
    {
        // ネストしていても検証は再帰する（未設定なら親フィールドの下に "Data.Material" として出る）
        [Required]
        [SerializeField] private Material _material;

        // 自前展開される場所では効く。Dictionary の値など展開されない場所では、反映されない旨が Warning で出る
        [ReadOnly]
        [SerializeField] private string _note;
    }
}
