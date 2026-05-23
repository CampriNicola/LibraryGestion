using System;
using System.Windows;
using BlaisePascal.LibraryGestor.Domain;

namespace BlaisePascal.LibraryGestor.WPF
{
    public partial class MainWindow : Window
    {
        // Istanza globale della biblioteca
        private Library _library;

        public MainWindow()
        {
            InitializeComponent();
            // Inizializziamo la biblioteca con dati casuali richiesti dalla traccia
            _library = new Library("Biblioteca Blaise Pascal", "Via dell'Informatica 42", TimeOnly.MinValue, TimeOnly.MaxValue);
        }

        // Evento di aggiunta libro
        private void BtnAggiungi_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string title = TxtTitolo.Text.Trim();
                string author = TxtAutore.Text.Trim();
                string editor = TxtEditore.Text.Trim();
                int year = int.Parse(TxtAnno.Text.Trim());
                int pages = int.Parse(TxtPagine.Text.Trim());

                if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(author))
                {
                    MessageBox.Show("Titolo e Autore sono obbligatori!", "Attenzione", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Creazione e inserimento del libro
                Book newBook = new Book(author, title, year, editor, pages);
                _library.AddBook(author, title, year, editor, pages);

                // Aggiorna l'interfaccia grafico
                AggiornaContatoreTotale();
                SvuotaCampiInput();

                // Mostra un feedback immediato nella lista
                LstRisultati.Items.Clear();
                LstRisultati.Items.Add($"[AGGIUNTO CON SUCCESSO] {newBook}");
                LstRisultati.Items.Add($"Tempo stimato di lettura: {newBook.GetReadingHours()}");
            }
            catch (FormatException)
            {
                MessageBox.Show("Verifica i campi numerici! 'Anno' e 'Pagine' devono essere numeri interi.", "Errore Input", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Cerca per Titolo (Singolo libro)
        private void BtnCercaTitolo_Click(object sender, RoutedEventArgs e)
        {
            string query = TxtQuery.Text.Trim();
            LstRisultati.Items.Clear();

            if (string.IsNullOrEmpty(query)) return;

            Book book = _library.FindBookFromTitle(query);
            if (book != null)
            {
                LstRisultati.Items.Add(book.ToString());
                LstRisultati.Items.Add($"Tempo di lettura: {book.GetReadingHours()}");
            }
            else
            {
                LstRisultati.Items.Add("Nessun libro trovato con questo titolo.");
            }
        }

        // Cerca per Autore (Lista di libri)
        private void BtnCercaAutore_Click(object sender, RoutedEventArgs e)
        {
            string query = TxtQuery.Text.Trim();
            LstRisultati.Items.Clear();

            if (string.IsNullOrEmpty(query)) return;

            var results = _library.GetAllAuthorBooks(query);
            if (results.Count > 0)
            {
                foreach (var libro in results)
                {
                    LstRisultati.Items.Add($"{libro} (Lettura: {libro.GetReadingHours()})");
                }
            }
            else
            {
                LstRisultati.Items.Add($"Nessun libro trovato per l'autore: {query}");
            }
        }

        private void AggiornaContatoreTotale()
        {
            LblTotale.Text = $"Libri totali in biblioteca: {_library.GetBooksNumber()}";
        }

        private void SvuotaCampiInput()
        {
            TxtTitolo.Clear();
            TxtAutore.Clear();
            TxtEditore.Clear();
            TxtAnno.Clear();
            TxtPagine.Clear();
        }
    }
}