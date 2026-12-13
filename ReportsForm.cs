using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace CricketManagementSystem1
{
    public partial class ReportsForm : Form
    {
        private TabControl tabReports;
        private TabPage tabStandings, tabScorecard, tabPlayerStats;
        private DataGridView dgvStandings, dgvScorecard, dgvPlayerStats;
        private ComboBox cmbMatchSelect, cmbPlayerSelect;
        string cs = ConfigurationManager.ConnectionStrings["CricketDB"].ConnectionString;

        public ReportsForm()
        {
            this.Size = new Size(880, 620);
            this.Text = "Reports";

            tabReports = new TabControl { Location = new Point(20, 20), Size = new Size(825, 540) };

            tabStandings = new TabPage { Text = "Team Standings" };
            tabScorecard = new TabPage { Text = "Match Scorecards" };
            tabPlayerStats = new TabPage { Text = "Player Career Stats" };

            dgvStandings = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, ReadOnly = true };

            Label lblMatch = new Label { Text = "Match:", Location = new Point(15, 18), AutoSize = true };
            cmbMatchSelect = new ComboBox { Location = new Point(65, 14), Width = 240, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbMatchSelect.SelectedIndexChanged += cmbMatchSelect_SelectedIndexChanged;
            dgvScorecard = new DataGridView { Location = new Point(15, 50), Size = new Size(785, 440), AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, ReadOnly = true };

            Label lblPlayer = new Label { Text = "Player:", Location = new Point(15, 18), AutoSize = true };
            cmbPlayerSelect = new ComboBox { Location = new Point(65, 14), Width = 240, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbPlayerSelect.SelectedIndexChanged += cmbPlayerSelect_SelectedIndexChanged;
            dgvPlayerStats = new DataGridView { Location = new Point(15, 50), Size = new Size(785, 440), AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, ReadOnly = true };

            tabStandings.Controls.Add(dgvStandings);
            tabScorecard.Controls.AddRange(new Control[] { lblMatch, cmbMatchSelect, dgvScorecard });
            tabPlayerStats.Controls.AddRange(new Control[] { lblPlayer, cmbPlayerSelect, dgvPlayerStats });

            tabReports.TabPages.Add(tabStandings);
            tabReports.TabPages.Add(tabScorecard);
            tabReports.TabPages.Add(tabPlayerStats);

            this.Controls.Add(tabReports);
            this.Load += ReportsForm_Load;
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            LoadTeamStandings();
            LoadMatches();
            LoadPlayers();
            LoadScorecard();
            LoadPlayerCareerStats();
        }

        private void LoadTeamStandings()
        {
            SqlConnection con = new SqlConnection(cs);
            try
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM dbo.fn_GetTeamPerformanceSummary()", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvStandings.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Standings Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void LoadMatches()
        {
            SqlConnection con = new SqlConnection(cs);
            try
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT MatchID, CAST(MatchID AS VARCHAR(20)) + ' - ' + CONVERT(VARCHAR(20), MatchDate, 23) AS MatchLabel FROM dbo.MATCHES", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbMatchSelect.DisplayMember = "MatchLabel";
                cmbMatchSelect.ValueMember = "MatchID";
                cmbMatchSelect.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Matches Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void LoadPlayers()
        {
            SqlConnection con = new SqlConnection(cs);
            try
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT PlayerID, FirstName + ' ' + LastName AS PlayerName FROM dbo.PLAYERS", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbPlayerSelect.DisplayMember = "PlayerName";
                cmbPlayerSelect.ValueMember = "PlayerID";
                cmbPlayerSelect.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Players Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void cmbMatchSelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadScorecard();
        }

        private void cmbPlayerSelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadPlayerCareerStats();
        }

        private void LoadScorecard()
        {
            if (cmbMatchSelect.SelectedValue == null || cmbMatchSelect.SelectedValue is DataRowView) return;

            SqlConnection con = new SqlConnection(cs);
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.fn_GetMatchScorecard(@MatchID)", con);
                cmd.Parameters.AddWithValue("@MatchID", Convert.ToInt32(cmbMatchSelect.SelectedValue));
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvScorecard.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Scorecard Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void LoadPlayerCareerStats()
        {
            if (cmbPlayerSelect.SelectedValue == null || cmbPlayerSelect.SelectedValue is DataRowView) return;

            SqlConnection con = new SqlConnection(cs);
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.fn_GetPlayerCareerStats(@PlayerID)", con);
                cmd.Parameters.AddWithValue("@PlayerID", Convert.ToInt32(cmbPlayerSelect.SelectedValue));
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvPlayerStats.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Player Stats Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }
    }
}