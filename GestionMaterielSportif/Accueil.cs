using Microsoft.Data.SqlClient;
using GestionMaterielSportif;
using System;
using System.Data;
using System.Windows.Forms;


namespace GestionMaterielSportif
{
    public partial class Form1 : Form
    {
        SqlConnection cnx;
        int selectedClientId = -1;
        public Form1()
        {
            cnx = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=G:\Projet c# L2\GestionMaterielSportif\GestionMaterielSportif\GestionSportif.mdf;Integrated Security=True");
            InitializeComponent();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ChargerClients();

        }

        private void ChargerClients()
        {
            try
            {
                DataTable dt = new DataTable();
                cnx.Open();
                string query = "SELECT CodeCli, NomCli, PrnCli, Ville, TelCli, AdrsCli FROM Client";
                SqlDataAdapter adapter = new SqlDataAdapter(query, cnx);
                adapter.Fill(dt);
                cnx.Close();

                dataGridView1.DataSource = dt;

                // Personnaliser l’affichage
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView1.Columns["CodeCli"].HeaderText = "id";
                dataGridView1.Columns["NomCli"].HeaderText = "nom";
                dataGridView1.Columns["PrnCli"].HeaderText = "prenom";
                dataGridView1.Columns["Ville"].HeaderText = "villeCli";
                dataGridView1.Columns["TelCli"].HeaderText = "phone";
                dataGridView1.Columns["AdrsCli"].HeaderText = "adresse";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void ajouter_Click(object sender, EventArgs e)
        {
            try
            {
                cnx.Open();
                string query = "INSERT INTO Client (NomCli, PrnCli, Ville, TelCli, AdrsCli) " +
                               "VALUES (@nom, @prenom, @ville, @tel, @adresse)";
                SqlCommand cmd = new SqlCommand(query, cnx);
                cmd.Parameters.AddWithValue("@nom", nom.Text);
                cmd.Parameters.AddWithValue("@prenom", prenom.Text);
                cmd.Parameters.AddWithValue("@ville", villeCli.Text);
                cmd.Parameters.AddWithValue("@tel", phone.Text);
                cmd.Parameters.AddWithValue("@adresse", adresse.Text);

                cmd.ExecuteNonQuery();
                cnx.Close();

                MessageBox.Show(" Client ajoute avec succes");
                Dashbord dash = (Dashbord)Application.OpenForms["Dashbord"];
                if (dash != null)
                {
                    dash.AjouterActivite($"Nouveau client {nom.Text} {prenom.Text} ajouté");
                }


                ChargerClients();


                nom.Clear();
                prenom.Clear();
                villeCli.Clear();
                phone.Clear();
                adresse.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l’ajout : " + ex.Message);
            }

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                selectedClientId = Convert.ToInt32(row.Cells["CodeCli"].Value);

                nom.Text = row.Cells["NomCli"].Value.ToString();
                prenom.Text = row.Cells["PrnCli"].Value.ToString();
                villeCli.Text = row.Cells["Ville"].Value.ToString();
                phone.Text = row.Cells["TelCli"].Value.ToString();
                adresse.Text = row.Cells["AdrsCli"].Value.ToString();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (selectedClientId == -1)
            {
                MessageBox.Show(" Veuillez selectionner un client a modifier.");
                return;
            }

            try
            {
                cnx.Open();
                string query = "UPDATE Client SET NomCli=@nom, PrnCli=@prenom, Ville=@ville, TelCli=@tel, AdrsCli=@adresse WHERE CodeCli=@id";
                SqlCommand cmd = new SqlCommand(query, cnx);

                cmd.Parameters.AddWithValue("@nom", nom.Text);
                cmd.Parameters.AddWithValue("@prenom", prenom.Text);
                cmd.Parameters.AddWithValue("@ville", villeCli.Text);
                cmd.Parameters.AddWithValue("@tel", phone.Text);
                cmd.Parameters.AddWithValue("@adresse", adresse.Text);
                cmd.Parameters.AddWithValue("@id", selectedClientId);

                cmd.ExecuteNonQuery();
                cnx.Close();

                MessageBox.Show(" Client modifie avec succes");

                // Rafraîchir le tableau
                ChargerClients();

                // Réinitialiser la sélection
                selectedClientId = -1;
                nom.Clear();
                prenom.Clear();
                villeCli.Clear();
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
                MessageBox.Show(" Veuillez sélectionner un client a supprimer.");
                return;
            }

            // Optionnel : demander confirmation
            DialogResult result = MessageBox.Show(
                "Voulez-vous vraiment supprimer ce client ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    cnx.Open();
                    string query = "DELETE FROM Client WHERE CodeCli=@id";
                    SqlCommand cmd = new SqlCommand(query, cnx);
                    cmd.Parameters.AddWithValue("@id", selectedClientId);

                    cmd.ExecuteNonQuery();
                    cnx.Close();

                    MessageBox.Show(" Client supprime avec succes");


                    ChargerClients();


                    selectedClientId = -1;
                    nom.Clear();
                    prenom.Clear();
                    villeCli.Clear();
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

                    ChargerClients();
                    return;
                }

                DataTable dt = new DataTable();
                cnx.Open();

                string query = "SELECT CodeCli, NomCli, PrnCli, Ville, TelCli, AdrsCli FROM Client " +
                               "WHERE NomCli LIKE @recherche OR PrnCli LIKE @recherche";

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

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel4_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void Fournisseur_Click(object sender, EventArgs e)
        {
            new fournisseur().Show();
            this.Hide();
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

        private void prenom_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true;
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

        private void villeCli_KeyPress(object sender, KeyPressEventArgs e)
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
