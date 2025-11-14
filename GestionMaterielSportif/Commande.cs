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
using System.Data;

namespace GestionMaterielSportif
{
    public partial class Commande : Form
    {
        SqlConnection cnx;
        int selectedCommandeId = -1;
        public Commande()
        {
            cnx = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=G:\Projet c# L2\GestionMaterielSportif\GestionMaterielSportif\GestionSportif.mdf;Integrated Security=True");
            InitializeComponent();
        }

        private void Commande_Load(object sender, EventArgs e)
        {
            ChargerClientsCommande();
            ChargerProduitsCommande();
            ChargerCommandes();

        }

        private void ChargerClientsCommande()
        {
            try
            {
                DataTable dt = new DataTable();
                cnx.Open();

                string query = "SELECT CodeCli, NomCli + ' ' + PrnCli AS NomComplet FROM Client";
                SqlDataAdapter adapter = new SqlDataAdapter(query, cnx);
                adapter.Fill(dt);

                cnx.Close();

                cmbClient.DataSource = dt;
                cmbClient.DisplayMember = "NomComplet"; // ce que tu affiches
                cmbClient.ValueMember = "CodeCli"; // valeur réelle
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur chargement clients : " + ex.Message);
            }
        }

        private void ChargerProduitsCommande()
        {
            try
            {
                DataTable dt = new DataTable();
                cnx.Open();

                string query = "SELECT CodeProd, RefProd FROM Produit";
                SqlDataAdapter adapter = new SqlDataAdapter(query, cnx);
                adapter.Fill(dt);

                cnx.Close();

                cmbProduit.DataSource = dt;
                cmbProduit.DisplayMember = "RefProd";
                cmbProduit.ValueMember = "CodeProd";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur chargement produits : " + ex.Message);
            }
        }

        private void ChargerCommandes()
        {
            try
            {
                DataTable dt = new DataTable();
                cnx.Open();

                string query = "SELECT c.CodeCom, cl.NomCli + ' ' + cl.PrnCli AS Client, " +
                               "p.RefProd AS Produit, c.QteCom, c.DateCom " +
                               "FROM Commande c " +
                               "INNER JOIN Client cl ON c.CodeCli = cl.CodeCli " +
                               "INNER JOIN Produit p ON c.CodeProd = p.CodeProd";

                SqlDataAdapter adapter = new SqlDataAdapter(query, cnx);
                adapter.Fill(dt);

                cnx.Close();

                dataGridView1.DataSource = dt;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur chargement commandes : " + ex.Message);
            }
        }

        private void ajouter_Click(object sender, EventArgs e)
        {
            try
            {
                int qteCommande = int.Parse(txtQuantiteCom.Text);
                int codeProd = Convert.ToInt32(cmbProduit.SelectedValue);

                // Vérifier le stock disponible
                cnx.Open();
                string checkStock = "SELECT QteProd FROM Produit WHERE CodeProd=@prod";
                SqlCommand cmdCheck = new SqlCommand(checkStock, cnx);
                cmdCheck.Parameters.AddWithValue("@prod", codeProd);

                int stockDisponible = Convert.ToInt32(cmdCheck.ExecuteScalar());

                if (qteCommande > stockDisponible)
                {
                    MessageBox.Show("Stock insuffisant ❌. Stock disponible : " + stockDisponible);
                    cnx.Close();
                    return;
                }

                // Ajouter la commande
                string query = "INSERT INTO Commande (CodeCli, CodeProd, QteCom, DateCom) " +
                               "VALUES (@cli, @prod, @qte, @date)";

                SqlCommand cmd = new SqlCommand(query, cnx);
                cmd.Parameters.AddWithValue("@cli", cmbClient.SelectedValue);
                cmd.Parameters.AddWithValue("@prod", codeProd);
                cmd.Parameters.AddWithValue("@qte", qteCommande);
                cmd.Parameters.AddWithValue("@date", dateCommande.Value);
                cmd.ExecuteNonQuery();

                // Mettre à jour le stock
                string updateStock = "UPDATE Produit SET QteProd = QteProd - @qte WHERE CodeProd=@prod";
                SqlCommand cmdUpdate = new SqlCommand(updateStock, cnx);
                cmdUpdate.Parameters.AddWithValue("@qte", qteCommande);
                cmdUpdate.Parameters.AddWithValue("@prod", codeProd);
                cmdUpdate.ExecuteNonQuery();

                cnx.Close();

                MessageBox.Show("Commande ajoutée ✅ et stock mis a jour !");
                ChargerCommandes();
                ChargerProduitsCommande();

                selectedCommandeId = -1;
                txtQuantiteCom.Clear();



                if (Dashbord.Instance != null)
                {
                    Dashbord.Instance.AjouterActivite($"Commande ajoutée par client {cmbClient.Text}");
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur ajout commande : " + ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                selectedCommandeId = Convert.ToInt32(row.Cells["CodeCom"].Value);
                cmbClient.Text = row.Cells["Client"].Value.ToString();
                cmbProduit.Text = row.Cells["Produit"].Value.ToString();
                txtQuantiteCom.Text = row.Cells["QteCom"].Value.ToString();
                dateCommande.Value = Convert.ToDateTime(row.Cells["DateCom"].Value);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (selectedCommandeId == -1)
            {
                MessageBox.Show("Selectionnez une commande a modifier !");
                return;
            }

            try
            {
                int newQte = int.Parse(txtQuantiteCom.Text);
                int codeProd = Convert.ToInt32(cmbProduit.SelectedValue);

                cnx.Open();

                // Récupérer l'ancienne quantité
                string getOldQte = "SELECT QteCom FROM Commande WHERE CodeCom=@id";
                SqlCommand cmdOld = new SqlCommand(getOldQte, cnx);
                cmdOld.Parameters.AddWithValue("@id", selectedCommandeId);
                int oldQte = Convert.ToInt32(cmdOld.ExecuteScalar());

                // Récupérer stock actuel
                string checkStock = "SELECT QteProd FROM Produit WHERE CodeProd=@prod";
                SqlCommand cmdCheck = new SqlCommand(checkStock, cnx);
                cmdCheck.Parameters.AddWithValue("@prod", codeProd);
                int stockDisponible = Convert.ToInt32(cmdCheck.ExecuteScalar());

                // Ajuster en fonction de la différence
                int difference = newQte - oldQte;
                if (difference > stockDisponible)
                {
                    MessageBox.Show("Stock insuffisant ❌. Stock disponible : " + stockDisponible);
                    cnx.Close();
                    return;
                }

                // Modifier la commande
                string query = "UPDATE Commande SET CodeCli=@cli, CodeProd=@prod, QteCom=@qte, DateCom=@date " +
                               "WHERE CodeCom=@id";

                SqlCommand cmd = new SqlCommand(query, cnx);
                cmd.Parameters.AddWithValue("@cli", cmbClient.SelectedValue);
                cmd.Parameters.AddWithValue("@prod", codeProd);
                cmd.Parameters.AddWithValue("@qte", newQte);
                cmd.Parameters.AddWithValue("@date", dateCommande.Value);
                cmd.Parameters.AddWithValue("@id", selectedCommandeId);
                cmd.ExecuteNonQuery();

                // Mettre à jour le stock
                string updateStock = "UPDATE Produit SET QteProd = QteProd - @diff WHERE CodeProd=@prod";
                SqlCommand cmdUpdate = new SqlCommand(updateStock, cnx);
                cmdUpdate.Parameters.AddWithValue("@diff", difference);
                cmdUpdate.Parameters.AddWithValue("@prod", codeProd);
                cmdUpdate.ExecuteNonQuery();

                cnx.Close();

                MessageBox.Show("Commande modifiee ✅ et stock mis a jour !");
                ChargerCommandes();
                ChargerProduitsCommande();


                selectedCommandeId = -1;
                txtQuantiteCom.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur modification commande : " + ex.Message);
            }
        }

        private void Supprimer_Click(object sender, EventArgs e)
        {
            if (selectedCommandeId == -1)
            {
                MessageBox.Show("Sélectionnez une commande a supprimer !");
                return;
            }

            try
            {
                cnx.Open();

                // Récupérer la quantité et produit
                string getInfo = "SELECT CodeProd, QteCom FROM Commande WHERE CodeCom=@id";
                SqlCommand cmdInfo = new SqlCommand(getInfo, cnx);
                cmdInfo.Parameters.AddWithValue("@id", selectedCommandeId);
                SqlDataReader reader = cmdInfo.ExecuteReader();

                int codeProd = 0, qteCom = 0;
                if (reader.Read())
                {
                    codeProd = Convert.ToInt32(reader["CodeProd"]);
                    qteCom = Convert.ToInt32(reader["QteCom"]);
                }
                reader.Close();

                // Supprimer la commande
                string deleteQuery = "DELETE FROM Commande WHERE CodeCom=@id";
                SqlCommand cmdDel = new SqlCommand(deleteQuery, cnx);
                cmdDel.Parameters.AddWithValue("@id", selectedCommandeId);
                cmdDel.ExecuteNonQuery();

                // Réajouter la quantité au stock
                string updateStock = "UPDATE Produit SET QteProd = QteProd + @qte WHERE CodeProd=@prod";
                SqlCommand cmdUpdate = new SqlCommand(updateStock, cnx);
                cmdUpdate.Parameters.AddWithValue("@qte", qteCom);
                cmdUpdate.Parameters.AddWithValue("@prod", codeProd);
                cmdUpdate.ExecuteNonQuery();

                cnx.Close();

                MessageBox.Show("Commande supprimee ✅ et stock retabli !");
                ChargerCommandes();
                ChargerProduitsCommande();

                selectedCommandeId = -1;
                txtQuantiteCom.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur suppression commande : " + ex.Message);
            }
        }

        private void client_Click(object sender, EventArgs e)
        {
            new Form1().Show();
            this.Hide();
        }

        private void produit_Click(object sender, EventArgs e)
        {
            new Produit().Show();
            this.Hide();
        }

        private void com_Click(object sender, EventArgs e)
        {
            new Commande().Show();
            this.Hide();
        }

        private void Fournisseur_Click(object sender, EventArgs e)
        {
            new fournisseur().Show();
            this.Hide();
        }

        private void facture_Click(object sender, EventArgs e)
        {
            if (selectedCommandeId == -1)
            {
                MessageBox.Show("Veuillez selectionner une commande !");
                return;
            }

            try
            {
                cnx.Open();

                string query = "SELECT cl.NomCli, cl.PrnCli, p.RefProd, p.Prix, c.QteCom " +
                               "FROM Commande c " +
                               "INNER JOIN Client cl ON c.CodeCli = cl.CodeCli " +
                               "INNER JOIN Produit p ON c.CodeProd = p.CodeProd " +
                               "WHERE c.CodeCom = @id";

                SqlCommand cmd = new SqlCommand(query, cnx);
                cmd.Parameters.AddWithValue("@id", selectedCommandeId);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    string nom = reader["NomCli"].ToString();
                    string prenom = reader["PrnCli"].ToString();
                    string refProd = reader["RefProd"].ToString();
                    decimal prix = Convert.ToDecimal(reader["Prix"]);
                    int qte = Convert.ToInt32(reader["QteCom"]);
                    decimal total = prix * qte;

                    reader.Close();
                    cnx.Close();

                    // Génération PDF
                    SaveFileDialog saveFile = new SaveFileDialog();
                    saveFile.Filter = "PDF File|*.pdf";
                    saveFile.Title = "Enregistrer la facture";
                    saveFile.FileName = "Facture_" + selectedCommandeId + ".pdf";

                    if (saveFile.ShowDialog() == DialogResult.OK)
                    {
                        using (System.IO.FileStream fs = new System.IO.FileStream(saveFile.FileName, System.IO.FileMode.Create))
                        {
                            iTextSharp.text.Document doc = new iTextSharp.text.Document();
                            iTextSharp.text.pdf.PdfWriter.GetInstance(doc, fs);
                            doc.Open();

                            // Titre
                            doc.Add(new iTextSharp.text.Paragraph("FACTURE"));
                            doc.Add(new iTextSharp.text.Paragraph("===================================="));
                            doc.Add(new iTextSharp.text.Paragraph("Date : " + DateTime.Now.ToString("dd/MM/yyyy")));
                            doc.Add(new iTextSharp.text.Paragraph("\n"));

                            // Infos client
                            doc.Add(new iTextSharp.text.Paragraph("Client : " + nom + " " + prenom));
                            doc.Add(new iTextSharp.text.Paragraph("\n"));

                            // Détails commande
                            doc.Add(new iTextSharp.text.Paragraph("Produit : " + refProd));
                            doc.Add(new iTextSharp.text.Paragraph("Prix unitaire : " + prix + " Ar"));
                            doc.Add(new iTextSharp.text.Paragraph("Quantité : " + qte));
                            doc.Add(new iTextSharp.text.Paragraph("Total : " + total + " Ar"));

                            doc.Close();
                        }

                        MessageBox.Show("Facture generee avec succes ✅");
                    }
                }
                else
                {
                    MessageBox.Show("Impossible de trouver la commande !");
                    cnx.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur generation facture : " + ex.Message);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            new Dashbord().Show();
            this.Hide();

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtQuantiteCom_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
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
