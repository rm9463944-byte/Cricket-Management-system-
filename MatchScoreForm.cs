using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace CricketManagementSystem1
{
    public partial class MatchScoreForm : Form
    {
        private ComboBox cmbMatchSelect, cmbTeamSelect, cmbInnings;
        private NumericUpDown nudRuns, nudWickets, nudOvers;
        private Button btnSaveScore, btnSavePerformance;
        private DataGridView dgvPlayerStats;
        string cs = ConfigurationManager.ConnectionStrings["CricketDB"].ConnectionString;

        public MatchScoreForm()
        {
            this.Size = new Size(880, 600);

            Label lblMatch = new Label { Text = "Select Match:", Location = new Point(20, 20), AutoSize = true };
            cmbMatchSelect = new ComboBox { Location = new Point(20, 42), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblTeam = new Label { Text = "Team:", Location = new Point(210, 20), AutoSize = true };
            cmbTeamSelect = new ComboBox { Location = new Point(210, 42), Width = 160, DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblInnings = new Label { Text = "Innings:", Location = new Point(380, 20), AutoSize = true };
            cmbInnings = new ComboBox { Location = new Point(380, 42), Width = 75, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbInnings.Items.AddRange(new object[] { 1, 2 });

            Label lblRuns = new Label { Text = "Runs:", Location = new Point(465, 20), AutoSize = true };
            nudRuns = new NumericUpDown { Location = new Point(465, 42), Width = 65, Maximum = 500 };

            Label lblWickets = new Label { Text = "Wickets:", Location = new Point(540, 20), AutoSize = true };
            nudWickets = new NumericUpDown { Location = new Point(540, 42), Width = 60, Maximum = 10 };

            Label lblOvers = new Label { Text = "Overs:", Location = new Point(610, 20), AutoSize = true };
            nudOvers = new NumericUpDown { Location = new Point(610, 42), Width = 70, Maximum = 50, DecimalPlaces = 1, Increment = 0.1M };

            btnSaveScore = new Button { Text = "Save Score", Location = new Point(690, 40), Width = 150, Height = 28 };
            btnSaveScore.Click += btnSaveScore_Click;

            Label lblPlayerPerf = new Label { Text = "Individual Player Match Performance Input", Font = new Font("Arial", 10, FontStyle.Bold), Location = new Point(20, 95), AutoSize = true };

            dgvPlayerStats = new DataGridView { Location = new Point(20, 120), Size = new Size(820, 380), AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, AutoGenerateColumns = false };
            dgvPlayerStats.Columns.Add("playerID", "Player ID");
            dgvPlayerStats.Columns.Add("playerName", "Player Name");
            dgvPlayerStats.Columns.Add("runsScored", "Runs");
            dgvPlayerStats.Columns.Add("ballsFaced", "Balls");
            dgvPlayerStats.Columns.Add("fours", "4s");
            dgvPlayerStats.Columns.Add("sixes", "6s");
            dgvPlayerStats.Columns.Add("oversBowled", "Overs");
            dgvPlayerStats.Columns.Add("runsConceded", "Conceded");
            dgvPlayerStats.Columns.Add("wicketsTaken", "Wickets");

            dgvPlayerStats.Columns["playerID"].DataPropertyName = "PlayerID";
            dgvPlayerStats.Columns["playerName"].DataPropertyName = "PlayerName";
            dgvPlayerStats.Columns["runsScored"].DataPropertyName = "RunsScored";
            dgvPlayerStats.Columns["ballsFaced"].DataPropertyName = "BallsFaced";
            dgvPlayerStats.Columns["fours"].DataPropertyName = "Fours";
            dgvPlayerStats.Columns["sixes"].DataPropertyName = "Sixes";
            dgvPlayerStats.Columns["oversBowled"].DataPropertyName = "OversBowled";
            dgvPlayerStats.Columns["runsConceded"].DataPropertyName = "RunsConceded";
            dgvPlayerStats.Columns["wicketsTaken"].DataPropertyName = "WicketsTaken";

            btnSavePerformance = new Button { Text = "Save Player Performance Grid", Location = new Point(20, 510), Width = 820, Height = 35 };
            btnSavePerformance.Click += btnSavePerformance_Click;

            this.Controls.AddRange(new Control[] { lblMatch, cmbMatchSelect, lblTeam, cmbTeamSelect, lblInnings, cmbInnings, lblRuns, nudRuns, lblWickets, nudWickets, lblOvers, nudOvers, btnSaveScore, lblPlayerPerf, dgvPlayerStats, btnSavePerformance });
            this.Load += MatchScoreForm_Load;
            cmbMatchSelect.SelectedIndexChanged += cmbMatchSelect_SelectedIndexChanged;
        }

        private void MatchScoreForm_Load(object sender, EventArgs e)
        {
            LoadMatches();
            LoadTeams();
            LoadPlayerPerformances();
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
                MessageBox.Show("Error loading matches: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void LoadTeams()
        {
            SqlConnection con = new SqlConnection(cs);
            try
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT TeamID, TeamName FROM dbo.TEAMS", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbTeamSelect.DisplayMember = "TeamName";
                cmbTeamSelect.ValueMember = "TeamID";
                cmbTeamSelect.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading teams: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void cmbMatchSelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadPlayerPerformances();
        }

        private void LoadPlayerPerformances()
        {
            SqlConnection con = new SqlConnection(cs);
            try
            {
                con.Open();
                string sql = @"SELECT p.PlayerID,
                                      p.FirstName + ' ' + p.LastName AS PlayerName,
                                      ISNULL(pmp.RunsScored, 0) AS RunsScored,
                                      ISNULL(pmp.BallsFaced, 0) AS BallsFaced,
                                      ISNULL(pmp.Fours, 0) AS Fours,
                                      ISNULL(pmp.Sixes, 0) AS Sixes,
                                      ISNULL(pmp.OversBowled, 0) AS OversBowled,
                                      ISNULL(pmp.RunsConceded, 0) AS RunsConceded,
                                      ISNULL(pmp.WicketsTaken, 0) AS WicketsTaken
                               FROM dbo.PLAYERS p
                               LEFT JOIN dbo.PLAYER_MATCH_PERFORMANCES pmp
                                   ON p.PlayerID = pmp.PlayerID AND pmp.MatchID = @MatchID";
                SqlCommand cmd = new SqlCommand(sql, con);
                int matchId = cmbMatchSelect.SelectedValue != null && int.TryParse(cmbMatchSelect.SelectedValue.ToString(), out int mId) ? mId : 0;
                cmd.Parameters.AddWithValue("@MatchID", matchId);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvPlayerStats.AutoGenerateColumns = false;
                dgvPlayerStats.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading player performances: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void btnSaveScore_Click(object sender, EventArgs e)
        {
            if (cmbMatchSelect.SelectedValue == null || cmbTeamSelect.SelectedValue == null || cmbInnings.SelectedItem == null)
            {
                MessageBox.Show("Please select a match, team, and innings.", "Validation Error");
                return;
            }

            SqlConnection con = new SqlConnection(cs);
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("RecordMatchScore", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@matchID", Convert.ToInt32(cmbMatchSelect.SelectedValue));
                cmd.Parameters.AddWithValue("@teamID", Convert.ToInt32(cmbTeamSelect.SelectedValue));
                cmd.Parameters.AddWithValue("@inningsNumber", Convert.ToInt32(cmbInnings.SelectedItem));
                cmd.Parameters.AddWithValue("@runsScored", (int)nudRuns.Value);
                cmd.Parameters.AddWithValue("@wicketsLost", (int)nudWickets.Value);
                cmd.Parameters.AddWithValue("@oversBowled", nudOvers.Value);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Score recorded successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Score Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void btnSavePerformance_Click(object sender, EventArgs e)
        {
            if (cmbMatchSelect.SelectedValue == null)
            {
                MessageBox.Show("Please select a match first.", "Validation Error");
                return;
            }

            dgvPlayerStats.EndEdit();
            int matchId = Convert.ToInt32(cmbMatchSelect.SelectedValue);

            SqlConnection con = new SqlConnection(cs);
            try
            {
                con.Open();
                foreach (DataGridViewRow row in dgvPlayerStats.Rows)
                {
                    if (row.IsNewRow || row.Cells["playerID"].Value == null) continue;

                    SqlCommand cmd = new SqlCommand("RecordPlayerPerformance", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MatchID", matchId);
                    cmd.Parameters.AddWithValue("@PlayerID", Convert.ToInt32(row.Cells["playerID"].Value));
                    cmd.Parameters.AddWithValue("@RunsScored", Convert.ToInt32(row.Cells["runsScored"].Value ?? 0));
                    cmd.Parameters.AddWithValue("@BallsFaced", Convert.ToInt32(row.Cells["ballsFaced"].Value ?? 0));
                    cmd.Parameters.AddWithValue("@Fours", Convert.ToInt32(row.Cells["fours"].Value ?? 0));
                    cmd.Parameters.AddWithValue("@Sixes", Convert.ToInt32(row.Cells["sixes"].Value ?? 0));
                    cmd.Parameters.AddWithValue("@OversBowled", Convert.ToDecimal(row.Cells["oversBowled"].Value ?? 0));
                    cmd.Parameters.AddWithValue("@RunsConceded", Convert.ToInt32(row.Cells["runsConceded"].Value ?? 0));
                    cmd.Parameters.AddWithValue("@WicketsTaken", Convert.ToInt32(row.Cells["wicketsTaken"].Value ?? 0));
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Player performances saved successfully.");
                LoadPlayerPerformances();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Performance Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }
    }
}