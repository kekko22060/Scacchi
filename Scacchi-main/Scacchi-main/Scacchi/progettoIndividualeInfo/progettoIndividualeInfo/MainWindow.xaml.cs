using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace progettoIndividualeInfo
{
    public enum TipoPezzo { Nessuno, Pedone, Torre, Cavallo, Alfiere, Regina, Re }
    public enum ColorePezzo { Nessuno, Bianco, Nero }

    public class Pezzo
    {
        public TipoPezzo Tipo { get; set; }
        public ColorePezzo Colore { get; set; }

        public Pezzo(TipoPezzo tipo, ColorePezzo colore)
        {
            Tipo = tipo;
            Colore = colore;
        }

        // Usiamo i simboli pieni (neri in Unicode) e li coloriamo tramite Foreground
        // In questo modo i pezzi bianchi risultano bianco pieno e non trasparenti
        public string Simbolo
        {
            get
            {
                switch (Tipo)
                {
                    case TipoPezzo.Re: return "♚";
                    case TipoPezzo.Regina: return "♛";
                    case TipoPezzo.Torre: return "♜";
                    case TipoPezzo.Alfiere: return "♝";
                    case TipoPezzo.Cavallo: return "♞";
                    case TipoPezzo.Pedone: return "♟";
                    default: return "";
                }
            }
        }
    }

    public partial class MainWindow : Window
    {
        private Button[,] caselle = new Button[8, 8];
        private Pezzo[,] scacchiera = new Pezzo[8, 8];

        private int rigaSelezionata = -1;
        private int colSelezionata = -1;
        private ColorePezzo turnoCorrente = ColorePezzo.Bianco;
        private bool partitaFinita = false;

        // Colori scacchiera
        private readonly Brush coloreCasellaChiara = new SolidColorBrush(Color.FromRgb(238, 238, 210));
        private readonly Brush coloreCasellaScura = new SolidColorBrush(Color.FromRgb(118, 150, 86));
        private readonly Brush coloreSelezione = new SolidColorBrush(Color.FromRgb(186, 202, 68));
        private readonly Brush coloreMossaValida = new SolidColorBrush(Color.FromRgb(246, 246, 105));

        public MainWindow()
        {
            InitializeComponent();
            CreaGrigliaGrafica();
            InizializzaPartita();
        }

        private void CreaGrigliaGrafica()
        {
            ChessBoardGrid.Children.Clear();
            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    Button btn = new Button
                    {
                        FontSize = 36,
                        FontWeight = FontWeights.Bold,
                        BorderThickness = new Thickness(0),
                        Tag = new Point(r, c),
                        Cursor = System.Windows.Input.Cursors.Hand
                    };
                    btn.Click += Casella_Click;
                    caselle[r, c] = btn;
                    ChessBoardGrid.Children.Add(btn);
                }
            }
        }

        private void InizializzaPartita()
        {
            scacchiera = new Pezzo[8, 8];
            WhiteCapturedPanel.Children.Clear();
            BlackCapturedPanel.Children.Clear();
            rigaSelezionata = -1;
            colSelezionata = -1;
            turnoCorrente = ColorePezzo.Bianco;
            partitaFinita = false;
            TurnIndicator.Text = "Turno: BIANCO";

            // Posiziona Pezzi Neri (Righe 0 e 1)
            PosizionaRigaPrincipale(0, ColorePezzo.Nero);
            for (int c = 0; c < 8; c++) scacchiera[1, c] = new Pezzo(TipoPezzo.Pedone, ColorePezzo.Nero);

            // Posiziona Pezzi Bianchi (Righe 6 e 7)
            for (int c = 0; c < 8; c++) scacchiera[6, c] = new Pezzo(TipoPezzo.Pedone, ColorePezzo.Bianco);
            PosizionaRigaPrincipale(7, ColorePezzo.Bianco);

            AggiornaGraficaScacchiera();
        }

        private void PosizionaRigaPrincipale(int riga, ColorePezzo colore)
        {
            scacchiera[riga, 0] = new Pezzo(TipoPezzo.Torre, colore);
            scacchiera[riga, 1] = new Pezzo(TipoPezzo.Cavallo, colore);
            scacchiera[riga, 2] = new Pezzo(TipoPezzo.Alfiere, colore);
            scacchiera[riga, 3] = new Pezzo(TipoPezzo.Regina, colore);
            scacchiera[riga, 4] = new Pezzo(TipoPezzo.Re, colore);
            scacchiera[riga, 5] = new Pezzo(TipoPezzo.Alfiere, colore);
            scacchiera[riga, 6] = new Pezzo(TipoPezzo.Cavallo, colore);
            scacchiera[riga, 7] = new Pezzo(TipoPezzo.Torre, colore);
        }

        private void AggiornaGraficaScacchiera()
        {
            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    Button btn = caselle[r, c];
                    btn.Background = (r + c) % 2 == 0 ? coloreCasellaChiara : coloreCasellaScura;

                    Pezzo p = scacchiera[r, c];
                    if (p != null)
                    {
                        TextBlock tb = new TextBlock
                        {
                            Text = p.Simbolo,
                            Opacity = 1.0,
                            Foreground = p.Colore == ColorePezzo.Bianco ? Brushes.White : Brushes.Black
                        };

                        // Aggiunge una leggera ombra scura ai pezzi bianchi per staccarli dalle caselle chiare
                        if (p.Colore == ColorePezzo.Bianco)
                        {
                            tb.Effect = new System.Windows.Media.Effects.DropShadowEffect
                            {
                                Color = Colors.Black,
                                BlurRadius = 3,
                                ShadowDepth = 1,
                                Opacity = 0.8
                            };
                        }

                        btn.Content = tb;
                    }
                    else
                    {
                        btn.Content = null;
                    }
                }
            }

            // Evidenzia casella selezionata e mosse possibili
            if (rigaSelezionata != -1 && colSelezionata != -1)
            {
                caselle[rigaSelezionata, colSelezionata].Background = coloreSelezione;

                for (int r = 0; r < 8; r++)
                {
                    for (int c = 0; c < 8; c++)
                    {
                        if (MossaValida(rigaSelezionata, colSelezionata, r, c))
                        {
                            caselle[r, c].Background = coloreMossaValida;
                        }
                    }
                }
            }
        }

        private void Casella_Click(object sender, RoutedEventArgs e)
        {
            if (partitaFinita) return;

            Button btn = (Button)sender;
            Point pos = (Point)btn.Tag;
            int r = (int)pos.X;
            int c = (int)pos.Y;

            // Se nessuna casella è selezionata, seleziona un pezzo del turno corrente
            if (rigaSelezionata == -1)
            {
                if (scacchiera[r, c] != null && scacchiera[r, c].Colore == turnoCorrente)
                {
                    rigaSelezionata = r;
                    colSelezionata = c;
                    AggiornaGraficaScacchiera();
                }
            }
            else
            {
                // Se clicchi su un altro tuo pezzo, cambia selezione
                if (scacchiera[r, c] != null && scacchiera[r, c].Colore == turnoCorrente)
                {
                    rigaSelezionata = r;
                    colSelezionata = c;
                    AggiornaGraficaScacchiera();
                    return;
                }

                // Prova ad eseguire la mossa
                if (MossaValida(rigaSelezionata, colSelezionata, r, c))
                {
                    EseguiMossa(rigaSelezionata, colSelezionata, r, c);
                }

                // Deseleziona
                rigaSelezionata = -1;
                colSelezionata = -1;
                AggiornaGraficaScacchiera();
            }
        }

        private void EseguiMossa(int rDa, int cDa, int rA, int cA)
        {
            Pezzo pezzoMosso = scacchiera[rDa, cDa];
            Pezzo pezzoCatturato = scacchiera[rA, cA];

            // Gestione Cattura
            if (pezzoCatturato != null)
            {
                AggiungiPezzoCatturato(pezzoCatturato);

                if (pezzoCatturato.Tipo == TipoPezzo.Re)
                {
                    partitaFinita = true;
                    TurnIndicator.Text = $"VITTORIA DEL {(turnoCorrente == ColorePezzo.Bianco ? "BIANCO" : "NERO")}!";
                }
            }

            // Sposta il pezzo
            scacchiera[rA, cA] = pezzoMosso;
            scacchiera[rDa, cDa] = null;

            // Promozione Pedone (diventa Regina arrivando in fondo)
            if (pezzoMosso.Tipo == TipoPezzo.Pedone && (rA == 0 || rA == 7))
            {
                pezzoMosso.Tipo = TipoPezzo.Regina;
            }

            // Cambio Turno
            if (!partitaFinita)
            {
                turnoCorrente = (turnoCorrente == ColorePezzo.Bianco) ? ColorePezzo.Nero : ColorePezzo.Bianco;
                TurnIndicator.Text = $"Turno: {(turnoCorrente == ColorePezzo.Bianco ? "BIANCO" : "NERO")}";
            }
        }

        private void AggiungiPezzoCatturato(Pezzo pezzo)
        {
            TextBlock pezzoText = new TextBlock
            {
                Text = pezzo.Simbolo,
                FontSize = 28,
                Opacity = 1.0,
                Margin = new Thickness(3)
            };

            if (pezzo.Colore == ColorePezzo.Bianco)
            {
                // Bianco pieno e coprente (non trasparente)
                pezzoText.Foreground = Brushes.White;
                WhiteCapturedPanel.Children.Add(pezzoText);
            }
            else
            {
                // Grigio chiaro per risaltare sullo sfondo scuro del pannello destro
                pezzoText.Foreground = Brushes.LightGray;
                BlackCapturedPanel.Children.Add(pezzoText);
            }
        }

        // Logica di validazione delle mosse per ogni tipo di pezzo
        private bool MossaValida(int rDa, int cDa, int rA, int cA)
        {
            if (rDa == rA && cDa == cA) return false;

            Pezzo p = scacchiera[rDa, cDa];
            Pezzo dest = scacchiera[rA, cA];

            if (p == null) return false;
            if (dest != null && dest.Colore == p.Colore) return false;

            int dr = rA - rDa;
            int dc = cA - cDa;
            int absDr = Math.Abs(dr);
            int absDc = Math.Abs(dc);

            switch (p.Tipo)
            {
                case TipoPezzo.Pedone:
                    int direzione = (p.Colore == ColorePezzo.Bianco) ? -1 : 1;
                    int rigaPartenza = (p.Colore == ColorePezzo.Bianco) ? 6 : 1;

                    // Avanzamento di 1 casella
                    if (dc == 0 && dr == direzione && dest == null) return true;
                    // Avanzamento di 2 caselle alla prima mossa
                    if (dc == 0 && dr == 2 * direzione && rDa == rigaPartenza && dest == null && scacchiera[rDa + direzione, cDa] == null) return true;
                    // Cattura in diagonale
                    if (absDc == 1 && dr == direzione && dest != null && dest.Colore != p.Colore) return true;
                    return false;

                case TipoPezzo.Torre:
                    if (dr != 0 && dc != 0) return false;
                    return PercorsoLibero(rDa, cDa, rA, cA);

                case TipoPezzo.Alfiere:
                    if (absDr != absDc) return false;
                    return PercorsoLibero(rDa, cDa, rA, cA);

                case TipoPezzo.Regina:
                    if (dr != 0 && dc != 0 && absDr != absDc) return false;
                    return PercorsoLibero(rDa, cDa, rA, cA);

                case TipoPezzo.Cavallo:
                    return (absDr == 2 && absDc == 1) || (absDr == 1 && absDc == 2);

                case TipoPezzo.Re:
                    return absDr <= 1 && absDc <= 1;
            }

            return false;
        }

        // Controlla che non ci siano pezzi che bloccano il cammino (per Torre, Alfiere, Regina)
        private bool PercorsoLibero(int rDa, int cDa, int rA, int cA)
        {
            int stepR = Math.Sign(rA - rDa);
            int stepC = Math.Sign(cA - cDa);

            int currR = rDa + stepR;
            int currC = cDa + stepC;

            while (currR != rA || currC != cA)
            {
                if (scacchiera[currR, currC] != null) return false;
                currR += stepR;
                currC += stepC;
            }
            return true;
        }

        private void NuovaPartita_Click(object sender, RoutedEventArgs e)
        {
            InizializzaPartita();
        }
    }
}