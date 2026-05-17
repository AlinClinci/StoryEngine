using Story.Engine;
using Story.Model;
using Story.Persistence;

namespace Story.Player
{
    public partial class PlayerForm : Form
    {
        private GameEngine _engine = new();
        private string? _currentZipPath;

        public PlayerForm()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "Story Player";
            this.Size = new Size(900, 700);
            this.MinimumSize = new Size(700, 500);
        }

        // Deschide poveste
        private void btnOpen_Click(object sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog();
            dialog.Filter = "Story Files (*.zip)|*.zip|All Files (*.*)|*.*";
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                LoadStory(dialog.FileName);
            }
        }

        private void LoadStory(string zipPath)
        {
            try
            {
                _currentZipPath = zipPath;
                var story = StoryRepository.LoadFromZip(zipPath);
                _engine.LoadStory(story);
                RefreshUI();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare la încărcare: {ex.Message}", "Eroare",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshUI()
        {
            var block = _engine.CurrentBlock;
            if (block == null) return;

            // Titlu
            lblTitle.Text = _engine.GetStory().Title;
            lblBlockId.Text = $"Bloc: {block.Id}";

            // Text bloc
            rtbText.Text = block.Text;

            // HUD
            RefreshHud();

            // Decizii
            RefreshDecisions();

            // Final
            if (_engine.IsGameOver())
            {
                flowDecisions.Controls.Clear();
                var lblFinal = new Label
                {
                    Text = "~ Sfârșit ~",
                    Font = new Font("Segoe UI", 14, FontStyle.Bold),
                    ForeColor = Color.Gold,
                    AutoSize = true,
                    Padding = new Padding(10)
                };
                flowDecisions.Controls.Add(lblFinal);
            }
        }

        private void RefreshHud()
        {
            flowHud.Controls.Clear();
            var visible = _engine.GetStory().Properties
                .Where(p => p.VisibleInHud)
                .OrderBy(p => p.HudOrder);

            foreach (var prop in visible)
            {
                double val = _engine.State.GetValue(prop.Key);
                var lbl = new Label
                {
                    Text = $"{prop.HudLabel}: {val}",
                    AutoSize = true,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    ForeColor = Color.White,
                    Padding = new Padding(5, 3, 5, 3)
                };
                flowHud.Controls.Add(lbl);
            }
        }

        private void RefreshDecisions()
        {
            flowDecisions.Controls.Clear();
            var decisions = _engine.GetAvailableDecisions();

            foreach (var decision in decisions)
            {
                var btn = new Button
                {
                    Text = decision.Text,
                    Width = 820,
                    Height = 45,
                    Font = new Font("Segoe UI", 11),
                    BackColor = Color.FromArgb(60, 60, 80),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand,
                    Tag = decision
                };
                btn.FlatAppearance.BorderColor = Color.FromArgb(100, 100, 130);
                btn.Click += DecisionButton_Click;
                flowDecisions.Controls.Add(btn);
            }
        }

        private void DecisionButton_Click(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is DecisionDefinition decision)
            {
                _engine.MakeDecision(decision);
                RefreshUI();
            }
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            if (_currentZipPath != null)
                LoadStory(_currentZipPath);
        }

        private void btnSaveState_Click(object sender, EventArgs e)
        {
            using var dialog = new SaveFileDialog();
            dialog.Filter = "Save Files (*.sav)|*.sav";
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                var state = _engine.State.GetAllValues();
                var blockId = _engine.CurrentBlock?.Id ?? "";
                var save = new SaveData { BlockId = blockId, Properties = state };
                string json = System.Text.Json.JsonSerializer.Serialize(save);
                File.WriteAllText(dialog.FileName, json);
                MessageBox.Show("Stare salvată!", "Salvare", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnLoadState_Click(object sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog();
            dialog.Filter = "Save Files (*.sav)|*.sav";
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string json = File.ReadAllText(dialog.FileName);
                    var save = System.Text.Json.JsonSerializer.Deserialize<SaveData>(json);
                    if (save != null)
                    {
                        foreach (var kvp in save.Properties)
                            _engine.State.SetValue(kvp.Key, kvp.Value);
                        RefreshUI();
                        MessageBox.Show("Stare încărcată!", "Încărcare", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Eroare: {ex.Message}", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }

    public class SaveData
    {
        public string BlockId { get; set; } = string.Empty;
        public Dictionary<string, double> Properties { get; set; } = new();
    }
}