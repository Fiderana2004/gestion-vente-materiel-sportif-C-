namespace GestionMaterielSportif
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            panel1 = new Panel();
            pictureBox7 = new PictureBox();
            Commande = new Label();
            Fournisseur = new Label();
            panel2 = new Panel();
            pictureBox6 = new PictureBox();
            label5 = new Label();
            pictureBox5 = new PictureBox();
            pictureBox4 = new PictureBox();
            Produit = new Label();
            pictureBox3 = new PictureBox();
            client = new Label();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            panel3 = new Panel();
            Supprimer = new Button();
            button2 = new Button();
            ajouter = new Button();
            phone = new TextBox();
            label11 = new Label();
            villeCli = new TextBox();
            label10 = new Label();
            adresse = new TextBox();
            label9 = new Label();
            prenom = new TextBox();
            label8 = new Label();
            nom = new TextBox();
            label7 = new Label();
            label6 = new Label();
            panel4 = new Panel();
            pictureBox9 = new PictureBox();
            pictureBox8 = new PictureBox();
            recherche = new Button();
            txtRecherche = new TextBox();
            dataGridView1 = new DataGridView();
            label12 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(0, 192, 192);
            panel1.Controls.Add(pictureBox7);
            panel1.Controls.Add(Commande);
            panel1.Controls.Add(Fournisseur);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(pictureBox5);
            panel1.Controls.Add(pictureBox4);
            panel1.Controls.Add(Produit);
            panel1.Controls.Add(pictureBox3);
            panel1.Controls.Add(client);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(2);
            panel1.Name = "panel1";
            panel1.Size = new Size(190, 639);
            panel1.TabIndex = 0;
            // 
            // pictureBox7
            // 
            pictureBox7.Image = (Image)resources.GetObject("pictureBox7.Image");
            pictureBox7.Location = new Point(21, 273);
            pictureBox7.Margin = new Padding(2);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(32, 32);
            pictureBox7.TabIndex = 27;
            pictureBox7.TabStop = false;
            // 
            // Commande
            // 
            Commande.AutoSize = true;
            Commande.Font = new Font("Century Gothic", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            Commande.ForeColor = SystemColors.ControlLightLight;
            Commande.Location = new Point(58, 280);
            Commande.Margin = new Padding(2, 0, 2, 0);
            Commande.Name = "Commande";
            Commande.Size = new Size(104, 21);
            Commande.TabIndex = 26;
            Commande.Text = "Commande";
            Commande.Click += label4_Click;
            // 
            // Fournisseur
            // 
            Fournisseur.AutoSize = true;
            Fournisseur.Font = new Font("Century Gothic", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            Fournisseur.ForeColor = Color.White;
            Fournisseur.Location = new Point(63, 329);
            Fournisseur.Margin = new Padding(2, 0, 2, 0);
            Fournisseur.Name = "Fournisseur";
            Fournisseur.Size = new Size(96, 21);
            Fournisseur.TabIndex = 25;
            Fournisseur.Text = "Fournisseur";
            Fournisseur.Click += Fournisseur_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(192, 255, 255);
            panel2.Controls.Add(pictureBox6);
            panel2.Controls.Add(label5);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 599);
            panel2.Margin = new Padding(2);
            panel2.Name = "panel2";
            panel2.Size = new Size(190, 40);
            panel2.TabIndex = 1;
            // 
            // pictureBox6
            // 
            pictureBox6.Image = (Image)resources.GetObject("pictureBox6.Image");
            pictureBox6.Location = new Point(10, 10);
            pictureBox6.Margin = new Padding(2);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(30, 28);
            pictureBox6.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox6.TabIndex = 26;
            pictureBox6.TabStop = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Century Gothic", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Teal;
            label5.Location = new Point(42, 15);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(133, 21);
            label5.TabIndex = 9;
            label5.Text = "Se deconnecter";
            label5.Click += label5_Click;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(21, 168);
            pictureBox5.Margin = new Padding(2);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(32, 32);
            pictureBox5.TabIndex = 8;
            pictureBox5.TabStop = false;
            pictureBox5.Click += pictureBox5_Click;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(21, 224);
            pictureBox4.Margin = new Padding(2);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(32, 32);
            pictureBox4.TabIndex = 6;
            pictureBox4.TabStop = false;
            // 
            // Produit
            // 
            Produit.AutoSize = true;
            Produit.Font = new Font("Century Gothic", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            Produit.ForeColor = SystemColors.ControlLightLight;
            Produit.Location = new Point(58, 232);
            Produit.Margin = new Padding(2, 0, 2, 0);
            Produit.Name = "Produit";
            Produit.Size = new Size(64, 21);
            Produit.TabIndex = 5;
            Produit.Text = "Produit";
            Produit.Click += label3_Click;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(21, 325);
            pictureBox3.Margin = new Padding(2);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(38, 28);
            pictureBox3.TabIndex = 4;
            pictureBox3.TabStop = false;
            // 
            // client
            // 
            client.AutoSize = true;
            client.Font = new Font("Century Gothic", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            client.ForeColor = SystemColors.ControlLightLight;
            client.Location = new Point(58, 176);
            client.Margin = new Padding(2, 0, 2, 0);
            client.Name = "client";
            client.Size = new Size(55, 21);
            client.TabIndex = 3;
            client.Text = "Client";
            client.Click += label2_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(18, 113);
            pictureBox2.Margin = new Padding(2);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(32, 31);
            pictureBox2.TabIndex = 2;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(32, 10);
            pictureBox1.Margin = new Padding(2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(80, 64);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(58, 117);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(86, 21);
            label1.TabIndex = 1;
            label1.Text = "Dashbord";
            label1.Click += label1_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(Supprimer);
            panel3.Controls.Add(button2);
            panel3.Controls.Add(ajouter);
            panel3.Controls.Add(phone);
            panel3.Controls.Add(label11);
            panel3.Controls.Add(villeCli);
            panel3.Controls.Add(label10);
            panel3.Controls.Add(adresse);
            panel3.Controls.Add(label9);
            panel3.Controls.Add(prenom);
            panel3.Controls.Add(label8);
            panel3.Controls.Add(nom);
            panel3.Controls.Add(label7);
            panel3.Controls.Add(label6);
            panel3.Location = new Point(194, 10);
            panel3.Margin = new Padding(2);
            panel3.Name = "panel3";
            panel3.Size = new Size(314, 625);
            panel3.TabIndex = 1;
            // 
            // Supprimer
            // 
            Supprimer.BackColor = Color.FromArgb(0, 192, 192);
            Supprimer.Font = new Font("Century Schoolbook", 9.75F, FontStyle.Bold | FontStyle.Italic);
            Supprimer.ForeColor = Color.White;
            Supprimer.Location = new Point(26, 438);
            Supprimer.Margin = new Padding(2);
            Supprimer.Name = "Supprimer";
            Supprimer.Size = new Size(203, 31);
            Supprimer.TabIndex = 22;
            Supprimer.Text = "Supprimer";
            Supprimer.UseVisualStyleBackColor = false;
            Supprimer.Click += Supprimer_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(0, 192, 192);
            button2.Font = new Font("Century Schoolbook", 9.75F, FontStyle.Bold | FontStyle.Italic);
            button2.ForeColor = Color.White;
            button2.Location = new Point(137, 401);
            button2.Margin = new Padding(2);
            button2.Name = "button2";
            button2.Size = new Size(92, 31);
            button2.TabIndex = 21;
            button2.Text = "Modifier";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // ajouter
            // 
            ajouter.BackColor = Color.FromArgb(0, 192, 192);
            ajouter.Font = new Font("Century Schoolbook", 9.75F, FontStyle.Bold | FontStyle.Italic);
            ajouter.ForeColor = Color.White;
            ajouter.Location = new Point(26, 401);
            ajouter.Margin = new Padding(2);
            ajouter.Name = "ajouter";
            ajouter.Size = new Size(97, 31);
            ajouter.TabIndex = 20;
            ajouter.Text = "Ajouter";
            ajouter.UseVisualStyleBackColor = false;
            ajouter.Click += ajouter_Click;
            // 
            // phone
            // 
            phone.Font = new Font("Century Gothic", 14.25F, FontStyle.Bold | FontStyle.Italic);
            phone.Location = new Point(18, 346);
            phone.Margin = new Padding(2);
            phone.Multiline = true;
            phone.Name = "phone";
            phone.Size = new Size(227, 28);
            phone.TabIndex = 19;
            phone.TextChanged += phone_TextChanged;
            phone.KeyPress += phone_KeyPress;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = Color.Transparent;
            label11.Font = new Font("Century Gothic", 9.75F, FontStyle.Bold);
            label11.ForeColor = SystemColors.ActiveCaptionText;
            label11.Location = new Point(18, 325);
            label11.Margin = new Padding(2, 0, 2, 0);
            label11.Name = "label11";
            label11.Size = new Size(86, 16);
            label11.TabIndex = 18;
            label11.Text = "Téléphone  :";
            // 
            // villeCli
            // 
            villeCli.Font = new Font("Century Gothic", 14.25F, FontStyle.Bold | FontStyle.Italic);
            villeCli.Location = new Point(18, 280);
            villeCli.Margin = new Padding(2);
            villeCli.Multiline = true;
            villeCli.Name = "villeCli";
            villeCli.Size = new Size(227, 28);
            villeCli.TabIndex = 17;
            villeCli.KeyPress += villeCli_KeyPress;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.Transparent;
            label10.Font = new Font("Century Gothic", 9.75F, FontStyle.Bold);
            label10.ForeColor = SystemColors.ActiveCaptionText;
            label10.Location = new Point(18, 259);
            label10.Margin = new Padding(2, 0, 2, 0);
            label10.Name = "label10";
            label10.Size = new Size(44, 16);
            label10.TabIndex = 16;
            label10.Text = "Ville :";
            // 
            // adresse
            // 
            adresse.Font = new Font("Century Gothic", 14.25F, FontStyle.Bold | FontStyle.Italic);
            adresse.Location = new Point(18, 215);
            adresse.Margin = new Padding(2);
            adresse.Multiline = true;
            adresse.Name = "adresse";
            adresse.Size = new Size(227, 28);
            adresse.TabIndex = 15;
            adresse.KeyPress += adresse_KeyPress;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.Transparent;
            label9.Font = new Font("Century Gothic", 9.75F, FontStyle.Bold);
            label9.ForeColor = SystemColors.ActiveCaptionText;
            label9.Location = new Point(18, 194);
            label9.Margin = new Padding(2, 0, 2, 0);
            label9.Name = "label9";
            label9.Size = new Size(67, 16);
            label9.TabIndex = 14;
            label9.Text = "Adresse :";
            // 
            // prenom
            // 
            prenom.Font = new Font("Century Gothic", 14.25F, FontStyle.Bold | FontStyle.Italic);
            prenom.Location = new Point(16, 150);
            prenom.Margin = new Padding(2);
            prenom.Multiline = true;
            prenom.Name = "prenom";
            prenom.Size = new Size(230, 28);
            prenom.TabIndex = 13;
            prenom.KeyPress += prenom_KeyPress;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.Font = new Font("Century Gothic", 9.75F, FontStyle.Bold);
            label8.ForeColor = SystemColors.ActiveCaptionText;
            label8.Location = new Point(16, 129);
            label8.Margin = new Padding(2, 0, 2, 0);
            label8.Name = "label8";
            label8.Size = new Size(63, 16);
            label8.TabIndex = 12;
            label8.Text = "Prenom :";
            // 
            // nom
            // 
            nom.Font = new Font("Century Gothic", 14.25F, FontStyle.Bold | FontStyle.Italic);
            nom.Location = new Point(16, 75);
            nom.Margin = new Padding(2);
            nom.Multiline = true;
            nom.Name = "nom";
            nom.Size = new Size(230, 28);
            nom.TabIndex = 11;
            nom.TextChanged += textBox1_TextChanged;
            nom.KeyPress += nom_KeyPress;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Century Gothic", 9.75F, FontStyle.Bold);
            label7.ForeColor = SystemColors.ActiveCaptionText;
            label7.Location = new Point(16, 54);
            label7.Margin = new Padding(2, 0, 2, 0);
            label7.Name = "label7";
            label7.Size = new Size(45, 16);
            label7.TabIndex = 10;
            label7.Text = "Nom :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Century Gothic", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ActiveCaptionText;
            label6.Location = new Point(16, 14);
            label6.Margin = new Padding(2, 0, 2, 0);
            label6.Name = "label6";
            label6.Size = new Size(88, 21);
            label6.TabIndex = 9;
            label6.Text = "Les clients";
            // 
            // panel4
            // 
            panel4.BackColor = Color.White;
            panel4.Controls.Add(pictureBox9);
            panel4.Controls.Add(pictureBox8);
            panel4.Controls.Add(recherche);
            panel4.Controls.Add(txtRecherche);
            panel4.Controls.Add(dataGridView1);
            panel4.Controls.Add(label12);
            panel4.Location = new Point(512, 10);
            panel4.Margin = new Padding(2);
            panel4.Name = "panel4";
            panel4.Size = new Size(738, 625);
            panel4.TabIndex = 2;
            panel4.Paint += panel4_Paint_1;
            // 
            // pictureBox9
            // 
            pictureBox9.Image = (Image)resources.GetObject("pictureBox9.Image");
            pictureBox9.Location = new Point(71, 519);
            pictureBox9.Margin = new Padding(2);
            pictureBox9.Name = "pictureBox9";
            pictureBox9.Size = new Size(142, 64);
            pictureBox9.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox9.TabIndex = 28;
            pictureBox9.TabStop = false;
            // 
            // pictureBox8
            // 
            pictureBox8.Image = (Image)resources.GetObject("pictureBox8.Image");
            pictureBox8.Location = new Point(658, 14);
            pictureBox8.Margin = new Padding(2);
            pictureBox8.Name = "pictureBox8";
            pictureBox8.Size = new Size(142, 64);
            pictureBox8.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox8.TabIndex = 27;
            pictureBox8.TabStop = false;
            // 
            // recherche
            // 
            recherche.BackColor = Color.FromArgb(0, 192, 192);
            recherche.Font = new Font("Century Schoolbook", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            recherche.ForeColor = Color.White;
            recherche.Location = new Point(123, 96);
            recherche.Margin = new Padding(2);
            recherche.Name = "recherche";
            recherche.Size = new Size(98, 23);
            recherche.TabIndex = 26;
            recherche.Text = "Recherche";
            recherche.UseVisualStyleBackColor = false;
            recherche.Click += recherche_Click;
            // 
            // txtRecherche
            // 
            txtRecherche.Location = new Point(230, 96);
            txtRecherche.Margin = new Padding(2);
            txtRecherche.Multiline = true;
            txtRecherche.Name = "txtRecherche";
            txtRecherche.Size = new Size(177, 24);
            txtRecherche.TabIndex = 25;
            txtRecherche.KeyDown += txtRecherche_KeyDown;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(43, 124);
            dataGridView1.Margin = new Padding(2);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(521, 229);
            dataGridView1.TabIndex = 24;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.BackColor = Color.Transparent;
            label12.Font = new Font("Century Gothic", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label12.ForeColor = SystemColors.ActiveCaptionText;
            label12.Location = new Point(126, 76);
            label12.Margin = new Padding(2, 0, 2, 0);
            label12.Name = "label12";
            label12.Size = new Size(129, 21);
            label12.TabIndex = 23;
            label12.Text = "Liste des clients";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1261, 639);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel1);
            Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Accueil";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private PictureBox pictureBox1;
        private PictureBox pictureBox4;
        private Label Produit;
        private PictureBox pictureBox3;
        private Label client;
        private PictureBox pictureBox2;
        private PictureBox pictureBox5;
        private Panel panel2;
        private Label label5;
        private Panel panel3;
        private Label label7;
        private Label label6;
        private TextBox villeCli;
        private TextBox adresse;
        private Label label9;
        private TextBox prenom;
        private Label label8;
        private TextBox nom;
        private TextBox phone;
        private Label label11;
        private Button Supprimer;
        private Button button2;
        private Button ajouter;
        private Panel panel4;
        private Label label12;
        private Label Fournisseur;
        private DataGridView dataGridView1;
        private Button recherche;
        private TextBox txtRecherche;
        private Label label10;
        private PictureBox pictureBox6;
        private PictureBox pictureBox8;
        private PictureBox pictureBox7;
        private Label Commande;
        private PictureBox pictureBox9;
    }
}
