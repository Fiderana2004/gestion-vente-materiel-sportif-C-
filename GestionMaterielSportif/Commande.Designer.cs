namespace GestionMaterielSportif
{
    partial class Commande
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Commande));
            pictureBox8 = new PictureBox();
            label12 = new Label();
            panel4 = new Panel();
            pictureBox9 = new PictureBox();
            facture = new Button();
            dataGridView1 = new DataGridView();
            panel3 = new Panel();
            pictureBox10 = new PictureBox();
            dateCommande = new DateTimePicker();
            cmbProduit = new ComboBox();
            cmbClient = new ComboBox();
            Supprimer = new Button();
            button2 = new Button();
            ajouter = new Button();
            label11 = new Label();
            label10 = new Label();
            txtQuantiteCom = new TextBox();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            client = new Label();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            panel1 = new Panel();
            pictureBox7 = new PictureBox();
            com = new Label();
            Fournisseur = new Label();
            panel2 = new Panel();
            pictureBox6 = new PictureBox();
            label5 = new Label();
            pictureBox5 = new PictureBox();
            pictureBox4 = new PictureBox();
            produit = new Label();
            pictureBox3 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).BeginInit();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox10).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // pictureBox8
            // 
            pictureBox8.Image = (Image)resources.GetObject("pictureBox8.Image");
            pictureBox8.Location = new Point(602, 17);
            pictureBox8.Name = "pictureBox8";
            pictureBox8.Size = new Size(71, 79);
            pictureBox8.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox8.TabIndex = 27;
            pictureBox8.TabStop = false;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.BackColor = Color.Transparent;
            label12.Font = new Font("Century Gothic", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label12.ForeColor = SystemColors.ActiveCaptionText;
            label12.Location = new Point(44, 94);
            label12.Name = "label12";
            label12.Size = new Size(178, 21);
            label12.TabIndex = 23;
            label12.Text = "Liste des commandes";
            // 
            // panel4
            // 
            panel4.BackColor = Color.White;
            panel4.Controls.Add(pictureBox9);
            panel4.Controls.Add(facture);
            panel4.Controls.Add(pictureBox8);
            panel4.Controls.Add(dataGridView1);
            panel4.Controls.Add(label12);
            panel4.Location = new Point(544, 12);
            panel4.Name = "panel4";
            panel4.Size = new Size(711, 615);
            panel4.TabIndex = 5;
            // 
            // pictureBox9
            // 
            pictureBox9.Image = (Image)resources.GetObject("pictureBox9.Image");
            pictureBox9.Location = new Point(68, 468);
            pictureBox9.Name = "pictureBox9";
            pictureBox9.Size = new Size(45, 79);
            pictureBox9.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox9.TabIndex = 28;
            pictureBox9.TabStop = false;
            // 
            // facture
            // 
            facture.BackColor = Color.FromArgb(0, 192, 192);
            facture.Font = new Font("Century Schoolbook", 9.75F, FontStyle.Bold | FontStyle.Italic);
            facture.ForeColor = Color.White;
            facture.Location = new Point(558, 468);
            facture.Name = "facture";
            facture.Size = new Size(115, 38);
            facture.TabIndex = 26;
            facture.Text = "Facture";
            facture.UseVisualStyleBackColor = false;
            facture.Click += facture_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(44, 140);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(651, 283);
            dataGridView1.TabIndex = 24;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(pictureBox10);
            panel3.Controls.Add(dateCommande);
            panel3.Controls.Add(cmbProduit);
            panel3.Controls.Add(cmbClient);
            panel3.Controls.Add(Supprimer);
            panel3.Controls.Add(button2);
            panel3.Controls.Add(ajouter);
            panel3.Controls.Add(label11);
            panel3.Controls.Add(label10);
            panel3.Controls.Add(txtQuantiteCom);
            panel3.Controls.Add(label9);
            panel3.Controls.Add(label8);
            panel3.Controls.Add(label7);
            panel3.Controls.Add(label6);
            panel3.Location = new Point(212, 12);
            panel3.Name = "panel3";
            panel3.Size = new Size(326, 618);
            panel3.TabIndex = 4;
            panel3.Paint += panel3_Paint;
            // 
            // pictureBox10
            // 
            pictureBox10.Image = (Image)resources.GetObject("pictureBox10.Image");
            pictureBox10.Location = new Point(253, 210);
            pictureBox10.Name = "pictureBox10";
            pictureBox10.Size = new Size(60, 50);
            pictureBox10.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox10.TabIndex = 29;
            pictureBox10.TabStop = false;
            // 
            // dateCommande
            // 
            dateCommande.Location = new Point(20, 368);
            dateCommande.Name = "dateCommande";
            dateCommande.Size = new Size(286, 23);
            dateCommande.TabIndex = 25;
            // 
            // cmbProduit
            // 
            cmbProduit.FormattingEnabled = true;
            cmbProduit.Location = new Point(20, 178);
            cmbProduit.Name = "cmbProduit";
            cmbProduit.Size = new Size(266, 23);
            cmbProduit.TabIndex = 24;
            // 
            // cmbClient
            // 
            cmbClient.FormattingEnabled = true;
            cmbClient.Location = new Point(20, 96);
            cmbClient.Name = "cmbClient";
            cmbClient.Size = new Size(266, 23);
            cmbClient.TabIndex = 23;
            // 
            // Supprimer
            // 
            Supprimer.BackColor = Color.FromArgb(0, 192, 192);
            Supprimer.Font = new Font("Century Schoolbook", 9.75F, FontStyle.Bold | FontStyle.Italic);
            Supprimer.ForeColor = Color.White;
            Supprimer.Location = new Point(32, 541);
            Supprimer.Name = "Supprimer";
            Supprimer.Size = new Size(254, 38);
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
            button2.Location = new Point(171, 495);
            button2.Name = "button2";
            button2.Size = new Size(115, 38);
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
            ajouter.Location = new Point(32, 495);
            ajouter.Name = "ajouter";
            ajouter.Size = new Size(121, 38);
            ajouter.TabIndex = 20;
            ajouter.Text = "Ajouter";
            ajouter.UseVisualStyleBackColor = false;
            ajouter.Click += ajouter_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = Color.Transparent;
            label11.Font = new Font("Century Gothic", 9.75F, FontStyle.Bold);
            label11.ForeColor = SystemColors.ActiveCaptionText;
            label11.Location = new Point(23, 401);
            label11.Name = "label11";
            label11.Size = new Size(0, 16);
            label11.TabIndex = 18;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.Transparent;
            label10.Font = new Font("Century Gothic", 9.75F, FontStyle.Bold);
            label10.ForeColor = SystemColors.ActiveCaptionText;
            label10.Location = new Point(23, 341);
            label10.Name = "label10";
            label10.Size = new Size(45, 16);
            label10.TabIndex = 16;
            label10.Text = "Date :";
            // 
            // txtQuantiteCom
            // 
            txtQuantiteCom.Font = new Font("Century Gothic", 14.25F, FontStyle.Bold | FontStyle.Italic);
            txtQuantiteCom.Location = new Point(23, 266);
            txtQuantiteCom.Multiline = true;
            txtQuantiteCom.Name = "txtQuantiteCom";
            txtQuantiteCom.Size = new Size(263, 29);
            txtQuantiteCom.TabIndex = 15;
            txtQuantiteCom.KeyPress += txtQuantiteCom_KeyPress;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.Transparent;
            label9.Font = new Font("Century Gothic", 9.75F, FontStyle.Bold);
            label9.ForeColor = SystemColors.ActiveCaptionText;
            label9.Location = new Point(23, 240);
            label9.Name = "label9";
            label9.Size = new Size(75, 16);
            label9.TabIndex = 14;
            label9.Text = " Quantité :";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.Font = new Font("Century Gothic", 9.75F, FontStyle.Bold);
            label8.ForeColor = SystemColors.ActiveCaptionText;
            label8.Location = new Point(20, 159);
            label8.Name = "label8";
            label8.Size = new Size(60, 16);
            label8.TabIndex = 12;
            label8.Text = "Produit :";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Century Gothic", 9.75F, FontStyle.Bold);
            label7.ForeColor = SystemColors.ActiveCaptionText;
            label7.Location = new Point(20, 67);
            label7.Name = "label7";
            label7.Size = new Size(53, 16);
            label7.TabIndex = 10;
            label7.Text = "Client :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Century Gothic", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ActiveCaptionText;
            label6.Location = new Point(20, 17);
            label6.Name = "label6";
            label6.Size = new Size(104, 21);
            label6.TabIndex = 9;
            label6.Text = "Commande";
            // 
            // client
            // 
            client.AutoSize = true;
            client.Font = new Font("Century Gothic", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            client.ForeColor = SystemColors.ControlLightLight;
            client.Location = new Point(72, 217);
            client.Name = "client";
            client.Size = new Size(55, 21);
            client.TabIndex = 3;
            client.Text = "Client";
            client.Click += client_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(22, 139);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(40, 38);
            pictureBox2.TabIndex = 2;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(40, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(100, 79);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(72, 145);
            label1.Name = "label1";
            label1.Size = new Size(86, 21);
            label1.TabIndex = 1;
            label1.Text = "Dashbord";
            label1.Click += label1_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(0, 192, 192);
            panel1.Controls.Add(pictureBox7);
            panel1.Controls.Add(com);
            panel1.Controls.Add(Fournisseur);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(pictureBox5);
            panel1.Controls.Add(pictureBox4);
            panel1.Controls.Add(produit);
            panel1.Controls.Add(pictureBox3);
            panel1.Controls.Add(client);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(200, 639);
            panel1.TabIndex = 3;
            // 
            // pictureBox7
            // 
            pictureBox7.Image = (Image)resources.GetObject("pictureBox7.Image");
            pictureBox7.Location = new Point(26, 337);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(40, 40);
            pictureBox7.TabIndex = 27;
            pictureBox7.TabStop = false;
            // 
            // com
            // 
            com.AutoSize = true;
            com.Font = new Font("Century Gothic", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            com.ForeColor = SystemColors.ControlLightLight;
            com.Location = new Point(72, 346);
            com.Name = "com";
            com.Size = new Size(104, 21);
            com.TabIndex = 26;
            com.Text = "Commande";
            com.Click += com_Click;
            // 
            // Fournisseur
            // 
            Fournisseur.AutoSize = true;
            Fournisseur.Font = new Font("Century Gothic", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            Fournisseur.ForeColor = Color.White;
            Fournisseur.Location = new Point(79, 407);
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
            panel2.Location = new Point(0, 590);
            panel2.Name = "panel2";
            panel2.Size = new Size(200, 49);
            panel2.TabIndex = 1;
            // 
            // pictureBox6
            // 
            pictureBox6.Image = (Image)resources.GetObject("pictureBox6.Image");
            pictureBox6.Location = new Point(12, 12);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(38, 34);
            pictureBox6.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox6.TabIndex = 26;
            pictureBox6.TabStop = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Century Gothic", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Teal;
            label5.Location = new Point(53, 18);
            label5.Name = "label5";
            label5.Size = new Size(133, 21);
            label5.TabIndex = 9;
            label5.Text = "Se deconnecter";
            label5.Click += label5_Click;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(26, 208);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(40, 40);
            pictureBox5.TabIndex = 8;
            pictureBox5.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(26, 277);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(40, 40);
            pictureBox4.TabIndex = 6;
            pictureBox4.TabStop = false;
            // 
            // produit
            // 
            produit.AutoSize = true;
            produit.Font = new Font("Century Gothic", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            produit.ForeColor = SystemColors.ControlLightLight;
            produit.Location = new Point(72, 286);
            produit.Name = "produit";
            produit.Size = new Size(64, 21);
            produit.TabIndex = 5;
            produit.Text = "Produit";
            produit.Click += produit_Click;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(26, 401);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(47, 34);
            pictureBox3.TabIndex = 4;
            pictureBox3.TabStop = false;
            // 
            // Commande
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1261, 639);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel1);
            Name = "Commande";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Commande";
            Load += Commande_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox8).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox10).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox8;
        private Label label12;
        private Panel panel4;
        private DataGridView dataGridView1;
        private Panel panel3;
        private Button Supprimer;
        private Button button2;
        private Button ajouter;
        private Label label11;
        private Label label10;
        private TextBox txtQuantiteCom;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label client;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
        private Label label1;
        private Panel panel1;
        private PictureBox pictureBox7;
        private Label com;
        private Label Fournisseur;
        private Panel panel2;
        private PictureBox pictureBox6;
        private Label label5;
        private PictureBox pictureBox5;
        private PictureBox pictureBox4;
        private Label produit;
        private PictureBox pictureBox3;
        private DateTimePicker dateCommande;
        private ComboBox cmbProduit;
        private ComboBox cmbClient;
        private Button facture;
        private PictureBox pictureBox9;
        private PictureBox pictureBox10;
    }
}