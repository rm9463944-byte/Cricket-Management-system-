using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace CricketManagementSystem1
{
    public partial class MatchSchedulingForm : Form
    {
        private ComboBox cmbTeam1, cmbTeam2, cmbVenue;
        private DateTimePicker dtpMatchDate;
        private Button btnSchedule;
        string cs = ConfigurationManager.ConnectionStrings["CricketDB"].ConnectionString;

        private void MatchSchedulingForm_Load(object sender, EventArgs e)
        {
            LoadMatches();
            LoadTeams();
            LoadVenues();
        }

        private DataGridView dgvSchedule;

        public MatchSchedulingForm()
        {
            this.Size = new Size(880, 600);

            Label lblT1 = new Label { Text = "Team 1:", Location = new Point(20, 20), AutoSize = true };
            cmbTeam1 = new ComboBox { Location = new Point(20, 42), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblT2 = new Label { Text = "Team 2:", Location = new Point(220, 20), AutoSize = true };
            cmbTeam2 = new ComboBox { Location = new Point(220, 42), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblVenue = new Label { Text = "Venue:", Location = new Point(420, 20), AutoSize = true };
            cmbVenue = new ComboBox { Location = new Point(420, 42), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblDate = new Label { Text = "Date & Time:", Location = new Point(620, 20), AutoSize = true };
            dtpMatchDate = new DateTimePicker { Location = new Point(620, 42), Width = 200, CustomFormat = "yyyy-MM-dd HH:mm", Format = DateTimePickerFormat.Custom };

            btnSchedule = new Button { Text = "Schedule Match", Location = new Point(20, 80), Width = 800, Height = 35 };

            dgvSchedule = new DataGridView { Location = new Point(20, 130), Size = new Size(800, 410), AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            dgvSchedule.Columns.Add("matchID", "Match ID");
            dgvSchedule.Columns.Add("team1", "Team 1");
            dgvSchedule.Columns.Add("team2", "Team 2");
            dgvSchedule.Columns.Add("venue", "Venue");
            dgvSchedule.Columns.Add("matchDate", "Match Date");
            dgvSchedule.Columns.Add("status", "Status");
            dgvSchedule.Columns.Add("winnerTeam", "WinnerTeam");

            this.Controls.AddRange(new Control[] { lblT1, cmbTeam1, lblT2, cmbTeam2, lblVenue, cmbVenue, lblDate, dtpMatchDate, btnSchedule, dgvSchedule });
            this.Load += MatchSchedulingForm_Load;
            btnSchedule.Click += btnSchedule_Click;
        }
       

        private void btnSchedule_Click(object sender, EventArgs e)
        {
            if (cmbTeam1.SelectedValue == null || cmbTeam2.SelectedValue == null || cmbTeam1.SelectedValue.Equals(cmbTeam2.SelectedValue))
            {
                MessageBox.Show("Please select two different teams.", "Validation Error");
                return;
            }
            if (cmbVenue.SelectedValue == null)
            {
                MessageBox.Show("Please select a venue.", "Validation Error");
                return;
            }

            SqlConnection con = new SqlConnection(cs);
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("ScheduleMatch", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Team1ID" , Convert.ToInt32(cmbTeam1.SelectedValue));
                cmd.Parameters.AddWithValue("@Team2ID", Convert.ToInt32(cmbTeam2.SelectedValue));
                cmd.Parameters.AddWithValue("@MatchDate", dtpMatchDate.Value.Date);
                cmd.Parameters.AddWithValue("@VenueID", Convert.ToInt32(cmbVenue.SelectedValue));

                cmd.ExecuteNonQuery();
                MessageBox.Show("Match scheduled successfully.");
                LoadMatches();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Scheduling Error: " + ex.Message);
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
                SqlDataAdapter da1 = new SqlDataAdapter("SELECT TeamID, TeamName FROM TEAMS", con);
                DataTable dt1 = new DataTable();
                da1.Fill(dt1);
                cmbTeam1.DataSource = dt1;
                cmbTeam1.DisplayMember = "TeamName";
                cmbTeam1.ValueMember = "TeamID";

                SqlDataAdapter da2 = new SqlDataAdapter("SELECT TeamID, TeamName FROM TEAMS", con);
                DataTable dt2 = new DataTable();
                da2.Fill(dt2);
                cmbTeam2.DataSource = dt2;
                cmbTeam2.DisplayMember = "TeamName";
                cmbTeam2.ValueMember = "TeamID";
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

        private void LoadVenues()
        {
            SqlConnection con = new SqlConnection(cs);
            try
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT VenueID, VenueName FROM VENUES", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbVenue.DataSource = dt;
                cmbVenue.DisplayMember = "VenueName";
                cmbVenue.ValueMember = "VenueID";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading venues: " + ex.Message);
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
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM MATCHES", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvSchedule.AutoGenerateColumns = false;
                dgvSchedule.Columns["matchID"].DataPropertyName = "MatchID";
                dgvSchedule.Columns["team1"].DataPropertyName = "Team1ID";
                dgvSchedule.Columns["team2"].DataPropertyName = "Team2ID";
                dgvSchedule.Columns["venue"].DataPropertyName = "VenueID";
                dgvSchedule.Columns["matchDate"].DataPropertyName = "MatchDate";
                dgvSchedule.Columns["status"].DataPropertyName = "matchStatus";
                dgvSchedule.Columns["winnerTeam"].DataPropertyName = "winnerTeamID";
                dgvSchedule.DataSource = dt;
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
    }
}