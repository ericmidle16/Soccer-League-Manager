using DataDomain;
using LogicLayer;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WpfPresentation.Player_Forms;

namespace WpfPresentation
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        UserVM _accessToken = null;
        PlayerManager _playerManager = new PlayerManager();
        TeamManager _teamManager = new TeamManager();
        MatchManager _matchManager = new MatchManager();
        Team _team = new Team();
        ContractManager _contractManager = new ContractManager();
        TournamentManager _tournamentManager = new TournamentManager();
        Tournament _tournament = new Tournament();
        bool Active = true;
        int clock = 0;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            
            hideManagerTabs();
        }

        private void mnuExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void grdPlayer_Loaded(object sender, RoutedEventArgs e)
        {
            List<PlayerVM> players;
            try
            {
                players = _playerManager.GetAllPlayers(Active);
                grdPlayer.ItemsSource = players;
                grdPlayer.Columns[0].Header = "Last Name";
                grdPlayer.Columns[1].Header = "First Name";
                grdPlayer.Columns[2].Header = "Position";
                grdPlayer.Columns[3].Visibility = Visibility.Hidden;
                grdPlayer.Columns[4].Visibility = Visibility.Hidden;
                grdPlayer.Columns[5].Header = "Jersey Number";
                grdPlayer.Columns[6].Header = "Active";
            }
            catch (Exception ex)
            {

                string message = ex.InnerException == null ?
                    ex.Message : ex.Message + "\n\n" + ex.InnerException.Message;

                MessageBox.Show(message);
            }
        }

        private void grdManager_Loaded(object sender, RoutedEventArgs e)
        {
            List<PlayerVM> managers;
            try
            {
                managers = _playerManager.GetAllManagers(Active);
                grdManager.ItemsSource = managers;
                if (grdManager.Columns.Count > 0 )
                {
                    grdManager.Columns[0].Header = "Last Name";
                    grdManager.Columns[1].Header = "First Name";
                    grdManager.Columns[2].Header = "Position";
                    grdManager.Columns[3].Visibility = Visibility.Hidden;
                    grdManager.Columns[4].Visibility = Visibility.Hidden;
                    grdManager.Columns[5].Visibility = Visibility.Hidden;
                    grdManager.Columns[2].Header = "Active";
                }
                else
                {
                    grdManager.AutoGenerateColumns = true;
                }
                
            }
            catch (Exception ex)
            {

                string message = ex.InnerException == null ?
                    ex.Message : ex.Message + "\n\n" + ex.InnerException.Message;

                MessageBox.Show(message);
            }
        }

        private void grdTeam_Loaded(object sender, RoutedEventArgs e)
        {
            List<Team> teams;
            try
            {
                teams = _teamManager.GetAllTeams(Active);
                grdTeam.ItemsSource = teams;
                if (grdTeam.Columns.Count > 0)
                {
                    grdTeam.Columns[0].Visibility = Visibility.Hidden;
                    grdTeam.Columns[1].Header = "Name";
                    grdTeam.Columns[2].Header = "City";
                    grdTeam.Columns[3].Header = "State";
                    grdTeam.Columns[4].Header = "Country";
                    grdTeam.Columns[5].Visibility = Visibility.Hidden;
                }
                else
                {
                    grdTeam.AutoGenerateColumns = true;
                }

            }
            catch (Exception ex)
            {

                string message = ex.InnerException == null ?
                    ex.Message : ex.Message + "\n\n" + ex.InnerException.Message;

                MessageBox.Show(message);
            }
        }

        private void grdContract_Loaded(object sender, RoutedEventArgs e)
        {
            List<ContractVM> contracts;
            try
            {
                contracts = _contractManager.GetAllContracts(Active);
                grdContract.ItemsSource = contracts;
                if (grdContract.Columns.Count > 0)
                {
                    grdContract.Columns[0].Header = "Last Name";
                    grdContract.Columns[1].Header = "First Name";
                    grdContract.Columns[2].Visibility = Visibility.Hidden;
                    grdContract.Columns[3].Header = "Contract ID";
                    grdContract.Columns[4].Header = "Team Name";
                    grdContract.Columns[5].Header = "Salary";
                    grdContract.Columns[6].Header = "Start Date";
                    grdContract.Columns[7].Header = "Expiration Date";
                    grdContract.Columns[7].Header = "Active";
                }
                else
                {
                    grdContract.AutoGenerateColumns = true;
                }

            }
            catch (Exception ex)
            {

                string message = ex.InnerException == null ?
                    ex.Message : ex.Message + "\n\n" + ex.InnerException.Message;

                MessageBox.Show(message);
            }
        }

        private void grdTeam_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            
            if (grdTeam.SelectedItem is Team selectedItem)
            {
                var teamUpdateWindow = new frmUpdateTeam(selectedItem);
                teamUpdateWindow.ShowDialog();
            }
            grdTeam.Items.Refresh();
        }

        private void btnAddTeam_Click(object sender, RoutedEventArgs e)
        {
            var teamAddWindow = new frmAddTeam(_team);
            teamAddWindow.ShowDialog();

        }

        private void mnuDeletePlayer_Click(object sender, RoutedEventArgs e)
        {
            var selectedPlayer = grdPlayer.SelectedItem as Player;
            if (selectedPlayer == null)
            {
                MessageBox.Show("Please select a Manager to deactivate.");
                return;
            }

            MessageBoxResult result = MessageBox.Show($"Are you sure you want to deactivate?",
                "Delete Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var updatedPlayer = _playerManager.DeletePlayer(selectedPlayer.PlayerID);

                    MessageBox.Show("Player deactivated and update successful.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred deactivating the Player: {ex.Message}");
                }
            }
        }

        private void grdPlayer_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (grdPlayer.SelectedItem is Player selectedItem)
            {
                var playerUpdateWindow = new frmUpdatePlayer(selectedItem);
                playerUpdateWindow.ShowDialog();
            }
        }

        private void mnuDeleteTeam_Click(object sender, RoutedEventArgs e)
        {
            var selectedTeam = grdTeam.SelectedItem as Team;
            if (selectedTeam == null)
            {
                MessageBox.Show("Please select a Team to deactivate.");
                return;
            }

            MessageBoxResult result = MessageBox.Show($"Are you sure you want to deactivate?",
                "Delete Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var updatedTeam = _teamManager.DeleteTeam(selectedTeam.TeamID);

                    MessageBox.Show("Team deactivated and update successful.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred deactivating the Team: {ex.Message}");
                }
            }
        }

        private void grdMatch_Loaded(object sender, RoutedEventArgs e)
        {
            List<Match> matches;
            try
            {
                matches = _matchManager.GetAllMatches();
                grdMatch.ItemsSource = matches;
                if (grdMatch.Columns.Count > 0)
                {
                    grdMatch.Columns[0].Header = "Match ID";
                    grdMatch.Columns[1].Header = "Tournament";
                    grdMatch.Columns[2].Header = "TeamOne";
                    grdMatch.Columns[3].Header = "TeamTwo";
                    grdMatch.Columns[4].Header = "Location";
                    grdMatch.Columns[5].Header = "Match Date";
                    grdMatch.Columns[6].Header = "Score One";
                    grdMatch.Columns[7].Header = "Score Two";
                }
                else
                {
                    grdMatch.AutoGenerateColumns = true;
                }

            }
            catch (Exception ex)
            {

                string message = ex.InnerException == null ?
                    ex.Message : ex.Message + "\n\n" + ex.InnerException.Message;

                MessageBox.Show(message);
            }
        }

        

        private void mnuContractTeam_Click(object sender, RoutedEventArgs e)
        {
            var selectedContract = grdContract.SelectedItem as Contract;
            if (selectedContract == null)
            {
                MessageBox.Show("Please select a Contract to deactivate.");
                return;
            }

            MessageBoxResult result = MessageBox.Show($"Are you sure you want to deactivate?",
                "Delete Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var updatedContract = _contractManager.DeleteContract(selectedContract.ContractID);

                    MessageBox.Show("Team deactivated and update successful.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred deactivating the Team: {ex.Message}");
                }
            }
        }

        private void hideManagerTabs()
        {
            tabAdmin.Visibility = Visibility.Hidden;
            tabContracts.Visibility = Visibility.Hidden;
        }

        private void btnLoginLogout_Click(object sender, RoutedEventArgs e)
        {
            clock++;
            if(clock % 2 == 1)
            {
                tabAdmin.Visibility = Visibility.Visible;
                tabContracts.Visibility = Visibility.Visible;
                tabAdmin.IsSelected = true;
                lblGreeting.Visibility = Visibility.Hidden;
                btnLoginLogout.Content = "Log Out";
            } else
            {
                tabPlayers.Visibility = Visibility.Visible;
                tabManagers.Visibility = Visibility.Visible;
                tabMatches.Visibility = Visibility.Visible;
                tabMatches.IsSelected = true;
                lblGreeting.Visibility = Visibility.Visible;
                tabTeams.Visibility = Visibility.Visible;
                tabAdmin.Visibility = Visibility.Hidden;
                tabContracts.Visibility = Visibility.Hidden;
                btnLoginLogout.Content = "Log In";
            }
        }

        private void btnAddTournament_Click(object sender, RoutedEventArgs e)
        {
            var tournamentAddWindow = new frmAddTournament(_tournament);
            tournamentAddWindow.ShowDialog();
        }

        private void mnuDeleteManager_Click(object sender, RoutedEventArgs e)
        {
            var selectedManager = grdManager.SelectedItem as Player;
            if (selectedManager == null)
            {
                MessageBox.Show("Please select a Manager to deactivate.");
                return;
            }

            MessageBoxResult result = MessageBox.Show($"Are you sure you want to deactivate?",
                "Delete Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var updatedPlayer = _playerManager.DeletePlayer(selectedManager.PlayerID);

                    MessageBox.Show("Manager deactivated and update successful.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred deactivating the Manager: {ex.Message}");
                }
            }
        }
    }
}