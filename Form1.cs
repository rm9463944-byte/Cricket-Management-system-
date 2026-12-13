using System;
using System.Drawing;
using System.Windows.Forms;

namespace CricketManagementSystem1
{
    public partial class Form1 : Form
    {
        private Panel sidebarPanel;
        private Panel contentPanel;
        private Button btnPlayers;
        private Button btnTeams;
        private Button btnMatches;
        private Button btnScores;
        private Button btnReports;

        public Form1()
        {
            InitializeComponent();
            SetupDashboardLayout();
        }

        private void SetupDashboardLayout()
        {
            this.Text = "Cricket Management System - Dashboard";
            this.Size = new Size(1100, 680);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Sidebar and Content Area
            sidebarPanel = new Panel { Dock = DockStyle.Left, Width = 200, BackColor = Color.FromArgb(30, 40, 55) };
            contentPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(245, 247, 250) };

            btnPlayers = CreateNavButton("Players", 20);
            btnTeams = CreateNavButton("Teams", 70);
            btnMatches = CreateNavButton("Schedule", 120);
            btnScores = CreateNavButton("Live Scores", 170);
            btnReports = CreateNavButton("Reports", 220);

            // Wire up sidebar clicks to switch the active form inside contentPanel
            btnPlayers.Click += (s, e) => LoadForm(new PlayerManagementForm());
            btnTeams.Click += (s, e) => LoadForm(new TeamManagementForm());
            btnMatches.Click += (s, e) => LoadForm(new MatchSchedulingForm());
            btnScores.Click += (s, e) => LoadForm(new MatchScoreForm());
            btnReports.Click += (s, e) => LoadForm(new ReportsForm());

            sidebarPanel.Controls.AddRange(new Control[] { btnPlayers, btnTeams, btnMatches, btnScores, btnReports });
            this.Controls.Add(contentPanel);
            this.Controls.Add(sidebarPanel);

            // Load Player Management screen by default on start
            LoadForm(new PlayerManagementForm());
        }

        private Button CreateNavButton(string text, int top)
        {
            return new Button
            {
                Text = text,
                Top = top,
                Left = 10,
                Width = 180,
                Height = 40,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0)
            };
        }

        private void LoadForm(Form childForm)
        {
            contentPanel.Controls.Clear();
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            contentPanel.Controls.Add(childForm);
            childForm.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }
    }
}