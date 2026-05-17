using Story.Model;
using Story.Persistence;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Story.Editor
{
    public partial class EditorForm : Form
    {
        private StoryDefinition _story = new();
        private string? _tempFolder;
        private string? _currentZipPath;

        public EditorForm()
        {
            InitializeComponent();
            NewStory();
        }

        private void NewStory()
        {
            _story = new StoryDefinition { Title = "Poveste nouă", StartBlock = "" };
            _tempFolder = Path.Combine(Path.GetTempPath(), "StoryEditor_" + Guid.NewGuid());
            Directory.CreateDirectory(_tempFolder);
            Directory.CreateDirectory(Path.Combine(_tempFolder, "images"));
            RefreshTree();
            RefreshMetadata();
        }

        private void RefreshTree()
        {
            treeView.Nodes.Clear();

            var rootNode = new TreeNode("Story: " + _story.Title) { Tag = "root" };

            var propsNode = new TreeNode("Proprietăți") { Tag = "properties" };
            foreach (var prop in _story.Properties)
                propsNode.Nodes.Add(new TreeNode(prop.Key) { Tag = prop });
            rootNode.Nodes.Add(propsNode);

            var blocksNode = new TreeNode("Blocuri") { Tag = "blocks" };
            foreach (var block in _story.Blocks)
                blocksNode.Nodes.Add(new TreeNode(block.Id) { Tag = block });
            rootNode.Nodes.Add(blocksNode);

            treeView.Nodes.Add(rootNode);
            treeView.ExpandAll();
        }

        private void RefreshMetadata()
        {
            txtTitle.Text = _story.Title;
            txtStartBlock.Text = _story.StartBlock;
        }

        // Menu handlers
        private void menuNew_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Creezi o poveste nouă? Modificările nesalvate se vor pierde.",
                "Nou", MessageBoxButtons.YesNo) == DialogResult.Yes)
                NewStory();
        }

        private void menuOpen_Click(object sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog();
            dialog.Filter = "Story Files (*.zip)|*.zip";
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    _currentZipPath = dialog.FileName;
                    _tempFolder = Path.Combine(Path.GetTempPath(), "StoryEditor_" + Guid.NewGuid());
                    StoryRepository.ExtractToFolder(dialog.FileName, _tempFolder);
                    _story = StoryRepository.LoadFromFolder(_tempFolder);
                    RefreshTree();
                    RefreshMetadata();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Eroare: {ex.Message}", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void menuSave_Click(object sender, EventArgs e)
        {
            SaveStory();
        }

        private void menuSaveAs_Click(object sender, EventArgs e)
        {
            _currentZipPath = null;
            SaveStory();
        }

        private void SaveStory()
        {
            // Validare
            var errors = StoryValidator.Validate(_story);
            if (errors.Count > 0)
            {
                string msg = string.Join("\n", errors);
                if (MessageBox.Show($"Poveste cu erori:\n{msg}\n\nSalvezi oricum?",
                    "Validare", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                    return;
            }

            if (_currentZipPath == null)
            {
                using var dialog = new SaveFileDialog();
                dialog.Filter = "Story Files (*.zip)|*.zip";
                dialog.FileName = _story.Title + ".zip";
                if (dialog.ShowDialog() != DialogResult.OK) return;
                _currentZipPath = dialog.FileName;
            }

            try
            {
                StoryRepository.SaveToZip(_story, _currentZipPath, _tempFolder);
                MessageBox.Show("Salvat cu succes!", "Salvare", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare la salvare: {ex.Message}", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void menuValidate_Click(object sender, EventArgs e)
        {
            var errors = StoryValidator.Validate(_story);
            if (errors.Count == 0)
                MessageBox.Show("Povestea este validă!", "Validare", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show(string.Join("\n", errors), "Erori de validare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void menuExit_Click(object sender, EventArgs e) => Application.Exit();

        // Metadata
        private void txtTitle_TextChanged(object sender, EventArgs e)
        {
            _story.Title = txtTitle.Text;
        }

        private void txtStartBlock_TextChanged(object sender, EventArgs e)
        {
            _story.StartBlock = txtStartBlock.Text;
        }

        // Tree selection
        private void treeView_AfterSelect(object sender, TreeViewEventArgs e)
        {
            var node = e.Node;
            if (node?.Tag is StoryBlock block)
                ShowBlockPanel(block);
            else if (node?.Tag is StatePropertyDefinition prop)
                ShowPropertyPanel(prop);
            else
                HideAllPanels();
        }

        private void ShowBlockPanel(StoryBlock block)
        {
            panelBlock.Visible = true;
            panelProperty.Visible = false;
            txtBlockId.Text = block.Id;
            txtBlockText.Text = block.Text;
            chkBlockFinal.Checked = block.IsFinal;
            RefreshDecisionsList(block);
        }

        private void ShowPropertyPanel(StatePropertyDefinition prop)
        {
            panelBlock.Visible = false;
            panelProperty.Visible = true;
            txtPropKey.Text = prop.Key;
            numPropMin.Value = (decimal)prop.Min;
            numPropMax.Value = (decimal)prop.Max;
            numPropInitial.Value = (decimal)prop.Initial;
            txtPropHudLabel.Text = prop.HudLabel;
            chkPropVisible.Checked = prop.VisibleInHud;
            numPropHudOrder.Value = prop.HudOrder;
            txtPropOnMin.Text = prop.OnMinBlock ?? "";
            txtPropOnMax.Text = prop.OnMaxBlock ?? "";
        }

        private void HideAllPanels()
        {
            panelBlock.Visible = false;
            panelProperty.Visible = false;
        }

        private void RefreshDecisionsList(StoryBlock block)
        {
            listDecisions.Items.Clear();
            foreach (var d in block.Decisions)
                listDecisions.Items.Add(d.Text);
        }

        // Block buttons
        private void btnAddBlock_Click(object sender, EventArgs e)
        {
            var block = new StoryBlock { Id = "new.block" + _story.Blocks.Count, Text = "Text bloc nou" };
            _story.Blocks.Add(block);
            RefreshTree();
        }

        private void btnDeleteBlock_Click(object sender, EventArgs e)
        {
            if (treeView.SelectedNode?.Tag is StoryBlock block)
            {
                _story.Blocks.Remove(block);
                RefreshTree();
                HideAllPanels();
            }
        }

        private void btnSaveBlock_Click(object sender, EventArgs e)
        {
            if (treeView.SelectedNode?.Tag is StoryBlock block)
            {
                block.Id = txtBlockId.Text;
                block.Text = txtBlockText.Text;
                block.IsFinal = chkBlockFinal.Checked;
                RefreshTree();
                MessageBox.Show("Bloc salvat!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Property buttons
        private void btnAddProperty_Click(object sender, EventArgs e)
        {
            var prop = new StatePropertyDefinition
            {
                Key = "new.property" + _story.Properties.Count,
                Min = 0,
                Max = 100,
                Initial = 50,
                HudLabel = "Label",
                VisibleInHud = true,
                HudOrder = _story.Properties.Count + 1
            };
            _story.Properties.Add(prop);
            RefreshTree();
        }

        private void btnDeleteProperty_Click(object sender, EventArgs e)
        {
            if (treeView.SelectedNode?.Tag is StatePropertyDefinition prop)
            {
                _story.Properties.Remove(prop);
                RefreshTree();
                HideAllPanels();
            }
        }

        private void btnSaveProperty_Click(object sender, EventArgs e)
        {
            if (treeView.SelectedNode?.Tag is StatePropertyDefinition prop)
            {
                prop.Key = txtPropKey.Text;
                prop.Min = (double)numPropMin.Value;
                prop.Max = (double)numPropMax.Value;
                prop.Initial = (double)numPropInitial.Value;
                prop.HudLabel = txtPropHudLabel.Text;
                prop.VisibleInHud = chkPropVisible.Checked;
                prop.HudOrder = (int)numPropHudOrder.Value;
                prop.OnMinBlock = string.IsNullOrWhiteSpace(txtPropOnMin.Text) ? null : txtPropOnMin.Text;
                prop.OnMaxBlock = string.IsNullOrWhiteSpace(txtPropOnMax.Text) ? null : txtPropOnMax.Text;
                RefreshTree();
                MessageBox.Show("Proprietate salvată!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Decision buttons
        private void btnAddDecision_Click(object sender, EventArgs e)
        {
            if (treeView.SelectedNode?.Tag is StoryBlock block)
            {
                using var dlg = new DecisionEditDialog(_story.Properties, _story.Blocks);
                if (dlg.ShowDialog() == DialogResult.OK && dlg.Result != null)
                {
                    block.Decisions.Add(dlg.Result);
                    RefreshDecisionsList(block);
                }
            }
        }

        private void btnEditDecision_Click(object sender, EventArgs e)
        {
            if (treeView.SelectedNode?.Tag is StoryBlock block && listDecisions.SelectedIndex >= 0)
            {
                var decision = block.Decisions[listDecisions.SelectedIndex];
                using var dlg = new DecisionEditDialog(_story.Properties, _story.Blocks, decision);
                if (dlg.ShowDialog() == DialogResult.OK && dlg.Result != null)
                {
                    block.Decisions[listDecisions.SelectedIndex] = dlg.Result;
                    RefreshDecisionsList(block);
                }
            }
        }

        private void btnDeleteDecision_Click(object sender, EventArgs e)
        {
            if (treeView.SelectedNode?.Tag is StoryBlock block && listDecisions.SelectedIndex >= 0)
            {
                block.Decisions.RemoveAt(listDecisions.SelectedIndex);
                RefreshDecisionsList(block);
            }
        }
    }
}