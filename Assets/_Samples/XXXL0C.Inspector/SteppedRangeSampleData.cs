// サンプルなので、参照していないフィールドがある
#pragma warning disable CS0169, CS0414

using System;
using UnityEngine;

namespace XXXL0C.Inspector.Samples
{
    /// <summary>
    /// [SteppedMinMaxSlider] を FloatRange 以外の自作型に付ける例。_min / _max フィールドを持てば使える。
    /// </summary>
    [Serializable]
    public struct SteppedRangeSampleData
    {
        [SerializeField] private float _min;
        [SerializeField] private float _max;
    }
}
