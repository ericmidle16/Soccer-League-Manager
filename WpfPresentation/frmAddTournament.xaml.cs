using DataDomain;
using LogicLayer;
using System;
using System.Collections.Generic;
using System.IO;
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
    /// Interaction logic for frmAddTournament.xaml
    /// </summary>
    public partial class frmAddTournament : Window
    {
        private ITournamentManager _tournamentManager;
        public Tournament _tournament;
        public frmAddTournament(Tournament tournament)
        {
            _tournament = tournament;
            _tournamentManager = new TournamentManager();
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            txtAddTournamentName.Text = _tournament.TournamentName;
            txtAddTournamentDescription.Text = _tournament.Description;
        }

        private void btnAddTournamentSubmit_Click(object sender, RoutedEventArgs e)
        {
            if (txtAddTournamentName.Text.Length <= 0 || txtAddTournamentName.Text.Length > 50)
            {
                MessageBox.Show("Invalid Tournament Name.");
                txtAddTournamentName.Focus();
                txtAddTournamentName.SelectAll();
                return;
            }

            if (txtAddTournamentDescription.Text.Length <= 0 || txtAddTournamentDescription.Text.Length > 200)
            {
                MessageBox.Show("Invalid description.");
                txtAddTournamentDescription.Focus();
                txtAddTournamentDescription.SelectAll();
                return;
            }

            string tournamentName = txtAddTournamentName.Text;
            string description = txtAddTournamentDescription.Text;


            try
            {
                _tournamentManager.AddTournament(tournamentName, description);
                MessageBox.Show("Tournament was added!");
                this.DialogResult = true;

            }
            catch (Exception ex)
            {

                MessageBox.Show("Creation failed.", ex.Message);
            }
        }
    }
}
