using Microsoft.VisualBasic.Logging;
using System.Net.NetworkInformation;

using System.Security.Cryptography;

namespace SCS_client
{
    public partial class Form1 : Form
    {

        private RSA userRsa = null;

        private List<Recipe> allRecipes = new List<Recipe>();
        private List<int> heartedIds = new List<int>();
        public Form1()
        {
            InitializeComponent();
        }

        private void MoveIndicator(Control btn)
        {
            navPanel.Top = btn.Top;

        }

        private void AllRecipesBtn_Click(object sender, MouseEventArgs e)
        {
            MoveIndicator((Control)sender);
        }

        private void LikedRecipesBtn_Click(object sender, MouseEventArgs e)
        {
            MoveIndicator((Control)sender);
        }

        private void LoginBtn_Click(object sender, EventArgs e)
        {
            if (userRsa == null)
            {
                Log("User not authenticated.");
            }
            else
            {
                Log("Login initialized...");
            }


        }

        private void UpdateAuthStatus(bool isAuthenticated)
        {
            if (isAuthenticated)
            {
                LockIcon.Image = Properties.Resources.padlock_green;
            }
            else
            {
                LockIcon.Image = Properties.Resources.padlock_red; ;
            }
        }

        private void Log(String message)
        {
            LogBox.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}\n");
        }

        private void AuthenticationBtn_Click(object sender, EventArgs e)
        {
            Log("Starting Authentification.");

            userRsa = RSA.Create(4096);

            UpdateAuthStatus(true);

            Log("Authentification completed successfully.");

        }
    }
}
