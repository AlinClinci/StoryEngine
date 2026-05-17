using Story.Model;

namespace Story.Editor
{
    public class DecisionEditDialog : Form
    {
        public DecisionDefinition? Result { get; private set; }

        private TextBox txtText;
        private TextBox txtTarget;
        private ListBox listEffects;
        private Button btnAddEffect;
        private Button btnDeleteEffect;
        private Button btnEditCondition;
        private Button btnOk;
        private Button btnCancel;
        private Label lblCondition;

        private List<StatePropertyDefinition> _properties;
        private List<StoryBlock> _blocks;
        private DecisionDefinition _decision;
        private ConditionDefinition? _condition;

        public DecisionEditDialog(List<StatePropertyDefinition> properties, List<StoryBlock> blocks, DecisionDefinition? existing = null)
        {
            _properties = properties;
            _blocks = blocks;
            _decision = existing != null ? new DecisionDefinition
            {
                Text = existing.Text,
                TargetBlock = existing.TargetBlock,
                Effects = new List<EffectDefinition>(existing.Effects),
                Condition = existing.Condition
            } : new DecisionDefinition();
            _condition = _decision.Condition;
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = "Editare Decizie";
            this.Size = new Size(500, 450);
            this.BackColor = Color.FromArgb(30, 30, 45);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;

            int y = 15;

            var lblText = new Label { Text = "Text decizie:", ForeColor = Color.White, Location = new Point(10, y), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtText = new TextBox { Location = new Point(160, y - 2), Width = 300, BackColor = Color.FromArgb(50, 50, 70), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 10) };
            y += 35;

            var lblTarget = new Label { Text = "Bloc țintă:", ForeColor = Color.White, Location = new Point(10, y), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtTarget = new TextBox { Location = new Point(160, y - 2), Width = 300, BackColor = Color.FromArgb(50, 50, 70), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 10) };
            y += 35;

            var lblCond = new Label { Text = "Condiție:", ForeColor = Color.White, Location = new Point(10, y), AutoSize = true, Font = new Font("Segoe UI", 10) };
            lblCondition = new Label { Text = "Nicio condiție", ForeColor = Color.LightGray, Location = new Point(160, y), AutoSize = true, Font = new Font("Segoe UI", 10) };
            btnEditCondition = new Button { Text = "Editează condiție", Location = new Point(330, y - 3), Width = 130, Height = 28, BackColor = Color.FromArgb(60, 60, 120), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9) };
            btnEditCondition.Click += (s, e) =>
            {
                using var dlg = new ConditionEditDialog(_properties, _condition);
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    _condition = dlg.Result;
                    lblCondition.Text = _condition != null ? _condition.Type.ToString() : "Nicio condiție";
                }
            };
            y += 35;

            var lblEffects = new Label { Text = "Efecte:", ForeColor = Color.White, Location = new Point(10, y), AutoSize = true, Font = new Font("Segoe UI", 11, FontStyle.Bold) };
            y += 25;

            listEffects = new ListBox { Location = new Point(10, y), Width = 460, Height = 130, BackColor = Color.FromArgb(40, 40, 60), ForeColor = Color.White, Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle };
            y += 140;

            btnAddEffect = new Button { Text = "+ Efect", Location = new Point(10, y), Width = 100, Height = 30, BackColor = Color.FromArgb(60, 120, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9) };
            btnAddEffect.Click += BtnAddEffect_Click;

            btnDeleteEffect = new Button { Text = "- Efect", Location = new Point(120, y), Width = 100, Height = 30, BackColor = Color.FromArgb(120, 60, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9) };
            btnDeleteEffect.Click += (s, e) =>
            {
                if (listEffects.SelectedIndex >= 0)
                {
                    _decision.Effects.RemoveAt(listEffects.SelectedIndex);
                    RefreshEffects();
                }
            };
            y += 40;

            btnOk = new Button { Text = "OK", Location = new Point(280, y), Width = 90, Height = 32, BackColor = Color.FromArgb(60, 120, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10), DialogResult = DialogResult.OK };
            btnOk.Click += BtnOk_Click;

            btnCancel = new Button { Text = "Anulare", Location = new Point(380, y), Width = 90, Height = 32, BackColor = Color.FromArgb(120, 60, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10), DialogResult = DialogResult.Cancel };

            this.Controls.AddRange(new Control[] { lblText, txtText, lblTarget, txtTarget, lblCond, lblCondition, btnEditCondition, lblEffects, listEffects, btnAddEffect, btnDeleteEffect, btnOk, btnCancel });
            this.AcceptButton = btnOk;
            this.CancelButton = btnCancel;
        }

        private void LoadData()
        {
            txtText.Text = _decision.Text;
            txtTarget.Text = _decision.TargetBlock;
            lblCondition.Text = _condition != null ? _condition.Type.ToString() : "Nicio condiție";
            RefreshEffects();
        }

        private void RefreshEffects()
        {
            listEffects.Items.Clear();
            foreach (var e in _decision.Effects)
                listEffects.Items.Add($"{e.Type}: {e.Property} {(e.Type == EffectType.Add ? (e.Value >= 0 ? "+" : "") : "=")} {e.Value}");
        }

        private void BtnAddEffect_Click(object? sender, EventArgs e)
        {
            if (_properties.Count == 0)
            {
                MessageBox.Show("Nu există proprietăți definite!", "Atenție", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var dlg = new EffectEditDialog(_properties);
            if (dlg.ShowDialog() == DialogResult.OK && dlg.Result != null)
            {
                _decision.Effects.Add(dlg.Result);
                RefreshEffects();
            }
        }

        private void BtnOk_Click(object? sender, EventArgs e)
        {
            _decision.Text = txtText.Text;
            _decision.TargetBlock = txtTarget.Text;
            _decision.Condition = _condition;
            Result = _decision;
        }
    }

    public class EffectEditDialog : Form
    {
        public EffectDefinition? Result { get; private set; }
        private ComboBox cmbProperty;
        private ComboBox cmbType;
        private NumericUpDown numValue;

        public EffectEditDialog(List<StatePropertyDefinition> properties)
        {
            this.Text = "Adaugă Efect";
            this.Size = new Size(380, 220);
            this.BackColor = Color.FromArgb(30, 30, 45);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;

            int y = 15;
            var lblProp = new Label { Text = "Proprietate:", ForeColor = Color.White, Location = new Point(10, y), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbProperty = new ComboBox { Location = new Point(140, y - 2), Width = 210, BackColor = Color.FromArgb(50, 50, 70), ForeColor = Color.White, Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            foreach (var p in properties) cmbProperty.Items.Add(p.Key);
            if (cmbProperty.Items.Count > 0) cmbProperty.SelectedIndex = 0;
            y += 35;

            var lblType = new Label { Text = "Tip efect:", ForeColor = Color.White, Location = new Point(10, y), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbType = new ComboBox { Location = new Point(140, y - 2), Width = 210, BackColor = Color.FromArgb(50, 50, 70), ForeColor = Color.White, Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbType.Items.AddRange(new object[] { "Add (adaugă)", "Set (setează)" });
            cmbType.SelectedIndex = 0;
            y += 35;

            var lblVal = new Label { Text = "Valoare:", ForeColor = Color.White, Location = new Point(10, y), AutoSize = true, Font = new Font("Segoe UI", 10) };
            numValue = new NumericUpDown { Location = new Point(140, y - 2), Width = 120, Minimum = -9999, Maximum = 9999, BackColor = Color.FromArgb(50, 50, 70), ForeColor = Color.White, Font = new Font("Segoe UI", 10) };
            y += 45;

            var btnOk = new Button { Text = "OK", Location = new Point(140, y), Width = 80, Height = 32, BackColor = Color.FromArgb(60, 120, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, DialogResult = DialogResult.OK };
            btnOk.Click += (s, e) =>
            {
                Result = new EffectDefinition
                {
                    Property = cmbProperty.SelectedItem?.ToString() ?? "",
                    Type = cmbType.SelectedIndex == 0 ? EffectType.Add : EffectType.Set,
                    Value = (double)numValue.Value
                };
            };
            var btnCancel = new Button { Text = "Anulare", Location = new Point(230, y), Width = 80, Height = 32, BackColor = Color.FromArgb(120, 60, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, DialogResult = DialogResult.Cancel };

            this.Controls.AddRange(new Control[] { lblProp, cmbProperty, lblType, cmbType, lblVal, numValue, btnOk, btnCancel });
            this.AcceptButton = btnOk;
            this.CancelButton = btnCancel;
        }
    }
}