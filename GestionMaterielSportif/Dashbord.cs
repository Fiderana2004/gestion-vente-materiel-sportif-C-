using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.Windows.Forms.DataVisualization.Charting;




namespace GestionMaterielSportif
{
    public partial class Dashbord : Form
    {
        SqlConnection cnx;

        public static Dashbord Instance { get; private set; }
        public Dashbord()
        {
            cnx = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=G:\Projet c# L2\GestionMaterielSportif\GestionMaterielSportif\GestionSportif.mdf;Integrated Security=True");
            InitializeComponent();
            Instance = this;
            this.Load += Dashbord_Load;


        }

        private void Dashbord_Load(object sender, EventArgs e)
        {
            ChargerStats();
            ChargerDernieresCommandes();
            ChargerAlertesStock();
            AjouterActivite("Dashboard chargé");



        }

        private void ChargerStats()
        {
            try
            {
                cnx.Open();

                // Nombre de clients
                SqlCommand cmd1 = new SqlCommand("SELECT COUNT(*) FROM Client", cnx);
                lblClients.Text = cmd1.ExecuteScalar().ToString();

                // Nombre de produits
                SqlCommand cmd2 = new SqlCommand("SELECT COUNT(*) FROM Produit", cnx);
                lblProduits.Text = cmd2.ExecuteScalar().ToString();

                // Nombre de commandes
                SqlCommand cmd3 = new SqlCommand("SELECT COUNT(*) FROM Commande", cnx);
                lblCommandes.Text = cmd3.ExecuteScalar().ToString();

                // Nombre de fournisseurs
                SqlCommand cmd4 = new SqlCommand("SELECT COUNT(*) FROM Fournisseur", cnx);
                lblFournisseurs.Text = cmd4.ExecuteScalar().ToString();

                cnx.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        private void lblFournisseurs_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {
            new Dashbord().Show();
            this.Hide();
        }

        private void client_Click(object sender, EventArgs e)
        {
            new Form1().Show();
            this.Hide();
        }

        private void Produit_Click(object sender, EventArgs e)
        {
            new Produit().Show();
            this.Hide();
        }

        private void Commande_Click(object sender, EventArgs e)
        {
            new Commande().Show();
            this.Hide();
        }

        private void Fournisseur_Click(object sender, EventArgs e)
        {
            new fournisseur().Show();
            this.Hide();
        }

        // ✅ 1. Dernières commandes
        private void ChargerDernieresCommandes()
        {
            try
            {
                DataTable dt = new DataTable();
                cnx.Open();
                string query = @"
                    SELECT TOP 5 C.CodeCom, Cl.NomCli, P.RefProd, C.QteCom, C.dateCom
                    FROM Commande C
                    INNER JOIN Client Cl ON C.CodeCli = Cl.CodeCli
                    INNER JOIN Produit P ON C.CodeProd = P.CodeProd
                    ORDER BY C.dateCom DESC";
                SqlDataAdapter da = new SqlDataAdapter(query, cnx);
                da.Fill(dt);
                cnx.Close();

                dataGridDernieresCommandes.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur (commandes): " + ex.Message);
                cnx.Close();
            }
        }

        // ✅ 2. Alertes stock faible
        private void ChargerAlertesStock()
        {
            try
            {
                listBoxAlertes.Items.Clear();
                cnx.Open();
                string query = "SELECT RefProd, QteProd FROM Produit WHERE QteProd < 5";
                SqlCommand cmd = new SqlCommand(query, cnx);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string produit = reader["RefProd"].ToString();
                    int qte = Convert.ToInt32(reader["QteProd"]);
                    listBoxAlertes.Items.Add($"⚠️ {produit} → stock restant : {qte}");
                }

                cnx.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur (stock): " + ex.Message);
                cnx.Close();
            }
        }

        // ✅ 3. Activité récente
        public void AjouterActivite(string message)
        {
            listBoxActivite.Items.Add($"{DateTime.Now:HH:mm:ss} - {message}");
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
    "Voulez-vous vraiment vous déconnecter ?",
    "Déconnexion",
    MessageBoxButtons.YesNo,
    MessageBoxIcon.Question
);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
