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

namespace GestionMaterielSportif
{
    public partial class fournisseur : Form
    {
        SqlConnection cnx;
        int selectedClientId = -1;
        public fournisseur()
        {
            cnx = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=G:\Projet c# L2\GestionMaterielSportif\GestionMaterielSportif\GestionSportif.mdf;Integrated Security=True");
            InitializeComponent();
        }

        private void fournisseur_Load(object sender, EventArgs e)
        {
            ChargerFournisseurs();
        }

        private void ChargerFournisseurs()
        {
            try
            {
                DataTable dt = new DataTable();
                cnx.Open();
                string query = "SELECT CodeFrns, NomFrns, TelFrns, AdrsFrns FROM Fournisseur";
                SqlDataAdapter adapter = new SqlDataAdapter(query, cnx);
                adapter.Fill(dt);
                cnx.Close();

                dataGridView1.DataSource = dt;

                // Personnaliser l’affichage
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView1.Columns["CodeFrns"].HeaderText = "Code";
                dataGridView1.Columns["NomFrns"].HeaderText = "Nom";
                dataGridView1.Columns["TelFrns"].HeaderText = "Téléphone";
                dataGridView1.Columns["AdrsFrns"].HeaderText = "Adresse";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        private void ajouter_Click(object sender, EventArgs e)
        {
            try
            {
                cnx.Open();
                string query = "INSERT INTO Fournisseur (NomFrns,TelFrns, AdrsFrns) " +
                               "VALUES (@nom, @tel, @adresse)";
                SqlCommand cmd = new SqlCommand(query, cnx);
                cmd.Parameters.AddWithValue("@nom", nom.Text);
                cmd.Parameters.AddWithValue("@tel", phone.Text);
                cmd.Parameters.AddWithValue("@adresse", adresse.Text);

                cmd.ExecuteNonQuery();
                cnx.Close();

                MessageBox.Show(" Fournisseur ajoute avec succes");


                ChargerFournisseurs();


                nom.Clear();
                phone.Clear();
                adresse.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l’ajout : " + ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                selectedClientId = Convert.ToInt32(row.Cells["CodeFrns"].Value);

                nom.Text = row.Cells["NomFrns"].Value.ToString();
                phone.Text = row.Cells["TelFrns"].Value.ToString();
                adresse.Text = row.Cells["AdrsFrns"].Value.ToString();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (selectedClientId == -1)
            {
                MessageBox.Show(" Veuillez selectionner un fournisseur a modifier.");
                return;
            }

            try
            {
                cnx.Open();
                string query = "UPDATE Fournisseur SET NomFrns=@nom, TelFrns=@tel, AdrsFrns=@adresse WHERE CodeFrns=@id";
                SqlCommand cmd = new SqlCommand(query, cnx);

                cmd.Parameters.AddWithValue("@nom", nom.Text);
                cmd.Parameters.AddWithValue("@tel", phone.Text);
                cmd.Parameters.AddWithValue("@adresse", adresse.Text);
                cmd.Parameters.AddWithValue("@id", selectedClientId);

                cmd.ExecuteNonQuery();
                cnx.Close();

                MessageBox.Show(" Fournisseur modifie avec succes");

                // Rafraîchir le tableau
                ChargerFournisseurs();

                // Réinitialiser la sélection
                selectedClientId = -1;
                nom.Clear();
                phone.Clear();
                adresse.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la modification : " + ex.Message);
            }
        }

        private void Supprimer_Click(object sender, EventArgs e)
        {
            if (selectedClientId == -1)
            {
                MessageBox.Show(" Veuillez sélectionner un fournisseur a supprimer.");
                return;
            }

            // Optionnel : demander confirmation
            DialogResult result = MessageBox.Show(
                "Voulez-vous vraiment supprimer ce Fournisseur ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    cnx.Open();
                    string query = "DELETE FROM Fournisseur WHERE CodeFrns=@id";
                    SqlCommand cmd = new SqlCommand(query, cnx);
                    cmd.Parameters.AddWithValue("@id", selectedClientId);

                    cmd.ExecuteNonQuery();
                    cnx.Close();

                    MessageBox.Show(" Fournisseur supprime avec succes");


                    ChargerFournisseurs();


                    selectedClientId = -1;
                    nom.Clear();
                    phone.Clear();
                    adresse.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors de la suppression : " + ex.Message);
                }
            }
        }

        private void recherche_Click(object sender, EventArgs e)
        {
            try
            {
                string recherche = txtRecherche.Text.Trim();

                if (string.IsNullOrEmpty(recherche))
                {

                    ChargerFournisseurs();
                    return;
                }

                DataTable dt = new DataTable();
                cnx.Open();

                string query = "SELECT CodeFrns, NomFrns, TelFrns, AdrsFrns FROM Fournisseur " +
                               "WHERE NomFrns LIKE @recherche OR AdrsFrns LIKE @recherche";

                SqlCommand cmd = new SqlCommand(query, cnx);
                cmd.Parameters.AddWithValue("@recherche", "%" + recherche + "%");

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(dt);

                cnx.Close();

                dataGridView1.DataSource = dt;


                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la recherche : " + ex.Message);
            }
        }

        private void txtRecherche_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                recherche.PerformClick();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            new fournisseur().Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            new Form1().Show();
            this.Hide();
        }

        private void produit_Click(object sender, EventArgs e)
        {
            new Produit().Show();
            this.Hide();
        }

        private void commande_Click(object sender, EventArgs e)
        {
            new Commande().Show();
            this.Hide();
        }

        private void label13_Click(object sender, EventArgs e)
        {
            new Dashbord().Show();
            this.Hide();

        }

        private void nom_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }

        private void phone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void phone_TextChanged(object sender, EventArgs e)
        {
            if (phone.Text.Length > 0 && !phone.Text.StartsWith("0"))
            {
                MessageBox.Show("Le numéro doit commencer par 0.");
                phone.Clear();
            }

            if (phone.Text.Length > 10)
            {
                MessageBox.Show("Le numéro doit contenir exactement 10 chiffres.");
                phone.Text = phone.Text.Substring(0, 10);
                phone.SelectionStart = phone.Text.Length; // curseur à la fin
            }
        }

        private void adresse_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) &&
                !char.IsLetterOrDigit(e.KeyChar) &&
                e.KeyChar != ' ' && e.KeyChar != ',' &&
                 e.KeyChar != '.' && e.KeyChar != '-')
            {
                e.Handled = true;
            }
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
