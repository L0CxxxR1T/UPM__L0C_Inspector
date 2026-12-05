// サンプルなので、参照していないフィールドがある
#pragma warning disable CS0169, CS0414

using UnityEngine;

namespace XXXL0C.Inspector.Samples
{
    /// <summary>
    /// 個別 CustomEditor から InspectorBuilder.Build を呼ぶ例の対象。
    /// _renderer の [Required] の Error と、CustomEditor 側で足したボタンの両方が出ること。
    /// </summary>
    public sealed class CustomEditorSampleBehaviour : MonoBehaviour
    {
        [Required]
        [SerializeField] private Renderer _renderer;

        [SerializeField, Min(0f)] private float _radius = 1f;
    }
}
