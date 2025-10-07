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
    /// Interaction logic for frmAddTeam.xaml
    /// </summary>
    public partial class frmAddTeam : Window
    {
        private ITeamManager _teamManager;
        public Team _team;
        public frmAddTeam(Team team)
        {
            _team = team;
            _teamManager = new TeamManager();
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            txtAddTeamName.Text = _team.TeamName;
            txtAddTeamCity.Text = _team.TeamCity;
            txtAddTeamState.Text = _team.TeamState;
            txtAddTeamCountry.Text = _team.TeamCountry;
        }

        private void btnAddTeamSubmit_Click(object sender, RoutedEventArgs e)
        {
            if (txtAddTeamName.Text.Length <= 0 || txtAddTeamName.Text.Length > 50)
            {
                MessageBox.Show("Invalid Team Name.");
                txtAddTeamName.Focus();
                txtAddTeamName.SelectAll();
                return;
            }

            if (txtAddTeamCity.Text.Length <= 0 || txtAddTeamCity.Text.Length > 50)
            {
                MessageBox.Show("Invalid Team City.");
                txtAddTeamCity.Focus();
                txtAddTeamCity.SelectAll();
                return;
            }

            if (txtAddTeamState.Text.Length <= 0 || txtAddTeamState.Text.Length > 50)
            {
                MessageBox.Show("Invalid Team Name.");
                txtAddTeamState.Focus();
                txtAddTeamState.SelectAll();
                return;
            }

            if (txtAddTeamCountry.Text.Length <= 0 || txtAddTeamCountry.Text.Length > 50)
            {
                MessageBox.Show("Invalid Team Name.");
                txtAddTeamCountry.Focus();
                txtAddTeamCountry.SelectAll();
                return;
            }

            string TeamName = txtAddTeamName.Text;
            string TeamCity = txtAddTeamCity.Text;
            string TeamState = txtAddTeamState.Text;
            string TeamCountry = txtAddTeamCountry.Text;


            try
            {
               _teamManager.AddTeam(TeamName, TeamCity, TeamState, TeamCountry);
                MessageBox.Show("Team was added!");
                this.DialogResult = true;

            }
            catch (Exception ex)
            {

                MessageBox.Show(" In form", ex.Message);
            }
        }
    }
}
