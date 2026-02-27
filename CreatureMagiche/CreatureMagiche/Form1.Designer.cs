namespace CreatureMagiche
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label       labelNome;
        private System.Windows.Forms.Label       labelRazza;
        private System.Windows.Forms.Label       labelMagia;
        private System.Windows.Forms.Label       labelLista;
        private System.Windows.Forms.TextBox     textBoxNome;
        private System.Windows.Forms.ComboBox    comboBoxRazza;
        private System.Windows.Forms.ComboBox    comboBoxMagia;
        private System.Windows.Forms.ListBox     listBoxCreature;
        private System.Windows.Forms.Button      btnEvoca;
        private System.Windows.Forms.Button      btnScaccia;
        private System.Windows.Forms.Button      btnMediaMagia;
        private System.Windows.Forms.Button      btnCreatureDeboli;
        private System.Windows.Forms.Button      btnFiltraRazza;
        private System.Windows.Forms.Button      btnCreaturaPotente;
        private System.Windows.Forms.GroupBox    groupBoxInput;
        private System.Windows.Forms.GroupBox    groupBoxAzioni;
        private System.Windows.Forms.GroupBox    groupBoxLista;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components         = new System.ComponentModel.Container();
            labelNome               = new System.Windows.Forms.Label();
            labelRazza              = new System.Windows.Forms.Label();
            labelMagia              = new System.Windows.Forms.Label();
            labelLista              = new System.Windows.Forms.Label();
            textBoxNome             = new System.Windows.Forms.TextBox();
            comboBoxRazza           = new System.Windows.Forms.ComboBox();
            comboBoxMagia           = new System.Windows.Forms.ComboBox();
            listBoxCreature         = new System.Windows.Forms.ListBox();
            btnEvoca                = new System.Windows.Forms.Button();
            btnScaccia              = new System.Windows.Forms.Button();
            btnMediaMagia           = new System.Windows.Forms.Button();
            btnCreatureDeboli       = new System.Windows.Forms.Button();
            btnFiltraRazza          = new System.Windows.Forms.Button();
            btnCreaturaPotente      = new System.Windows.Forms.Button();
            groupBoxInput           = new System.Windows.Forms.GroupBox();
            groupBoxAzioni          = new System.Windows.Forms.GroupBox();
            groupBoxLista           = new System.Windows.Forms.GroupBox();

            groupBoxInput.Text      = "Evoca Creatura";
            groupBoxInput.Location  = new System.Drawing.Point(12, 12);
            groupBoxInput.Size      = new System.Drawing.Size(310, 165);
            groupBoxInput.Font      = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);

            labelNome.Text          = "Nome:";
            labelNome.Location      = new System.Drawing.Point(12, 28);
            labelNome.AutoSize      = true;
            labelNome.Font          = new System.Drawing.Font("Segoe UI", 9f);

            textBoxNome.Location    = new System.Drawing.Point(12, 46);
            textBoxNome.Size        = new System.Drawing.Size(280, 23);
            textBoxNome.Font        = new System.Drawing.Font("Segoe UI", 9f);

            labelRazza.Text         = "Razza:";
            labelRazza.Location     = new System.Drawing.Point(12, 78);
            labelRazza.AutoSize     = true;
            labelRazza.Font         = new System.Drawing.Font("Segoe UI", 9f);

            comboBoxRazza.Location      = new System.Drawing.Point(12, 96);
            comboBoxRazza.Size          = new System.Drawing.Size(130, 23);
            comboBoxRazza.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxRazza.Font          = new System.Drawing.Font("Segoe UI", 9f);

            labelMagia.Text         = "Livello Magia:";
            labelMagia.Location     = new System.Drawing.Point(158, 78);
            labelMagia.AutoSize     = true;
            labelMagia.Font         = new System.Drawing.Font("Segoe UI", 9f);

            comboBoxMagia.Location      = new System.Drawing.Point(158, 96);
            comboBoxMagia.Size          = new System.Drawing.Size(134, 23);
            comboBoxMagia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxMagia.Font          = new System.Drawing.Font("Segoe UI", 9f);

            btnEvoca.Text           = "Evoca Creatura";
            btnEvoca.Location       = new System.Drawing.Point(12, 130);
            btnEvoca.Size           = new System.Drawing.Size(280, 28);
            btnEvoca.Font           = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            btnEvoca.BackColor      = System.Drawing.Color.FromArgb(70, 50, 140);
            btnEvoca.ForeColor      = System.Drawing.Color.White;
            btnEvoca.FlatStyle      = System.Windows.Forms.FlatStyle.Flat;
            btnEvoca.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(100, 80, 180);
            btnEvoca.Cursor         = System.Windows.Forms.Cursors.Hand;
            btnEvoca.Click         += new System.EventHandler(this.btnEvoca_Click);

            groupBoxInput.Controls.Add(labelNome);
            groupBoxInput.Controls.Add(textBoxNome);
            groupBoxInput.Controls.Add(labelRazza);
            groupBoxInput.Controls.Add(comboBoxRazza);
            groupBoxInput.Controls.Add(labelMagia);
            groupBoxInput.Controls.Add(comboBoxMagia);
            groupBoxInput.Controls.Add(btnEvoca);
            groupBoxAzioni.Text     = "Azioni";
            groupBoxAzioni.Location = new System.Drawing.Point(12, 188);
            groupBoxAzioni.Size     = new System.Drawing.Size(310, 200);
            groupBoxAzioni.Font     = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);

            // Scaccia
            btnScaccia.Text         = "Scaccia Creatura";
            btnScaccia.Location     = new System.Drawing.Point(12, 25);
            btnScaccia.Size         = new System.Drawing.Size(280, 30);
            btnScaccia.Font         = new System.Drawing.Font("Segoe UI", 9f);
            btnScaccia.BackColor    = System.Drawing.Color.FromArgb(140, 40, 60);
            btnScaccia.ForeColor    = System.Drawing.Color.White;
            btnScaccia.FlatStyle    = System.Windows.Forms.FlatStyle.Flat;
            btnScaccia.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(180, 60, 80);
            btnScaccia.Cursor       = System.Windows.Forms.Cursors.Hand;
            btnScaccia.Click       += new System.EventHandler(this.btnScaccia_Click);

            // Media Magia
            btnMediaMagia.Text      = "Media Livello Magia";
            btnMediaMagia.Location  = new System.Drawing.Point(12, 63);
            btnMediaMagia.Size      = new System.Drawing.Size(135, 30);
            btnMediaMagia.Font      = new System.Drawing.Font("Segoe UI", 9f);
            btnMediaMagia.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnMediaMagia.Cursor    = System.Windows.Forms.Cursors.Hand;
            btnMediaMagia.Click    += new System.EventHandler(this.btnMediaMagia_Click);

            // Creature Deboli
            btnCreatureDeboli.Text      = "Creature Deboli";
            btnCreatureDeboli.Location  = new System.Drawing.Point(157, 63);
            btnCreatureDeboli.Size      = new System.Drawing.Size(135, 30);
            btnCreatureDeboli.Font      = new System.Drawing.Font("Segoe UI", 9f);
            btnCreatureDeboli.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCreatureDeboli.Cursor    = System.Windows.Forms.Cursors.Hand;
            btnCreatureDeboli.Click    += new System.EventHandler(this.btnCreatureDeboli_Click);

            // Filtra Razza
            btnFiltraRazza.Text      = "Filtra per Razza";
            btnFiltraRazza.Location  = new System.Drawing.Point(12, 101);
            btnFiltraRazza.Size      = new System.Drawing.Size(135, 30);
            btnFiltraRazza.Font      = new System.Drawing.Font("Segoe UI", 9f);
            btnFiltraRazza.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnFiltraRazza.Cursor    = System.Windows.Forms.Cursors.Hand;
            btnFiltraRazza.Click    += new System.EventHandler(this.btnFiltraRazza_Click);

            // Creatura Potente
            btnCreaturaPotente.Text      = "Creatura più Potente";
            btnCreaturaPotente.Location  = new System.Drawing.Point(157, 101);
            btnCreaturaPotente.Size      = new System.Drawing.Size(135, 30);
            btnCreaturaPotente.Font      = new System.Drawing.Font("Segoe UI", 9f);
            btnCreaturaPotente.BackColor = System.Drawing.Color.FromArgb(180, 140, 20);
            btnCreaturaPotente.ForeColor = System.Drawing.Color.White;
            btnCreaturaPotente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCreaturaPotente.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(220, 180, 40);
            btnCreaturaPotente.Cursor    = System.Windows.Forms.Cursors.Hand;
            btnCreaturaPotente.Click    += new System.EventHandler(this.btnCreaturaPotente_Click);

            // Nota sotto i bottoni
            var labelNota = new System.Windows.Forms.Label();
            labelNota.Text      = "Filtra Razza usa la razza selezionata nel ComboBox in alto";
            labelNota.Location  = new System.Drawing.Point(12, 145);
            labelNota.Size      = new System.Drawing.Size(280, 32);
            labelNota.Font      = new System.Drawing.Font("Segoe UI", 7.5f, System.Drawing.FontStyle.Italic);
            labelNota.ForeColor = System.Drawing.Color.Gray;

            groupBoxAzioni.Controls.Add(btnScaccia);
            groupBoxAzioni.Controls.Add(btnMediaMagia);
            groupBoxAzioni.Controls.Add(btnCreatureDeboli);
            groupBoxAzioni.Controls.Add(btnFiltraRazza);
            groupBoxAzioni.Controls.Add(btnCreaturaPotente);
            groupBoxAzioni.Controls.Add(labelNota);

            groupBoxLista.Text     = "Creature Evocate";
            groupBoxLista.Location = new System.Drawing.Point(338, 12);
            groupBoxLista.Size     = new System.Drawing.Size(330, 376);
            groupBoxLista.Font     = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);

            listBoxCreature.Location    = new System.Drawing.Point(12, 22);
            listBoxCreature.Size        = new System.Drawing.Size(302, 340);
            listBoxCreature.Font        = new System.Drawing.Font("Segoe UI", 9f);
            listBoxCreature.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            listBoxCreature.ScrollAlwaysVisible = true;

            groupBoxLista.Controls.Add(listBoxCreature);

            this.Text            = "Evoca le Creature Magiche";
            this.ClientSize      = new System.Drawing.Size(682, 402);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Font            = new System.Drawing.Font("Segoe UI", 9f);
            this.BackColor       = System.Drawing.Color.FromArgb(245, 245, 250);

            this.Controls.Add(groupBoxInput);
            this.Controls.Add(groupBoxAzioni);
            this.Controls.Add(groupBoxLista);
        }
    }
}
