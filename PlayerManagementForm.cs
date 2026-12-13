using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace CricketManagementSystem1
{
    public partial class PlayerManagementForm : Form
    {
        private TextBox txtFirstName, txtLastName, txtBattingStyle, txtBowlingStyle;
        private ComboBox cmbRole, cmbTeam;
        private DateTimePicker dtpDOB;
        private Button btnAdd, btnDelete;
        private DataGridView dgvPlayers;
        private int selectedPlayerId = 0;

        string cs = ConfigurationManager.ConnectionStrings["CricketDB"].ConnectionString;

        public PlayerManagementForm()
        {
            Size = new Size(880, 600);
            Text = "Player Management";

            var lblFirst = new Label { Text = "First Name:", Location = new Point(20, 20), AutoSize = true };
            txtFirstName = new TextBox { Location = new Point(20, 42), Width = 150 };

            var lblLast = new Label { Text = "Last Name:", Location = new Point(190, 20), AutoSize = true };
            txtLastName = new TextBox { Location = new Point(190, 42), Width = 150 };

            var lblRole = new Label { Text = "Role:", Location = new Point(360, 20), AutoSize = true };
            cmbRole = new ComboBox { Location = new Point(360, 42), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRole.Items.AddRange(new object[] { "Batsman", "Bowler", "All-Rounder", "Wicket-Keeper" });

            var lblTeam = new Label { Text = "Team:", Location = new Point(530, 20), AutoSize = true };
            cmbTeam = new ComboBox { Location = new Point(530, 42), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };

            var lblBat = new Label { Text = "Batting Style:", Location = new Point(20, 80), AutoSize = true };
            txtBattingStyle = new TextBox { Location = new Point(20, 102), Width = 150 };

            var lblBowl = new Label { Text = "Bowling Style:", Location = new Point(190, 80), AutoSize = true };
            txtBowlingStyle = new TextBox { Location = new Point(190, 102), Width = 150 };

            var lblDOB = new Label { Text = "Date of Birth:", Location = new Point(360, 80), AutoSize = true };
            dtpDOB = new DateTimePicker { Location = new Point(360, 102), Width = 150, Format = DateTimePickerFormat.Short };

            btnAdd = new Button { Text = "Add Player", Location = new Point(700, 40), Width = 140, Height = 30 };
            btnDelete = new Button { Text = "Delete", Location = new Point(700, 75), Width = 140, Height = 30 };

            dgvPlayers = new DataGridView
            {
                Location = new Point(20, 160),
                Size = new Size(820, 380),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true
            };

            Controls.AddRange(new Control[]
            {
                lblFirst, txtFirstName, lblLast, txtLastName, lblRole, cmbRole,
                lblTeam, cmbTeam, lblBat, txtBattingStyle, lblBowl, txtBowlingStyle,
                lblDOB, dtpDOB, btnAdd, btnDelete, dgvPlayers
            });

            Load += PlayerManagementForm_Load;
            btnAdd.Click += btnAdd_Click;
            btnDelete.Click += btnDelete_Click;
            dgvPlayers.CellClick += dgvPlayers_CellClick;
        }

        private void PlayerManagementForm_Load(object sender, EventArgs e)
        {
            LoadTeams();
            LoadPlayers();
        }

        private void LoadTeams()
        {
            SqlConnection con = new SqlConnection(cs);
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT TeamID, TeamName FROM dbo.TEAMS", con);
                DataTable dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                cmbTeam.DisplayMember = "TeamName";
                cmbTeam.ValueMember = "TeamID";
                cmbTeam.DataSource = dt;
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

        private void LoadPlayers()
        {
            SqlConnection con = new SqlConnection(cs);
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.PLAYERS", con);
                DataTable dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                dgvPlayers.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading players: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                cmbRole.SelectedIndex < 0)
            {
                MessageBox.Show("First Name, Last Name, and Role are required.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            SqlConnection con = new SqlConnection(cs);
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("AddPlayer", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@teamID", cmbTeam.SelectedValue ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@firstName", txtFirstName.Text.Trim());
                cmd.Parameters.AddWithValue("@lastName", txtLastName.Text.Trim());
                cmd.Parameters.AddWithValue("@role", cmbRole.Text.Trim());
                cmd.Parameters.AddWithValue("@battingStyle", txtBattingStyle.Text.Trim());
                cmd.Parameters.AddWithValue("@bowlingStyle", txtBowlingStyle.Text.Trim());
                cmd.Parameters.AddWithValue("@dateOfBirth", dtpDOB.Value.Date);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Player added successfully.");
                LoadPlayers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Insert Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedPlayerId == 0)
            {
                MessageBox.Show("Select a player record to delete.");
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this player?", "Confirm Delete",
                MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            SqlConnection con = new SqlConnection(cs);
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM dbo.PLAYERS WHERE PlayerID = @PlayerID", con);
                cmd.Parameters.AddWithValue("@PlayerID", selectedPlayerId);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Player deleted successfully.");
                LoadPlayers();
                ClearFields();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show("Cannot delete player because they are referenced in match records.", "Delete Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private object GetCellValue(DataGridViewRow row, string colName)
        {
            return dgvPlayers.Columns.Contains(colName) ? row.Cells[colName].Value : null;
        }

        private void dgvPlayers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvPlayers.Rows[e.RowIndex];
            var idVal = GetCellValue(row, "PlayerID");
            selectedPlayerId = (idVal != null && idVal != DBNull.Value) ? Convert.ToInt32(idVal) : 0;

            txtFirstName.Text = GetCellValue(row, "FirstName")?.ToString() ?? string.Empty;
            txtLastName.Text = GetCellValue(row, "LastName")?.ToString() ?? string.Empty;
            cmbRole.Text = GetCellValue(row, "Role")?.ToString() ?? string.Empty;
            txtBattingStyle.Text = GetCellValue(row, "BattingStyle")?.ToString() ?? string.Empty;
            txtBowlingStyle.Text = GetCellValue(row, "BowlingStyle")?.ToString() ?? string.Empty;

            var teamVal = GetCellValue(row, "TeamID");
            if (teamVal != null && teamVal != DBNull.Value && !(cmbTeam.SelectedValue is DataRowView))
                cmbTeam.SelectedValue = Convert.ToInt32(teamVal);

            var dobVal = GetCellValue(row, "DateOfBirth") ?? GetCellValue(row, "DOB");
            if (dobVal != null && dobVal != DBNull.Value)
            {
                if (dobVal is DateTime dt && dt >= dtpDOB.MinDate && dt <= dtpDOB.MaxDate)
                    dtpDOB.Value = dt;
                else if (DateTime.TryParse(dobVal.ToString(), out DateTime parsedDob) &&
                         parsedDob >= dtpDOB.MinDate && parsedDob <= dtpDOB.MaxDate)
                    dtpDOB.Value = parsedDob;
            }
        }

        private void ClearFields()
        {
            selectedPlayerId = 0;
            txtFirstName.Clear();
            txtLastName.Clear();
            txtBattingStyle.Clear();
            txtBowlingStyle.Clear();
            cmbRole.SelectedIndex = -1;
            if (cmbTeam.Items.Count > 0) cmbTeam.SelectedIndex = 0;
            if (DateTime.Today >= dtpDOB.MinDate && DateTime.Today <= dtpDOB.MaxDate)
                dtpDOB.Value = DateTime.Today;
        }
    }
}