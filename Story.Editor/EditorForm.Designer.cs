namespace Story.Editor
{
    partial class EditorForm
    {
        private System.ComponentModel.IContainer components = null;

        private MenuStrip menuStrip;
        private TreeView treeView;
        private Panel panelBlock;
        private Panel panelProperty;

        // Metadata
        private Label lblTitle;
        private TextBox txtTitle;
        private Label lblStartBlock;
        private TextBox txtStartBlock;

        // Block panel
        private Label lblBlockId;
        private TextBox txtBlockId;
        private Label lblBlockText;
        private TextBox txtBlockText;
        private CheckBox chkBlockFinal;
        private Button btnSaveBlock;
        private Button btnAddBlock;
        private Button btnDeleteBlock;
        private Label lblDecisions;
        private ListBox listDecisions;
        private Button btnAddDecision;
        private Button btnEditDecision;
        private Button btnDeleteDecision;

        // Property panel
        private Label lblPropKey;
        private TextBox txtPropKey;
        private Label lblPropMin;
        private NumericUpDown numPropMin;
        private Label lblPropMax;
        private NumericUpDown numPropMax;
        private Label lblPropInitial;
        private NumericUpDown numPropInitial;
        private Label lblPropHudLabel;
        private TextBox txtPropHudLabel;
        private CheckBox chkPropVisible;
        private Label lblPropHudOrder;
        private NumericUpDown numPropHudOrder;
        private Label lblPropOnMin;
        private TextBox txtPropOnMin;
        private Label lblPropOnMax;
        private TextBox txtPropOnMax;
        private Button btnSaveProperty;
        private Button btnAddProperty;
        private Button btnDeleteProperty;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            this.Text = "Story Editor";
            this.Size = new Size(1100, 750);
            this.BackColor = Color.FromArgb(30, 30, 45);

            // Menu
            menuStrip = new MenuStrip();
            menuStrip.BackColor = Color.FromArgb(40, 40, 55);
            menuStrip.ForeColor = Color.White;

            var menuFile = new ToolStripMenuItem("Fișier");
            var menuNew = new ToolStripMenuItem("Nou", null, menuNew_Click);
            var menuOpen = new ToolStripMenuItem("Deschide", null, menuOpen_Click);
            var menuSave = new ToolStripMenuItem("Salvează", null, menuSave_Click);
            var menuSaveAs = new ToolStripMenuItem("Salvează ca...", null, menuSaveAs_Click);
            var menuExit = new ToolStripMenuItem("Ieșire", null, menuExit_Click);
            menuFile.DropDownItems.AddRange(new ToolStripItem[]
                { menuNew, menuOpen, menuSave, menuSaveAs, new ToolStripSeparator(), menuExit });

            var menuTools = new ToolStripMenuItem("Instrumente");
            var menuValidate = new ToolStripMenuItem("Validează", null, menuValidate_Click);
            menuTools.DropDownItems.Add(menuValidate);

            menuStrip.Items.AddRange(new ToolStripItem[] { menuFile, menuTools });

            // Layout principal
            var splitMain = new SplitContainer
            {
                Dock = DockStyle.Fill,
                SplitterDistance = 280,
                BackColor = Color.FromArgb(30, 30, 45)
            };

            // Stanga - TreeView + butoane
            var panelLeft = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(25, 25, 40) };

            treeView = new TreeView
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(35, 35, 50),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.None
            };
            treeView.AfterSelect += treeView_AfterSelect;

            var panelTreeButtons = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 40,
                BackColor = Color.FromArgb(25, 25, 40)
            };

            btnAddBlock = new Button
            {
                Text = "+ Bloc",
                Width = 80,
                Height = 30,
                Location = new Point(5, 5),
                BackColor = Color.FromArgb(60, 120, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9)
            };
            btnAddBlock.Click += btnAddBlock_Click;

            btnDeleteBlock = new Button
            {
                Text = "- Bloc",
                Width = 80,
                Height = 30,
                Location = new Point(90, 5),
                BackColor = Color.FromArgb(120, 60, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9)
            };
            btnDeleteBlock.Click += btnDeleteBlock_Click;

            btnAddProperty = new Button
            {
                Text = "+ Prop",
                Width = 80,
                Height = 30,
                Location = new Point(175, 5),
                BackColor = Color.FromArgb(60, 60, 120),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9)
            };
            btnAddProperty.Click += btnAddProperty_Click;

            btnDeleteProperty = new Button
            {
                Text = "- Prop",
                Width = 80,
                Height = 30,
                Location = new Point(175, 5),
                BackColor = Color.FromArgb(120, 60, 120),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9),
                Visible = false
            };
            btnDeleteProperty.Click += btnDeleteProperty_Click;

            panelTreeButtons.Controls.AddRange(new Control[] { btnAddBlock, btnDeleteBlock, btnAddProperty, btnDeleteProperty });
            panelLeft.Controls.Add(treeView);
            panelLeft.Controls.Add(panelTreeButtons);

            // Metadata panel (top right)
            var panelMeta = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(35, 35, 50),
                Padding = new Padding(10)
            };

            lblTitle = new Label { Text = "Titlu:", ForeColor = Color.White, Location = new Point(10, 10), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtTitle = new TextBox { Location = new Point(80, 8), Width = 300, BackColor = Color.FromArgb(50, 50, 70), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 10) };
            txtTitle.TextChanged += txtTitle_TextChanged;

            lblStartBlock = new Label { Text = "Start:", ForeColor = Color.White, Location = new Point(10, 45), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtStartBlock = new TextBox { Location = new Point(80, 43), Width = 300, BackColor = Color.FromArgb(50, 50, 70), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 10) };
            txtStartBlock.TextChanged += txtStartBlock_TextChanged;

            panelMeta.Controls.AddRange(new Control[] { lblTitle, txtTitle, lblStartBlock, txtStartBlock });

            // Block Panel
            panelBlock = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(30, 30, 45),
                Padding = new Padding(10),
                Visible = false,
                AutoScroll = true
            };

            lblBlockId = new Label { Text = "ID Bloc:", ForeColor = Color.White, Location = new Point(10, 10), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtBlockId = new TextBox { Location = new Point(100, 8), Width = 350, BackColor = Color.FromArgb(50, 50, 70), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 10) };

            lblBlockText = new Label { Text = "Text:", ForeColor = Color.White, Location = new Point(10, 45), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtBlockText = new TextBox { Location = new Point(10, 65), Width = 680, Height = 120, Multiline = true, BackColor = Color.FromArgb(50, 50, 70), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 10), ScrollBars = ScrollBars.Vertical };

            chkBlockFinal = new CheckBox { Text = "Bloc final", ForeColor = Color.White, Location = new Point(10, 195), AutoSize = true, Font = new Font("Segoe UI", 10) };

            btnSaveBlock = new Button { Text = "Salvează bloc", Location = new Point(10, 225), Width = 130, Height = 35, BackColor = Color.FromArgb(60, 120, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10) };
            btnSaveBlock.Click += btnSaveBlock_Click;

            lblDecisions = new Label { Text = "Decizii:", ForeColor = Color.White, Location = new Point(10, 275), AutoSize = true, Font = new Font("Segoe UI", 11, FontStyle.Bold) };

            listDecisions = new ListBox { Location = new Point(10, 300), Width = 680, Height = 150, BackColor = Color.FromArgb(40, 40, 60), ForeColor = Color.White, Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle };

            btnAddDecision = new Button { Text = "+ Decizie", Location = new Point(10, 460), Width = 110, Height = 32, BackColor = Color.FromArgb(60, 120, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9) };
            btnAddDecision.Click += btnAddDecision_Click;

            btnEditDecision = new Button { Text = "Editează", Location = new Point(130, 460), Width = 110, Height = 32, BackColor = Color.FromArgb(60, 60, 120), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9) };
            btnEditDecision.Click += btnEditDecision_Click;

            btnDeleteDecision = new Button { Text = "Șterge", Location = new Point(250, 460), Width = 110, Height = 32, BackColor = Color.FromArgb(120, 60, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9) };
            btnDeleteDecision.Click += btnDeleteDecision_Click;

            panelBlock.Controls.AddRange(new Control[] { lblBlockId, txtBlockId, lblBlockText, txtBlockText, chkBlockFinal, btnSaveBlock, lblDecisions, listDecisions, btnAddDecision, btnEditDecision, btnDeleteDecision });

            // Property Panel
            panelProperty = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(30, 30, 45),
                Padding = new Padding(10),
                Visible = false,
                AutoScroll = true
            };

            int py = 10;
            lblPropKey = new Label { Text = "Cheie:", ForeColor = Color.White, Location = new Point(10, py), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtPropKey = new TextBox { Location = new Point(150, py - 2), Width = 250, BackColor = Color.FromArgb(50, 50, 70), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 10) };
            py += 35;

            lblPropMin = new Label { Text = "Minim:", ForeColor = Color.White, Location = new Point(10, py), AutoSize = true, Font = new Font("Segoe UI", 10) };
            numPropMin = new NumericUpDown { Location = new Point(150, py - 2), Width = 100, Minimum = -9999, Maximum = 9999, BackColor = Color.FromArgb(50, 50, 70), ForeColor = Color.White, Font = new Font("Segoe UI", 10) };
            py += 35;

            lblPropMax = new Label { Text = "Maxim:", ForeColor = Color.White, Location = new Point(10, py), AutoSize = true, Font = new Font("Segoe UI", 10) };
            numPropMax = new NumericUpDown { Location = new Point(150, py - 2), Width = 100, Minimum = -9999, Maximum = 9999, Value = 100, BackColor = Color.FromArgb(50, 50, 70), ForeColor = Color.White, Font = new Font("Segoe UI", 10) };
            py += 35;

            lblPropInitial = new Label { Text = "Valoare inițială:", ForeColor = Color.White, Location = new Point(10, py), AutoSize = true, Font = new Font("Segoe UI", 10) };
            numPropInitial = new NumericUpDown { Location = new Point(150, py - 2), Width = 100, Minimum = -9999, Maximum = 9999, Value = 50, BackColor = Color.FromArgb(50, 50, 70), ForeColor = Color.White, Font = new Font("Segoe UI", 10) };
            py += 35;

            lblPropHudLabel = new Label { Text = "Etichetă HUD:", ForeColor = Color.White, Location = new Point(10, py), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtPropHudLabel = new TextBox { Location = new Point(150, py - 2), Width = 200, BackColor = Color.FromArgb(50, 50, 70), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 10) };
            py += 35;

            chkPropVisible = new CheckBox { Text = "Vizibil în HUD", ForeColor = Color.White, Location = new Point(10, py), AutoSize = true, Font = new Font("Segoe UI", 10), Checked = true };
            py += 35;

            lblPropHudOrder = new Label { Text = "Ordine HUD:", ForeColor = Color.White, Location = new Point(10, py), AutoSize = true, Font = new Font("Segoe UI", 10) };
            numPropHudOrder = new NumericUpDown { Location = new Point(150, py - 2), Width = 80, Minimum = 1, Maximum = 999, BackColor = Color.FromArgb(50, 50, 70), ForeColor = Color.White, Font = new Font("Segoe UI", 10) };
            py += 35;

            lblPropOnMin = new Label { Text = "Bloc la minim:", ForeColor = Color.White, Location = new Point(10, py), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtPropOnMin = new TextBox { Location = new Point(150, py - 2), Width = 200, BackColor = Color.FromArgb(50, 50, 70), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 10) };
            py += 35;

            lblPropOnMax = new Label { Text = "Bloc la maxim:", ForeColor = Color.White, Location = new Point(10, py), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtPropOnMax = new TextBox { Location = new Point(150, py - 2), Width = 200, BackColor = Color.FromArgb(50, 50, 70), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 10) };
            py += 35;

            btnSaveProperty = new Button { Text = "Salvează proprietate", Location = new Point(10, py), Width = 180, Height = 35, BackColor = Color.FromArgb(60, 120, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10) };
            btnSaveProperty.Click += btnSaveProperty_Click;

            panelProperty.Controls.AddRange(new Control[] {
                lblPropKey, txtPropKey, lblPropMin, numPropMin, lblPropMax, numPropMax,
                lblPropInitial, numPropInitial, lblPropHudLabel, txtPropHudLabel,
                chkPropVisible, lblPropHudOrder, numPropHudOrder,
                lblPropOnMin, txtPropOnMin, lblPropOnMax, txtPropOnMax, btnSaveProperty
            });

            // Dreapta
            var panelRight = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(30, 30, 45) };
            var panelCenter = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(30, 30, 45) };
            panelCenter.Controls.Add(panelBlock);
            panelCenter.Controls.Add(panelProperty);
            panelRight.Controls.Add(panelCenter);
            panelRight.Controls.Add(panelMeta);

            splitMain.Panel1.Controls.Add(panelLeft);
            splitMain.Panel2.Controls.Add(panelRight);

            this.Controls.Add(splitMain);
            this.Controls.Add(menuStrip);
            this.MainMenuStrip = menuStrip;
        }
    }
}