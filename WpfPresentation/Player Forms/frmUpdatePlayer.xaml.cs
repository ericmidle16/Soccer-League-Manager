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

namespace WpfPresentation.Player_Forms
{
    /// <summary>
    /// Interaction logic for frmUpdatePlayer.xaml
    /// </summary>
    public partial class frmUpdatePlayer : Window
    {
        private IPlayerManager _playerManager;
        public Player _player;
        public frmUpdatePlayer(Player player)
        {
            _player = player;
            _playerManager = new PlayerManager();

            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            txtPlayerID.Text = _player.PlayerID.ToString();
            txtOldPlayerNum.Text = _player.PlayerNum;
            txtNewPlayerNum.Text = _player.PlayerNum;
        }

        private void btnUpdatePlayerSubmit_Click(object sender, RoutedEventArgs e)
        {
            int jNum = 0;
            if (int.TryParse(txtNewPlayerNum.ToString(), out jNum)){
                MessageBox.Show("Invalid Jersey Number.");
                txtNewPlayerNum.Focus();
                txtNewPlayerNum.SelectAll();
                return;
            }

            int PlayerID = int.Parse(txtPlayerID.Text);
            string oldPlayerNum = txtOldPlayerNum.Text;
            string newPlayerNum = txtNewPlayerNum.Text;

            try
            {
                if (_playerManager.UpdatePlayerNumber(PlayerID, oldPlayerNum, newPlayerNum))
                {
                    MessageBox.Show("Player details changed!");
                    this.DialogResult = true;
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show("Updated failed.", ex.Message);
            }
        }
    }
}
