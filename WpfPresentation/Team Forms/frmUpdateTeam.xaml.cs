using DataDomain;
using LogicLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WpfPresentation
{
    /// <summary>
    /// Interaction logic for frmUpdateTeam.xaml
    /// </summary>
    public partial class frmUpdateTeam : Window
    {
        private ITeamManager _teamManager;
        public Team _team;

        public frmUpdateTeam(Team team)
        {
            _team = team;
             _teamManager = new TeamManager();
           
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            txtTeamID.Text = _team.TeamID.ToString();
            txtOldTeamName.Text = _team.TeamName;
            txtOldTeamCity.Text = _team.TeamCity;
            txtOldTeamState.Text = _team.TeamState;
            txtOldTeamCountry.Text = _team.TeamCountry;
            txtTeamName.Text = _team.TeamName;
            txtTeamCity.Text = _team.TeamCity;
            txtTeamState.Text = _team.TeamState;
            txtTeamCountry.Text = _team.TeamCountry;
        }

        private void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            if(txtTeamName.Text.Length <= 0 || txtTeamName.Text.Length > 50)
            {
                MessageBox.Show("Invalid Team Name.");
                txtTeamName.Focus();
                txtTeamName.SelectAll();
                return;
            }

            if (txtTeamCity.Text.Length <= 0 || txtTeamCity.Text.Length > 50)
            {
                MessageBox.Show("Invalid Team City.");
                txtTeamCity.Focus();
                txtTeamCity.SelectAll();
                return;
            }

            if (txtTeamState.Text.Length <= 0 || txtTeamState.Text.Length > 50)
            {
                MessageBox.Show("Invalid Team Name.");
                txtTeamState.Focus();
                txtTeamState.SelectAll();
                return;
            }

            if (txtTeamCountry.Text.Length <= 0 || txtTeamCountry.Text.Length > 50)
            {
                MessageBox.Show("Invalid Team Name.");
                txtTeamCountry.Focus();
                txtTeamCountry.SelectAll();
                return;
            }

            int TeamID = int.Parse(txtTeamID.Text);
            string oldTeamName = txtOldTeamName.Text;
            string oldTeamCity = txtOldTeamCity.Text;
            string oldTeamState = txtOldTeamState.Text;
            string oldTeamCountry = txtOldTeamCountry.Text;
            string newTeamName = txtTeamName.Text;
            string newTeamCity = txtTeamCity.Text;
            string newTeamState = txtTeamState.Text;
            string newTeamCountry = txtTeamCountry.Text;

            try
            {
                if(_teamManager.UpdateTeam(TeamID, oldTeamName, oldTeamCity, oldTeamState, oldTeamCountry,
                    newTeamName, newTeamCity, newTeamState, newTeamCountry))
                {
                    MessageBox.Show("Team details changed!");
                    this.DialogResult = true;
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show("Update Failed.", ex.Message);
            }
        }
    }
}
