using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace CreatureMagiche
{
	public enum Razza { Drago, Elfo, Troll, Fata }

	public struct Creatura
	{
		public string Nome;
		public Razza Razza;
		public int LivelloMagia;

		public Creatura(string nome, Razza razza, int livelloMagia)
		{
			Nome = nome;
			Razza = razza;
			LivelloMagia = livelloMagia;
		}

		// Fa visualizzare la creatura in modo ordinato nella lista.
		public override string ToString()
			=> $"{Nome} [{Razza}] – Magia: {LivelloMagia}";
	}

	public partial class Form1 : Form
	{
		// Contiene tutte le creature evocate durante il programma.
		private List<Creatura> listaCreature = new List<Creatura>();

		// Viene eseguito all’avvio del programma per preparare tutto.
		public Form1()
		{
			InitializeComponent();
			PopolaComboBox();
		}

		// Riempie le caselle di selezione con i valori disponibili.
		private void PopolaComboBox()
		{
			comboBoxRazza.DataSource = Enum.GetValues(typeof(Razza));

			for (int i = 1; i <= 10; i++)
				comboBoxMagia.Items.Add(i);

			comboBoxMagia.SelectedIndex = 0;
		}

		// Aggiorna la lista grafica mostrando le creature presenti.
		private void AggiornaListBox(IEnumerable<Creatura> sorgente = null)
		{
			listBoxCreature.Items.Clear();

			foreach (var c in sorgente ?? listaCreature)
				listBoxCreature.Items.Add(c);
		}

		// Aggiunge una nuova creatura alla lista.
		private void btnEvoca_Click(object sender, EventArgs e)
		{
			string nome = textBoxNome.Text.Trim();

			// Controlla che il nome non sia vuoto.
			if (string.IsNullOrEmpty(nome))
			{
				MessageBox.Show("Inserisci il nome della creatura!", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			// Verifica che sia stata scelta una razza.
			if (comboBoxRazza.SelectedItem == null)
			{
				MessageBox.Show("Seleziona una razza!", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			// Controlla che sia stato selezionato un livello di magia.
			if (comboBoxMagia.SelectedItem == null)
			{
				MessageBox.Show("Seleziona un livello magia!", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			listaCreature.Add(new Creatura(
				nome,
				(Razza)comboBoxRazza.SelectedItem,
				(int)comboBoxMagia.SelectedItem));

			AggiornaListBox();
			textBoxNome.Clear();
			textBoxNome.Focus();
		}

		// Rimuove la creatura selezionata dall’elenco.
		private void btnScaccia_Click(object sender, EventArgs e)
		{
			if (listBoxCreature.SelectedIndex < 0)
			{
				MessageBox.Show("Seleziona una creatura da scacciare!", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			listaCreature.Remove((Creatura)listBoxCreature.SelectedItem);
			AggiornaListBox();
		}

		// Calcola la media dei livelli di magia delle creature.
		private void btnMediaMagia_Click(object sender, EventArgs e)
		{
			if (listaCreature.Count == 0)
			{
				MessageBox.Show("Nessuna creatura evocata!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}

			double media = listaCreature.Average(c => c.LivelloMagia);

			MessageBox.Show($"Media livello magia: {media:F2}", "Media Magia", MessageBoxButtons.OK, MessageBoxIcon.Information);
		}

		// Conta quante creature hanno livello di magia minore di 5.
		private void btnCreatureDeboli_Click(object sender, EventArgs e)
		{
			int deboli = listaCreature.Count(c => c.LivelloMagia < 5);

			MessageBox.Show($"Creature con magia < 5: {deboli}", "Creature Deboli", MessageBoxButtons.OK, MessageBoxIcon.Information);
		}

		// Mostra solo le creature della razza selezionata.
		private void btnFiltraRazza_Click(object sender, EventArgs e)
		{
			if (comboBoxRazza.SelectedItem == null)
			{
				MessageBox.Show("Seleziona una razza!", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			Razza r = (Razza)comboBoxRazza.SelectedItem;

			var filtrate = listaCreature.Where(c => c.Razza == r).ToList();

			if (filtrate.Count == 0)
				MessageBox.Show($"Nessuna creatura di razza {r}.", "Filtra Razza", MessageBoxButtons.OK, MessageBoxIcon.Information);
			else
				AggiornaListBox(filtrate);
		}

		// Trova e mostra la creatura con il livello di magia più alto.
		private void btnCreaturaPotente_Click(object sender, EventArgs e)
		{
			if (listaCreature.Count == 0)
			{
				MessageBox.Show("Nessuna creatura evocata!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}

			Creatura potente = listaCreature
				.OrderByDescending(c => c.LivelloMagia)
				.First();

			MessageBox.Show($"La creatura più potente è:\n{potente}", "Creatura più Potente", MessageBoxButtons.OK, MessageBoxIcon.Information);
		}
	}
}