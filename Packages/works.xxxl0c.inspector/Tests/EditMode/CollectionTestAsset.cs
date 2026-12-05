// テスト用の入れ物なので、C# からは参照しないフィールドがある
#pragma warning disable CS0169

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace XXXL0C.Inspector.Tests.EditMode
{
    /// <summary>CollectionExpansionTest 用の SerializedObject の元。</summary>
    internal sealed class CollectionTestAsset : ScriptableObject
    {
        [SerializeField] private List<Entry> _entries = new List<Entry> { new Entry() };
        [SerializeField] private List<DrawerEntry> _drawerEntries = new List<DrawerEntry> { new DrawerEntry() };

        [Serializable]
        internal sealed class Entry
        {
            [Required]
            [SerializeField] private Material _material;

            [ReadOnly]
            [SerializeField] private string _note;
        }

        [Serializable]
        internal sealed class DrawerEntry
        {
            [ReadOnly]
            [SerializeField] private string _note;

            [SerializeField] private Inner _inner = new Inner();
        }

        [Serializable]
        internal sealed class Inner
        {
            [ReadOnly]
            [SerializeField] private string _innerNote;
        }
    }

    /// <summary>DrawerEntry を自前展開の対象から外すための Drawer。描画の中身は使わない。</summary>
    [CustomPropertyDrawer(typeof(CollectionTestAsset.DrawerEntry))]
    internal sealed class CollectionTestDrawerEntryDrawer : PropertyDrawer
    {
    }
}
