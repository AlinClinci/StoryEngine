namespace Story.Player
{
    partial class PlayerForm
    {
        private System.ComponentModel.IContainer components = null;

        private MenuStrip menuStrip;
        private ToolStripMenuItem menuFile;
        private ToolStripMenuItem menuOpen;
        private ToolStripMenuItem menuRestart;
        private ToolStripMenuItem menuSaveState;
        private ToolStripMenuItem menuLoadState;
        private ToolStripMenuItem menuExit;

        private Label lblTitle;
        private Label lblBlockId;
        private FlowLayoutPanel flowHud;
        private RichTextBox rtbText;
        private FlowLayoutPanel flowDecisions;

        private Button btnOpen;
        private Button btnRestart;
        private Button btnSaveState;
        private Button btnLoadState;
        private Button btnExit;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            // Menu
            menuStrip = new MenuStrip();
            menuFile = new ToolStripMenuItem("Fișier");
            menuOpen = new ToolStripMenuItem("Deschide poveste", null, btnOpen_Click);
            menuRestart = new ToolStripMenuItem("Restart", null, btnRestart_Click);
            menuSaveState = new ToolStripMenuItem("Salvează stare", null, btnSaveState_Click);
            menuLoadState = new ToolStripMenuItem("Încarcă stare", null, btnLoadState_Click);
            menuExit = new ToolStripMenuItem("Ieșire", null, btnExit_Click);
            menuFile.DropDownItems.AddRange(new ToolStripItem[]
                { menuOpen, menuRestart, new ToolStripSeparator(),
                  menuSaveState, menuLoadState, new ToolStripSeparator(), menuExit });
            menuStrip.Items.Add(menuFile);
            menuStrip.BackColor = Color.FromArgb(40, 40, 55);
            menuStrip.ForeColor = Color.White;

            // Title
            lblTitle = new Label
            {
                Text = "Story Player",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(30, 30, 45),
                Dock = DockStyle.Top,
                Height = 50,
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Block ID
            lblBlockId = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                BackColor = Color.FromArgb(30, 30, 45),
                Dock = DockStyle.Top,
                Height = 22,
                TextAlign = ContentAlignment.MiddleCenter
            };

            // HUD
            flowHud = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 40,
                BackColor = Color.FromArgb(25, 25, 40),
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(5, 5, 5, 0)
            };

            // Text
            rtbText = new RichTextBox
            {
                Dock = DockStyle.Top,
                Height = 220,
                Font = new Font("Segoe UI", 12),
                BackColor = Color.FromArgb(35, 35, 50),
                ForeColor = Color.WhiteSmoke,
                BorderStyle = BorderStyle.None,
                ReadOnly = true,
                Padding = new Padding(15),
                ScrollBars = RichTextBoxScrollBars.Vertical
            };

            // Decisions
            flowDecisions = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(30, 30, 45),
                FlowDirection = FlowDirection.TopDown,
                Padding = new Padding(10),
                AutoScroll = true
            };

            // Form
            this.BackColor = Color.FromArgb(30, 30, 45);
            this.Controls.Add(flowDecisions);
            this.Controls.Add(rtbText);
            this.Controls.Add(flowHud);
            this.Controls.Add(lblBlockId);
            this.Controls.Add(lblTitle);
            this.Controls.Add(menuStrip);
            this.MainMenuStrip = menuStrip;
        }
    }
}