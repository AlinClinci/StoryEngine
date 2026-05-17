using Story.Model;

namespace Story.Editor
{
    public class ConditionEditDialog : Form
    {
        public ConditionDefinition? Result { get; private set; }

        private TreeView treeCondition;
        private Panel panelEdit;
        private ComboBox cmbNodeType;
        private ComboBox cmbProperty;
        private ComboBox cmbOperator;
        private NumericUpDown numValue;
        private Button btnAddChild;
        private Button btnDeleteNode;
        private Button btnOk;
        private Button btnCancel;
        private Button btnClearCondition;

        private List<StatePropertyDefinition> _properties;
        private ConditionDefinition? _root;

        public ConditionEditDialog(List<StatePropertyDefinition> properties, ConditionDefinition? existing = null)
        {
            _properties = properties;
            _root = existing != null ? CloneCondition(existing) : null;
            InitializeComponent();
            RefreshTree();
        }

        private ConditionDefinition CloneCondition(ConditionDefinition c)
        {
            return new ConditionDefinition
            {
                Type = c.Type,
                Property = c.Property,
                Operator = c.Operator,
                Value = c.Value,
                Conditions = c.Conditions.Select(CloneCondition).ToList()
            };
        }

        private void InitializeComponent()
        {
            this.Text = "Editare Condiție";
            this.Size = new Size(620, 500);
            this.BackColor = Color.FromArgb(30, 30, 45);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;

            var lblTree = new Label { Text = "Arbore condiție:", ForeColor = Color.White, Location = new Point(10, 10), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) };

            treeCondition = new TreeView
            {
                Location = new Point(10, 35),
                Width = 280,
                Height = 350,
                BackColor = Color.FromArgb(40, 40, 60),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle
            };
            treeCondition.AfterSelect += TreeCondition_AfterSelect;

            btnClearCondition = new Button { Text = "Șterge tot", Location = new Point(10, 395), Width = 130, Height = 30, BackColor = Color.FromArgb(120, 60, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9) };
            btnClearCondition.Click += (s, e) => { _root = null; RefreshTree(); };

            // Panel editare nod
            panelEdit = new Panel { Location = new Point(305, 35), Width = 290, Height = 350, BackColor = Color.FromArgb(35, 35, 50), Visible = false };

            int py = 10;
            var lblType = new Label { Text = "Tip nod:", ForeColor = Color.White, Location = new Point(10, py), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbNodeType = new ComboBox { Location = new Point(110, py - 2), Width = 160, BackColor = Color.FromArgb(50, 50, 70), ForeColor = Color.White, Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbNodeType.Items.AddRange(new object[] { "COMPARISON", "AND", "OR" });
            cmbNodeType.SelectedIndexChanged += CmbNodeType_Changed;
            py += 35;

            var lblProp = new Label { Text = "Proprietate:", ForeColor = Color.White, Location = new Point(10, py), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbProperty = new ComboBox { Location = new Point(110, py - 2), Width = 160, BackColor = Color.FromArgb(50, 50, 70), ForeColor = Color.White, Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            foreach (var p in _properties) cmbProperty.Items.Add(p.Key);
            py += 35;

            var lblOp = new Label { Text = "Operator:", ForeColor = Color.White, Location = new Point(10, py), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbOperator = new ComboBox { Location = new Point(110, py - 2), Width = 100, BackColor = Color.FromArgb(50, 50, 70), ForeColor = Color.White, Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbOperator.Items.AddRange(new object[] { "<", "<=", ">", ">=", "==", "!=" });
            py += 35;

            var lblVal = new Label { Text = "Valoare:", ForeColor = Color.White, Location = new Point(10, py), AutoSize = true, Font = new Font("Segoe UI", 10) };
            numValue = new NumericUpDown { Location = new Point(110, py - 2), Width = 100, Minimum = -9999, Maximum = 9999, BackColor = Color.FromArgb(50, 50, 70), ForeColor = Color.White, Font = new Font("Segoe UI", 10) };
            py += 45;

            btnAddChild = new Button { Text = "+ Sub-condiție", Location = new Point(10, py), Width = 130, Height = 30, BackColor = Color.FromArgb(60, 60, 120), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9) };
            btnAddChild.Click += BtnAddChild_Click;
            py += 40;

            btnDeleteNode = new Button { Text = "Șterge nod", Location = new Point(10, py), Width = 130, Height = 30, BackColor = Color.FromArgb(120, 60, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9) };
            btnDeleteNode.Click += BtnDeleteNode_Click;

            var btnApplyNode = new Button { Text = "Aplică", Location = new Point(150, 10), Width = 80, Height = 30, BackColor = Color.FromArgb(60, 120, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9) };
            btnApplyNode.Click += BtnApplyNode_Click;

            panelEdit.Controls.AddRange(new Control[] { lblType, cmbNodeType, lblProp, cmbProperty, lblOp, cmbOperator, lblVal, numValue, btnAddChild, btnDeleteNode, btnApplyNode });

            var btnAddRoot = new Button { Text = "Adaugă nod rădăcină", Location = new Point(305, 395), Width = 180, Height = 30, BackColor = Color.FromArgb(60, 120, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9) };
            btnAddRoot.Click += (s, e) =>
            {
                if (_root == null)
                {
                    _root = new ConditionDefinition { Type = ConditionType.Comparison, Operator = "==" };
                    RefreshTree();
                }
            };

            btnOk = new Button { Text = "OK", Location = new Point(420, 430), Width = 80, Height = 32, BackColor = Color.FromArgb(60, 120, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10), DialogResult = DialogResult.OK };
            btnOk.Click += (s, e) => { Result = _root; };

            btnCancel = new Button { Text = "Anulare", Location = new Point(510, 430), Width = 80, Height = 32, BackColor = Color.FromArgb(120, 60, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10), DialogResult = DialogResult.Cancel };

            this.Controls.AddRange(new Control[] { lblTree, treeCondition, panelEdit, btnClearCondition, btnAddRoot, btnOk, btnCancel });
            this.AcceptButton = btnOk;
            this.CancelButton = btnCancel;
        }

        private void RefreshTree()
        {
            treeCondition.Nodes.Clear();
            if (_root != null)
            {
                var node = BuildTreeNode(_root);
                treeCondition.Nodes.Add(node);
                treeCondition.ExpandAll();
            }
            panelEdit.Visible = false;
        }

        private TreeNode BuildTreeNode(ConditionDefinition cond)
        {
            string label = cond.Type == ConditionType.Comparison
                ? $"{cond.Property} {cond.Operator} {cond.Value}"
                : cond.Type.ToString();
            var node = new TreeNode(label) { Tag = cond };
            foreach (var child in cond.Conditions)
                node.Nodes.Add(BuildTreeNode(child));
            return node;
        }

        private void TreeCondition_AfterSelect(object? sender, TreeViewEventArgs e)
        {
            if (e.Node?.Tag is ConditionDefinition cond)
            {
                panelEdit.Visible = true;
                cmbNodeType.SelectedIndex = cond.Type switch
                {
                    ConditionType.Comparison => 0,
                    ConditionType.And => 1,
                    ConditionType.Or => 2,
                    _ => 0
                };
                if (cond.Property != null)
                {
                    int idx = cmbProperty.Items.IndexOf(cond.Property);
                    if (idx >= 0) cmbProperty.SelectedIndex = idx;
                }
                if (cond.Operator != null)
                {
                    int idx = cmbOperator.Items.IndexOf(cond.Operator);
                    if (idx >= 0) cmbOperator.SelectedIndex = idx;
                }
                numValue.Value = (decimal)cond.Value;
                UpdatePanelVisibility(cond.Type);
            }
        }

        private void CmbNodeType_Changed(object? sender, EventArgs e)
        {
            var type = cmbNodeType.SelectedIndex switch { 1 => ConditionType.And, 2 => ConditionType.Or, _ => ConditionType.Comparison };
            UpdatePanelVisibility(type);
        }

        private void UpdatePanelVisibility(ConditionType type)
        {
            bool isComp = type == ConditionType.Comparison;
            cmbProperty.Visible = isComp;
            cmbOperator.Visible = isComp;
            numValue.Visible = isComp;
            btnAddChild.Visible = !isComp;
        }

        private void BtnApplyNode_Click(object? sender, EventArgs e)
        {
            if (treeCondition.SelectedNode?.Tag is ConditionDefinition cond)
            {
                cond.Type = cmbNodeType.SelectedIndex switch { 1 => ConditionType.And, 2 => ConditionType.Or, _ => ConditionType.Comparison };
                if (cond.Type == ConditionType.Comparison)
                {
                    cond.Property = cmbProperty.SelectedItem?.ToString();
                    cond.Operator = cmbOperator.SelectedItem?.ToString();
                    cond.Value = (double)numValue.Value;
                    cond.Conditions.Clear();
                }
                RefreshTree();
            }
        }

        private void BtnAddChild_Click(object? sender, EventArgs e)
        {
            if (treeCondition.SelectedNode?.Tag is ConditionDefinition cond && cond.Type != ConditionType.Comparison)
            {
                cond.Conditions.Add(new ConditionDefinition { Type = ConditionType.Comparison, Operator = "==" });
                RefreshTree();
            }
        }

        private void BtnDeleteNode_Click(object? sender, EventArgs e)
        {
            if (treeCondition.SelectedNode?.Tag is ConditionDefinition cond)
            {
                if (cond == _root) { _root = null; RefreshTree(); return; }
                DeleteFromTree(_root, cond);
                RefreshTree();
            }
        }

        private void DeleteFromTree(ConditionDefinition? parent, ConditionDefinition target)
        {
            if (parent == null) return;
            parent.Conditions.Remove(target);
            foreach (var child in parent.Conditions)
                DeleteFromTree(child, target);
        }
    }
}