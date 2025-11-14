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
    public partial class Produit : Form
    {
        SqlConnection cnx;
        int selectedProduitId = -1;
        public Produit()
        {
            cnx = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=G:\Projet c# L2\GestionMaterielSportif\GestionMaterielSportif\GestionSportif.mdf;Integrated Security=True");
            InitializeComponent();
        }

        private void Produit_Load(object sender, EventArgs e)
        {
            ChargerProduits();
            ChargerFournisseurs();

        }
        private void ChargerProduits()
        {
            try
            {
                DataTable dt = new DataTable();
                cnx.Open();
                string query = "SELECT CodeProd, RefProd, QteProd, Prix, CodeFrns FROM Produit";
                SqlDataAdapter adapter = new SqlDataAdapter(query, cnx);
                adapter.Fill(dt);
                cnx.Close();

                dataGridView1.DataSource = dt;

                // Personnaliser l’affichage
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView1.Columns["CodeProd"].HeaderText = "id";
                dataGridView1.Columns["QteProd"].HeaderText = "Quantité";
                dataGridView1.Columns["Prix"].HeaderText = "Prix";
                dataGridView1.Columns["CodeFrns"].HeaderText = "Fournisseur";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        private void ChargerFournisseurs()
        {
            try
            {
                DataTable dt = new DataTable();
                cnx.Open();

                string query = "SELECT CodeFrns, NomFrns FROM Fournisseur";
                SqlDataAdapter adapter = new SqlDataAdapter(query, cnx);
                adapter.Fill(dt);

                cnx.Close();

                cmbFournisseur.DataSource = dt;
                cmbFournisseur.DisplayMember = "NomFrns"; // 
                cmbFournisseur.ValueMember = "CodeFrns";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des fournisseurs : " + ex.Message);
            }
        }

        private void ajouter_Click(object sender, EventArgs e)
        {
            try
            {
                cnx.Open();

                string query = "INSERT INTO Produit (RefProd, QteProd, Prix, CodeFrns) " +
                               "VALUES (@ref, @qte, @prix, @frns)";

                SqlCommand cmd = new SqlCommand(query, cnx);
                cmd.Parameters.AddWithValue("@ref", txtReference.Text);
                cmd.Parameters.AddWithValue("@qte", int.Parse(txtQuantite.Text));
                cmd.Parameters.AddWithValue("@prix", int.Parse(txtPrix.Text));
                cmd.Parameters.AddWithValue("@frns", cmbFournisseur.SelectedValue);

                cmd.ExecuteNonQuery();
                cnx.Close();

                MessageBox.Show("Produit ajoute avec succes ");

                Dashbord dash = (Dashbord)Application.OpenForms["Dashbord"];
                if (dash != null)
                {
                    dash.AjouterActivite($"Produit {txtReference.Text} ajouté en stock");
                }

                ChargerProduits(); // Recharger la liste

                selectedProduitId = -1;
                txtReference.Clear();
                txtQuantite.Clear();
                txtPrix.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'ajout du produit : " + ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                selectedProduitId = Convert.ToInt32(row.Cells["CodeProd"].Value);
                txtReference.Text = row.Cells["RefProd"].Value.ToString();
                txtQuantite.Text = row.Cells["QteProd"].Value.ToString();
                txtPrix.Text = row.Cells["Prix"].Value.ToString();
                cmbFournisseur.Text = row.Cells["CodeFrns"].Value.ToString();
            }
        }

        private void modifier_Click(object sender, EventArgs e)
        {
            if (selectedProduitId == -1)
            {
                MessageBox.Show("Veuillez sélectionner un produit à modifier !");
                return;
            }

            try
            {
                cnx.Open();

                string query = "UPDATE Produit SET RefProd=@ref, QteProd=@qte, Prix=@prix, CodeFrns=@frns " +
                               "WHERE CodeProd=@id";

                SqlCommand cmd = new SqlCommand(query, cnx);
                cmd.Parameters.AddWithValue("@ref", txtReference.Text);
                cmd.Parameters.AddWithValue("@qte", int.Parse(txtQuantite.Text));
                cmd.Parameters.AddWithValue("@prix", int.Parse(txtPrix.Text));
                cmd.Parameters.AddWithValue("@frns", cmbFournisseur.SelectedValue);
                cmd.Parameters.AddWithValue("@id", selectedProduitId);

                cmd.ExecuteNonQuery();
                cnx.Close();

                MessageBox.Show("Produit modifié avec succès ✅");
                ChargerProduits();

                selectedProduitId = -1;
                txtReference.Clear();
                txtQuantite.Clear();
                txtPrix.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la modification : " + ex.Message);
            }
        }

        private void Supprimer_Click(object sender, EventArgs e)
        {
            if (selectedProduitId == -1)
            {
                MessageBox.Show("Veuillez selectionner un produit a supprimer !");
                return;
            }

            try
            {
                cnx.Open();

                string query = "DELETE FROM Produit WHERE CodeProd=@id";
                SqlCommand cmd = new SqlCommand(query, cnx);
                cmd.Parameters.AddWithValue("@id", selectedProduitId);

                cmd.ExecuteNonQuery();
                cnx.Close();

                MessageBox.Show("Produit supprime avec succes ✅");
                ChargerProduits();

                selectedProduitId = -1;
                txtReference.Clear();
                txtQuantite.Clear();
                txtPrix.Clear();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la suppression : " + ex.Message);
            }
        }

        private void txtRecherche_TextChanged(object sender, EventArgs e)
        {

        }

        private void recherche_Click(object sender, EventArgs e)
        {
            try
            {
                string recherche = txtRecherche.Text.Trim();

                if (string.IsNullOrEmpty(recherche))
                {

                    ChargerProduits();
                    return;
                }

                DataTable dt = new DataTable();
                cnx.Open();

                string query = "SELECT CodeProd, RefProd, QteProd, Prix, CodeFrns FROM Produit " +
                               "WHERE RefProd LIKE @recherche ";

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

        private void label2_Click(object sender, EventArgs e)
        {
            new Form1().Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            new Produit().Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            new Commande().Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            new fournisseur().Show();
            this.Hide();
        }

        private void label13_Click(object sender, EventArgs e)
        {
            new Dashbord().Show();
            this.Hide();

        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {

        }

        private void txtReference_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }

        private void txtQuantite_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtPrix_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.' && e.KeyChar != ',')
            {
                e.Handled = true;
            }

            // Empêcher deux virgules/points
            if ((e.KeyChar == '.' || e.KeyChar == ',') && ((sender as TextBox).Text.Contains(".") || (sender as TextBox).Text.Contains(",")))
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
