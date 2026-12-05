using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine.UIElements;

namespace XXXL0C.Inspector.Editor
{
    /// <summary>
    /// 構築済みツリーに紐付く更新パス。可視性 → 編集可否 → 検証 → バッジ伝播 / 空グループ判定 の順に走る。
    /// </summary>
    internal sealed class InspectorSession
    {
        private readonly SerializedObject _serializedObject;
        private readonly List<InspectorRow> _rows = new List<InspectorRow>();
        private readonly List<ValidationMessage> _buffer = new List<ValidationMessage>();
        private readonly Dictionary<string, InspectorRow> _rowsByPath =
            new Dictionary<string, InspectorRow>(StringComparer.Ordinal);
        private readonly Predicate<string> _hasOwnRow;

        private GroupNode _groupRoot;
        private bool _refreshScheduled;

        public InspectorSession(SerializedObject serializedObject)
        {
            _serializedObject = serializedObject;
            _hasOwnRow = path => _rowsByPath.ContainsKey(path);
        }

        /// <summary>登録済みの行数。後から組んだ行だけを更新するときの起点に使う。</summary>
        public int RowCount => _rows.Count;

        public void SetGroupRoot(GroupNode groupRoot) => _groupRoot = groupRoot;

        /// <summary>
        /// 行を登録する。展開したネストクラスは親→子の順に登録される前提で、
        /// 更新パスは親の非表示を子に引き継ぐ。
        /// </summary>
        public void Register(InspectorRow row)
        {
            _rows.Add(row);
            _rowsByPath[row.PropertyPath] = row;
        }

        /// <summary>
        /// 配列の要素を組み直すときに、前の中身の行を外す。
        /// 同じパスに新しい行が登録済みなら、そちらは残す（ListView は片付けと再利用の順序を保証しない）。
        /// </summary>
        public void Unregister(List<InspectorRow> rows)
        {
            if (rows.Count == 0) return;

            HashSet<InspectorRow> removed = new HashSet<InspectorRow>(rows);
            _rows.RemoveAll(removed.Contains);

            foreach (InspectorRow row in rows)
            {
                if (_rowsByPath.TryGetValue(row.PropertyPath, out InspectorRow current) && current == row)
                {
                    _rowsByPath.Remove(row.PropertyPath);
                }
            }
        }

        public void Refresh() => RefreshFrom(0);

        /// <summary>startIndex 番目以降に登録された行だけを更新する。後から組んだ配列の要素に使う。</summary>
        public void RefreshFrom(int startIndex)
        {
            // 複数選択時は混在値で誤検知が出る。誤検知は警告全体の信頼を落とすので出さない側を選ぶ
            bool multiEditing = _serializedObject.targetObjects.Length > 1;

            for (int i = startIndex; i < _rows.Count; i++)
            {
                RefreshRow(_rows[i], multiEditing);
            }

            _groupRoot?.Update();
        }

        /// <summary>
        /// 次のスケジューラの周回で全体を更新する。何度呼んでも1回にまとまる。
        /// 配列の要素の行が増減すると、コレクションの行の検証結果（どの子を自前で検証するか）が変わるため。
        /// </summary>
        public void ScheduleRefresh(VisualElement scheduler)
        {
            if (_refreshScheduled) return;

            _refreshScheduled = true;
            scheduler.schedule.Execute(() =>
            {
                _refreshScheduled = false;
                Refresh();
            });
        }

        private void RefreshRow(InspectorRow row, bool multiEditing)
        {
            _buffer.Clear();

            // SerializedProperty はキャッシュせずパスから引き直す。Undo や再シリアライズで stale になるため
            SerializedProperty property = _serializedObject.FindProperty(row.PropertyPath);

            // 親が隠れているなら子も評価しない。隠れた親の中身を未設定だと責めても直せない
            bool visible = IsParentVisible(row.PropertyPath)
                && (property == null
                    || VisibilityEvaluator.IsVisible(property, row.FieldInfo, row.Attributes, row.Label, _buffer));
            row.SetVisible(visible);

            bool enabled = !visible
                || property == null
                || VisibilityEvaluator.IsEnabled(property, row.FieldInfo, row.Attributes, row.Label, _buffer);
            bool active = visible && enabled && IsParentActive(row.PropertyPath);
            row.SetEnabled(enabled, active);

            // 非表示・編集不可のフィールドは検証しない（設定できないものを未設定だと責めない）
            if (active && !multiEditing && property != null)
            {
                ValidationWalker.Collect(property, row.FieldInfo, _buffer, _hasOwnRow);
            }

            if (!row.MatchesMessages(_buffer)) row.ApplyMessages(_buffer);
        }

        /// <summary>
        /// 自前展開したネストクラス・配列の親行が非表示なら false。トップレベルの行は常に true。
        /// </summary>
        private bool IsParentVisible(string propertyPath)
        {
            InspectorRow parent = FindParentRow(propertyPath);
            return parent == null || parent.IsVisible;
        }

        /// <summary>自前展開したネストクラス・配列の親行が非表示または編集不可なら false。</summary>
        private bool IsParentActive(string propertyPath)
        {
            InspectorRow parent = FindParentRow(propertyPath);
            return parent == null || parent.IsActive;
        }

        /// <summary>
        /// 最も近い祖先の行を返す。配列の要素そのものは行を持たないので、その上のコレクションの行まで遡る。
        /// </summary>
        private InspectorRow FindParentRow(string propertyPath)
        {
            string parentPath = PropertyPathUtility.GetParentPath(propertyPath);
            while (parentPath.Length > 0)
            {
                if (_rowsByPath.TryGetValue(parentPath, out InspectorRow parent)) return parent;

                parentPath = PropertyPathUtility.GetParentPath(parentPath);
            }

            return null;
        }
    }
}
