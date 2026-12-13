using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace CricketManagementSystem1
{
    public partial class TeamManagementForm : Form
    {
        private TextBox txtTeamName, txtCoachName, txtHomeGround;
        private Button btnAddTeam, btnDeleteTeam;
        private DataGridView dgvTeams;
        private int selectedTeamId = 0;

        private readonly string cs = ConfigurationManager.ConnectionStrings["CricketDB"].ConnectionString;

        public TeamManagementForm()
        {
            Size = new Size(880, 600);
            Text = "Team Management";

            var lblTeam = new Label { Text = "Team Name:", Location = new Point(20, 20), AutoSize = true };
            txtTeamName = new TextBox { Location = new Point(20, 42), Width = 200 };

            var lblCoach = new Label { Text = "Coach Name:", Location = new Point(240, 20), AutoSize = true };
            txtCoachName = new TextBox { Location = new Point(240, 42), Width = 200 };

            var lblGround = new Label { Text = "Home Ground:", Location = new Point(460, 20), AutoSize = true };
            txtHomeGround = new TextBox { Location = new Point(460, 42), Width = 200 };

            btnAddTeam = new Button { Text = "Add Team", Location = new Point(680, 40), Width = 160, Height = 30 };
            btnDeleteTeam = new Button { Text = "Delete Team", Location = new Point(680, 75), Width = 160, Height = 30 };

            dgvTeams = new DataGridView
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
                lblTeam, txtTeamName, lblCoach, txtCoachName, lblGround, txtHomeGround,
                btnAddTeam, btnDeleteTeam, dgvTeams
            });

            Load += TeamManagementForm_Load_1;
            btnAddTeam.Click += btnAddTeam_Click;
            btnDeleteTeam.Click += btnDeleteTeam_Click;
            dgvTeams.CellClick += dgvTeams_CellClick;
        }

        private void TeamManagementForm_Load_1(object sender, EventArgs e)
        {
            LoadTeams();
        }

        private void LoadTeams()
        {
            SqlConnection con = new SqlConnection(cs);
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.TEAMS", con);
                DataTable dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                dgvTeams.DataSource = dt;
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

        private void btnAddTeam_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTeamName.Text) || string.IsNullOrWhiteSpace(txtCoachName.Text))
            {
                MessageBox.Show("Team Name and Coach are required.", "Validation Error");
                return;
            }

            SqlConnection con = new SqlConnection(cs);
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("AddTeam", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TeamName", txtTeamName.Text.Trim());
                cmd.Parameters.AddWithValue("@CoachName", txtCoachName.Text.Trim());
                cmd.Parameters.AddWithValue("@HomeGround", txtHomeGround.Text.Trim());

                cmd.ExecuteNonQuery();
                MessageBox.Show("Team added successfully.");
                LoadTeams();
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

        private void btnDeleteTeam_Click(object sender, EventArgs e)
        {
            if (selectedTeamId == 0)
            {
                MessageBox.Show("Select a team to delete.");
                return;
            }

            SqlConnection con = new SqlConnection(cs);
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("DeleteTeam", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TeamID", selectedTeamId);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Team deleted successfully.");
                LoadTeams();
                ClearFields();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show("Cannot delete this team because it is referenced in scheduled or completed matches.", "Delete Error",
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

        private void dgvTeams_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvTeams.Rows[e.RowIndex];
            selectedTeamId = row.Cells["TeamID"].Value != DBNull.Value
                ? Convert.ToInt32(row.Cells["TeamID"].Value) : 0;

            txtTeamName.Text = row.Cells["TeamName"].Value?.ToString() ?? string.Empty;
            txtCoachName.Text = row.Cells["CoachName"].Value?.ToString() ?? string.Empty;
            txtHomeGround.Text = row.Cells["HomeGround"].Value?.ToString() ?? string.Empty;
        }

        private void ClearFields()
        {
            selectedTeamId = 0;
            txtTeamName.Clear();
            txtCoachName.Clear();
            txtHomeGround.Clear();
        }
    }
}