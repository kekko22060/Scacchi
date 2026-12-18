using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace progettoIndividualeInfo
{
    public enum TipoPezzo { Nessuno, Pedone, Torre, Cavallo, Alfiere, Regina, Re }
    public enum ColorePezzo { Nessuno, Bianco, Nero }

    public class Pezzo
    {
        public TipoPezzo Tipo { get; set; }
        public ColorePezzo Colore { get; set; }
        public bool HaMaiMosso { get; set; }

        public Pezzo(TipoPezzo tipo, ColorePezzo colore)
        {
            Tipo = tipo;
            Colore = colore;
            HaMaiMosso = false;
        }

        public string Simbolo
        {
            get
            {
                switch (Tipo)
                {
                    case TipoPezzo.Re:
                        return "♚";
                    case TipoPezzo.Regina:
                        return "♛";
                    case TipoPezzo.Torre:
                        return "♜";
                    case TipoPezzo.Alfiere:
                        return "♝";
                    case TipoPezzo.Cavallo:
                        return "♞";
                    case TipoPezzo.Pedone:
                        return "♟";
                    default:
                        return "";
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
        private string messaggioFinePartita;

        private int enPassantRiga = -1;
        private int enPassantColonna = -1;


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
            messaggioFinePartita = null;
            enPassantRiga = -1;
            enPassantColonna = -1;
            TurnIndicator.Text = "Turno: BIANCO";

            PosizionaRigaPrincipale(0, ColorePezzo.Nero);
            for (int c = 0; c < 8; c++)
            {
                scacchiera[1, c] = new Pezzo(TipoPezzo.Pedone, ColorePezzo.Nero);
            }

            for (int c = 0; c < 8; c++)
            {
                scacchiera[6, c] = new Pezzo(TipoPezzo.Pedone, ColorePezzo.Bianco);
            }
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

                    if ((r + c) % 2 == 0)
                    {
                        btn.Background = coloreCasellaChiara;
                    }
                    else
                    {
                        btn.Background = coloreCasellaScura;
                    }

                    ImpostaContenutoCasella(btn, scacchiera[r, c], r, c);
                }
            }


            if (rigaSelezionata != -1 && colSelezionata != -1)
            {
                caselle[rigaSelezionata, colSelezionata].Background = coloreSelezione;

                Pezzo selezionato = scacchiera[rigaSelezionata, colSelezionata];
                if (selezionato != null)
                {
                    for (int r = 0; r < 8; r++)
                    {
                        for (int c = 0; c < 8; c++)
                        {
                            if (MossaLegaleConPromozione(rigaSelezionata, colSelezionata, r, c, selezionato.Colore))
                            {
                                caselle[r, c].Background = coloreMossaValida;
                            }
                        }
                    }
                }
            }
        }

        private string NomeCasella(int riga, int colonna)
        {
            char lettera = (char)('a' + colonna);
            int numero = 8 - riga;
            return lettera.ToString() + numero.ToString();
        }

        private void ImpostaContenutoCasella(Button btn, Pezzo p, int riga, int colonna)
        {
            Grid contenuto = new Grid();

            Brush coloreCoordinate;
            if ((riga + colonna) % 2 == 0)
            {
                coloreCoordinate = new SolidColorBrush(Color.FromRgb(120, 110, 90));
            }
            else
            {
                coloreCoordinate = new SolidColorBrush(Color.FromRgb(225, 230, 210));
            }

            TextBlock coordinate = new TextBlock
            {
                Text = NomeCasella(riga, colonna),
                FontSize = 10,
                FontWeight = FontWeights.SemiBold,
                Foreground = coloreCoordinate,
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(3, 1, 0, 0),
                IsHitTestVisible = false
            };
            contenuto.Children.Add(coordinate);

            if (p != null)
            {
                Brush coloreTesto;
                if (p.Colore == ColorePezzo.Bianco)
                {
                    coloreTesto = Brushes.White;
                }
                else
                {
                    coloreTesto = Brushes.Black;
                }

                TextBlock simbolo = new TextBlock
                {
                    Text = p.Simbolo,
                    Opacity = 1.0,
                    Foreground = coloreTesto,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    IsHitTestVisible = false
                };

                if (p.Colore == ColorePezzo.Bianco)
                {
                    simbolo.Effect = new System.Windows.Media.Effects.DropShadowEffect
                    {
                        Color = Colors.Black,
                        BlurRadius = 3,
                        ShadowDepth = 1,
                        Opacity = 0.8
                    };
                }

                contenuto.Children.Add(simbolo);
            }

            btn.Content = contenuto;
        }

        private void Casella_Click(object sender, RoutedEventArgs e)
        {
            if (partitaFinita) return;

            Button btn = (Button)sender;
            Point pos = (Point)btn.Tag;
            int r = (int)pos.X;
            int c = (int)pos.Y;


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

                if (scacchiera[r, c] != null && scacchiera[r, c].Colore == turnoCorrente)
                {
                    rigaSelezionata = r;
                    colSelezionata = c;
                    AggiornaGraficaScacchiera();
                    return;
                }


                if (MossaLegaleConPromozione(rigaSelezionata, colSelezionata, r, c, turnoCorrente))
                {
                    Pezzo pezzoDaSpostare = scacchiera[rigaSelezionata, colSelezionata];
                    TipoPezzo tipoPromozione = TipoPezzo.Regina;

                    if (pezzoDaSpostare.Tipo == TipoPezzo.Pedone && (r == 0 || r == 7))
                    {
                        tipoPromozione = ChiediPromozione(pezzoDaSpostare.Colore);

                        if (!MossaLegale(rigaSelezionata, colSelezionata, r, c, turnoCorrente, tipoPromozione))
                        {
                            rigaSelezionata = -1;
                            colSelezionata = -1;
                            AggiornaGraficaScacchiera();
                            return;
                        }
                    }

                    EseguiMossa(rigaSelezionata, colSelezionata, r, c, tipoPromozione);
                }


                rigaSelezionata = -1;
                colSelezionata = -1;
                AggiornaGraficaScacchiera();
                MostraMessaggioFinePartita();
            }
        }

        private TipoPezzo ChiediPromozione(ColorePezzo colore)
        {
            TipoPezzo scelta = TipoPezzo.Regina;

            Window dialogo = new Window
            {
                Title = "Promozione del pedone",
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                SizeToContent = SizeToContent.WidthAndHeight,
                ResizeMode = ResizeMode.NoResize,
                ShowInTaskbar = false
            };

            StackPanel pannello = new StackPanel
            {
                Margin = new Thickness(15)
            };

            string nomeColore;
            if (colore == ColorePezzo.Bianco)
            {
                nomeColore = "bianco";
            }
            else
            {
                nomeColore = "nero";
            }

            pannello.Children.Add(new TextBlock
            {
                Text = "Scegli il pezzo per la promozione (" + nomeColore + "):",
                FontSize = 14,
                Margin = new Thickness(0, 0, 0, 10)
            });

            TipoPezzo[] opzioni = new TipoPezzo[]
            {
                TipoPezzo.Regina,
                TipoPezzo.Torre,
                TipoPezzo.Alfiere,
                TipoPezzo.Cavallo
            };
            string[] etichette = new string[] { "Regina", "Torre", "Alfiere", "Cavallo" };

            for (int i = 0; i < opzioni.Length; i++)
            {
                TipoPezzo tipo = opzioni[i];
                Button pulsante = new Button
                {
                    Content = etichette[i],
                    FontSize = 14,
                    Padding = new Thickness(10, 5, 10, 5),
                    Margin = new Thickness(0, 3, 0, 3)
                };
                pulsante.Click += (mittente, args) =>
                {
                    scelta = tipo;
                    dialogo.Close();
                };
                pannello.Children.Add(pulsante);
            }

            dialogo.Content = pannello;
            dialogo.ShowDialog();
            return scelta;
        }

        private void MostraMessaggioFinePartita()
        {
            if (messaggioFinePartita == null) return;

            string messaggio = messaggioFinePartita;
            messaggioFinePartita = null;

            // Programma il messaggio dopo che la scacchiera è stata ridisegnata
            Dispatcher.BeginInvoke(new Action(() =>
            {
                MessageBox.Show(messaggio, "Partita terminata", MessageBoxButton.OK, MessageBoxImage.Information);
            }), DispatcherPriority.Background);
        }

        private void EseguiMossa(int rDa, int cDa, int rA, int cA, TipoPezzo tipoPromozione)
        {
            Pezzo pezzoMosso = scacchiera[rDa, cDa];
            Pezzo pezzoCatturato = scacchiera[rA, cA];
            TipoPezzo tipoPrima = pezzoMosso.Tipo;

            bool catturaEnPassant = tipoPrima == TipoPezzo.Pedone &&
                                    pezzoCatturato == null &&
                                    cDa != cA &&
                                    rA == enPassantRiga &&
                                    cA == enPassantColonna;

            Pezzo pedoneEnPassant = null;
            if (catturaEnPassant)
            {
                pedoneEnPassant = scacchiera[rDa, cA];
                scacchiera[rDa, cA] = null;
            }

            if (pezzoCatturato != null)
            {
                AggiungiPezzoCatturato(pezzoCatturato);
            }
            if (pedoneEnPassant != null)
            {
                AggiungiPezzoCatturato(pedoneEnPassant);
            }

            bool arrocco = tipoPrima == TipoPezzo.Re && Math.Abs(cA - cDa) == 2;
            if (arrocco)
            {
                int torreDaColonna;
                int torreAColonna;
                if (cA > cDa)
                {
                    torreDaColonna = 7;
                    torreAColonna = 5;
                }
                else
                {
                    torreDaColonna = 0;
                    torreAColonna = 3;
                }

                Pezzo torre = scacchiera[rDa, torreDaColonna];
                scacchiera[rDa, torreDaColonna] = null;
                scacchiera[rDa, torreAColonna] = torre;
                torre.HaMaiMosso = true;
            }

            scacchiera[rA, cA] = pezzoMosso;
            scacchiera[rDa, cDa] = null;
            pezzoMosso.HaMaiMosso = true;

            if (tipoPrima == TipoPezzo.Pedone && Math.Abs(rA - rDa) == 2)
            {
                enPassantRiga = (rDa + rA) / 2;
                enPassantColonna = cDa;
            }
            else
            {
                enPassantRiga = -1;
                enPassantColonna = -1;
            }

            if (tipoPrima == TipoPezzo.Pedone && (rA == 0 || rA == 7))
            {
                pezzoMosso.Tipo = tipoPromozione;
            }

            if (turnoCorrente == ColorePezzo.Bianco)
            {
                turnoCorrente = ColorePezzo.Nero;
            }
            else
            {
                turnoCorrente = ColorePezzo.Bianco;
            }

            AggiornaStatoPartita();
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
                pezzoText.Foreground = Brushes.White;
                WhiteCapturedPanel.Children.Add(pezzoText);
            }
            else
            {
                pezzoText.Foreground = Brushes.LightGray;
                BlackCapturedPanel.Children.Add(pezzoText);
            }
        }

        private void AggiornaStatoPartita()
        {
            ColorePezzo avversario = turnoCorrente;
            ColorePezzo attaccante;
            if (avversario == ColorePezzo.Bianco)
            {
                attaccante = ColorePezzo.Nero;
            }
            else
            {
                attaccante = ColorePezzo.Bianco;
            }

            bool sottoScacco = ReSottoScacco(avversario, attaccante);
            bool haMosse = GiocatoreHaMosseLegali(avversario);

            if (sottoScacco && !haMosse)
            {
                partitaFinita = true;
                string vincitore;
                if (attaccante == ColorePezzo.Bianco)
                {
                    vincitore = "BIANCO";
                }
                else
                {
                    vincitore = "NERO";
                }
                TurnIndicator.Text = "SCACCO MATTO! Vince il " + vincitore;
                messaggioFinePartita = "Scacco matto! Vince il " + vincitore + ".";
                return;
            }

            if (!sottoScacco && !haMosse)
            {
                partitaFinita = true;
                TurnIndicator.Text = "STALLO - Patta";
                messaggioFinePartita = "Stallo: nessuna mossa legale disponibile. La partita è patta.";
                return;
            }

            string nomeTurno;
            if (avversario == ColorePezzo.Bianco)
            {
                nomeTurno = "BIANCO";
            }
            else
            {
                nomeTurno = "NERO";
            }

            if (sottoScacco)
            {
                TurnIndicator.Text = "Turno: " + nomeTurno + " (SCACCO!)";
            }
            else
            {
                TurnIndicator.Text = "Turno: " + nomeTurno;
            }
        }

        private bool GiocatoreHaMosseLegali(ColorePezzo colore)
        {
            for (int rigaDaPartenza = 0; rigaDaPartenza < 8; rigaDaPartenza++)
            {
                for (int colonnaDaPartenza = 0; colonnaDaPartenza < 8; colonnaDaPartenza++)
                {
                    Pezzo p = scacchiera[rigaDaPartenza, colonnaDaPartenza];
                    if (p == null || p.Colore != colore) continue;

                    for (int rigaArrivo = 0; rigaArrivo < 8; rigaArrivo++)
                    {
                        for (int colonnaArrivo = 0; colonnaArrivo < 8; colonnaArrivo++)
                        {
                            if (MossaLegaleConPromozione(rigaDaPartenza, colonnaDaPartenza, rigaArrivo, colonnaArrivo, colore))
                            {
                                return true;
                            }
                        }
                    }
                }
            }
            return false;
        }

        private bool MossaLegaleConPromozione(int rigaDaPartenza, int colonnaDaPartenza, int rigaArrivo, int colonnaArrivo, ColorePezzo coloreGiocatore)
        {
            Pezzo p = scacchiera[rigaDaPartenza, colonnaDaPartenza];
            if (p != null && p.Tipo == TipoPezzo.Pedone && (rigaArrivo == 0 || rigaArrivo == 7))
            {
                if (MossaLegale(rigaDaPartenza, colonnaDaPartenza, rigaArrivo, colonnaArrivo, coloreGiocatore, TipoPezzo.Regina)) return true;
                if (MossaLegale(rigaDaPartenza, colonnaDaPartenza, rigaArrivo, colonnaArrivo, coloreGiocatore, TipoPezzo.Torre)) return true;
                if (MossaLegale(rigaDaPartenza, colonnaDaPartenza, rigaArrivo, colonnaArrivo, coloreGiocatore, TipoPezzo.Alfiere)) return true;
                if (MossaLegale(rigaDaPartenza, colonnaDaPartenza, rigaArrivo, colonnaArrivo, coloreGiocatore, TipoPezzo.Cavallo)) return true;
                return false;
            }

            return MossaLegale(rigaDaPartenza, colonnaDaPartenza, rigaArrivo, colonnaArrivo, coloreGiocatore, TipoPezzo.Regina);
        }

        private bool MossaLegale(int rigaDaPartenza, int colonnaDaPartenza, int rigaArrivo, int colonnaArrivo, ColorePezzo coloreGiocatore, TipoPezzo tipoPromozione)
        {
            if (!MossaValida(rigaDaPartenza, colonnaDaPartenza, rigaArrivo, colonnaArrivo))
                return false;

            Pezzo pezzoMosso = scacchiera[rigaDaPartenza, colonnaDaPartenza];
            Pezzo pezzoCatturato = scacchiera[rigaArrivo, colonnaArrivo];

            Pezzo pedoneEnPassant = null;
            bool catturaEnPassant = pezzoMosso.Tipo == TipoPezzo.Pedone &&
                                    pezzoCatturato == null &&
                                    colonnaDaPartenza != colonnaArrivo &&
                                    rigaArrivo == enPassantRiga &&
                                    colonnaArrivo == enPassantColonna;
            if (catturaEnPassant)
            {
                pedoneEnPassant = scacchiera[rigaDaPartenza, colonnaArrivo];
                if (pedoneEnPassant == null) return false;
                scacchiera[rigaDaPartenza, colonnaArrivo] = null;
            }

            bool arrocco = pezzoMosso.Tipo == TipoPezzo.Re && Math.Abs(colonnaArrivo - colonnaDaPartenza) == 2;
            int torreDaColonna = -1;
            int torreAColonna = -1;
            Pezzo torre = null;
            if (arrocco)
            {
                if (colonnaArrivo > colonnaDaPartenza)
                {
                    torreDaColonna = 7;
                    torreAColonna = 5;
                }
                else
                {
                    torreDaColonna = 0;
                    torreAColonna = 3;
                }
                torre = scacchiera[rigaDaPartenza, torreDaColonna];
                scacchiera[rigaDaPartenza, torreDaColonna] = null;
                scacchiera[rigaDaPartenza, torreAColonna] = torre;
            }

            scacchiera[rigaArrivo, colonnaArrivo] = pezzoMosso;
            scacchiera[rigaDaPartenza, colonnaDaPartenza] = null;

            bool promossa = false;
            TipoPezzo tipoOriginale = pezzoMosso.Tipo;
            if (pezzoMosso.Tipo == TipoPezzo.Pedone && (rigaArrivo == 0 || rigaArrivo == 7))
            {
                pezzoMosso.Tipo = tipoPromozione;
                promossa = true;
            }

            ColorePezzo avversario;
            if (coloreGiocatore == ColorePezzo.Bianco)
            {
                avversario = ColorePezzo.Nero;
            }
            else
            {
                avversario = ColorePezzo.Bianco;
            }
            bool reInScacco = ReSottoScacco(coloreGiocatore, avversario);

            if (promossa)
            {
                pezzoMosso.Tipo = tipoOriginale;
            }
            if (arrocco)
            {
                scacchiera[rigaDaPartenza, torreDaColonna] = torre;
                scacchiera[rigaDaPartenza, torreAColonna] = null;
            }
            scacchiera[rigaDaPartenza, colonnaDaPartenza] = pezzoMosso;
            scacchiera[rigaArrivo, colonnaArrivo] = pezzoCatturato;
            if (catturaEnPassant)
            {
                scacchiera[rigaDaPartenza, colonnaArrivo] = pedoneEnPassant;
            }

            return !reInScacco;
        }

        private bool ReSottoScacco(ColorePezzo coloreRe, ColorePezzo coloreAttaccante)
        {
            int reRiga = -1;
            int reColonna = -1;

            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    Pezzo p = scacchiera[r, c];
                    if (p != null && p.Tipo == TipoPezzo.Re && p.Colore == coloreRe)
                    {
                        reRiga = r;
                        reColonna = c;
                        break;
                    }
                }
                if (reRiga != -1) break;
            }

            if (reRiga == -1) return false;

            return CasellaSottoAttacco(reRiga, reColonna, coloreAttaccante);
        }

        private bool CasellaSottoAttacco(int riga, int colonna, ColorePezzo coloreAttaccante)
        {
            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    Pezzo p = scacchiera[r, c];
                    if (p == null || p.Colore != coloreAttaccante) continue;
                    if (PezzoAttaccaCasella(p, r, c, riga, colonna))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private bool PezzoAttaccaCasella(Pezzo pezzo, int rigaPartenza, int colonnaPartenza, int rigaArrivo, int colonnaArrivo)
        {
            int deltaRiga = rigaArrivo - rigaPartenza;
            int deltaColonna = colonnaArrivo - colonnaPartenza;
            int valAssDeltaRiga = Math.Abs(deltaRiga);
            int valAssDeltaColonna = Math.Abs(deltaColonna);

            switch (pezzo.Tipo)
            {
                case TipoPezzo.Pedone:
                    int direzione;
                    if (pezzo.Colore == ColorePezzo.Bianco)
                    {
                        direzione = -1;
                    }
                    else
                    {
                        direzione = 1;
                    }
                    return deltaRiga == direzione && valAssDeltaColonna == 1;

                case TipoPezzo.Cavallo:
                    return (valAssDeltaRiga == 2 && valAssDeltaColonna == 1) ||
                           (valAssDeltaRiga == 1 && valAssDeltaColonna == 2);

                case TipoPezzo.Re:
                    return valAssDeltaRiga <= 1 && valAssDeltaColonna <= 1;

                case TipoPezzo.Torre:
                    if (deltaRiga != 0 && deltaColonna != 0) return false;
                    return PercorsoLibero(rigaPartenza, colonnaPartenza, rigaArrivo, colonnaArrivo);

                case TipoPezzo.Alfiere:
                    if (valAssDeltaRiga != valAssDeltaColonna) return false;
                    return PercorsoLibero(rigaPartenza, colonnaPartenza, rigaArrivo, colonnaArrivo);

                case TipoPezzo.Regina:
                    if (deltaRiga != 0 && deltaColonna != 0 && valAssDeltaRiga != valAssDeltaColonna) return false;
                    return PercorsoLibero(rigaPartenza, colonnaPartenza, rigaArrivo, colonnaArrivo);
            }

            return false;
        }

        private bool ArroccoValido(int rigaDaPartenza, int colonnaDaPartenza, int rigaArrivo, int colonnaArrivo)
        {
            Pezzo re = scacchiera[rigaDaPartenza, colonnaDaPartenza];
            if (re == null || re.Tipo != TipoPezzo.Re || re.HaMaiMosso) return false;
            if (rigaArrivo != rigaDaPartenza) return false;

            bool latoRe = colonnaArrivo > colonnaDaPartenza;
            if (colonnaArrivo != 6 && colonnaArrivo != 2) return false;
            if (latoRe && colonnaArrivo != 6) return false;
            if (!latoRe && colonnaArrivo != 2) return false;

            int rigaReIniziale;
            ColorePezzo avversario;
            if (re.Colore == ColorePezzo.Bianco)
            {
                rigaReIniziale = 7;
                avversario = ColorePezzo.Nero;
            }
            else
            {
                rigaReIniziale = 0;
                avversario = ColorePezzo.Bianco;
            }
            if (rigaDaPartenza != rigaReIniziale || colonnaDaPartenza != 4) return false;

            int colonnaTorre;
            if (latoRe)
            {
                colonnaTorre = 7;
                if (scacchiera[rigaDaPartenza, 5] != null || scacchiera[rigaDaPartenza, 6] != null) return false;
            }
            else
            {
                colonnaTorre = 0;
                if (scacchiera[rigaDaPartenza, 1] != null ||
                    scacchiera[rigaDaPartenza, 2] != null ||
                    scacchiera[rigaDaPartenza, 3] != null) return false;
            }

            Pezzo torre = scacchiera[rigaDaPartenza, colonnaTorre];
            if (torre == null || torre.Tipo != TipoPezzo.Torre) return false;
            if (torre.Colore != re.Colore || torre.HaMaiMosso) return false;

            if (CasellaSottoAttacco(rigaDaPartenza, colonnaDaPartenza, avversario)) return false;
            if (latoRe)
            {
                if (CasellaSottoAttacco(rigaDaPartenza, 5, avversario)) return false;
                if (CasellaSottoAttacco(rigaDaPartenza, 6, avversario)) return false;
            }
            else
            {
                if (CasellaSottoAttacco(rigaDaPartenza, 3, avversario)) return false;
                if (CasellaSottoAttacco(rigaDaPartenza, 2, avversario)) return false;
            }

            return true;
        }

        private bool MossaValida(int rigaDaPartenza, int colonnaDaPartenza, int rigaArrivo, int colonnaArrivo)
        {
            if (rigaDaPartenza == rigaArrivo && colonnaDaPartenza == colonnaArrivo) return false;

            Pezzo p = scacchiera[rigaDaPartenza, colonnaDaPartenza];
            Pezzo dest = scacchiera[rigaArrivo, colonnaArrivo];

            if (p == null) return false;
            if (dest != null && dest.Colore == p.Colore) return false;

            int deltaRiga = rigaArrivo - rigaDaPartenza;
            int deltaColonna = colonnaArrivo - colonnaDaPartenza;
            int valAssDeltaRiga = Math.Abs(deltaRiga);
            int valAssDeltaColonna = Math.Abs(deltaColonna);

            switch (p.Tipo)
            {
                case TipoPezzo.Pedone:
                    int direzione;
                    int rigaPartenza;

                    if (p.Colore == ColorePezzo.Bianco)
                    {
                        direzione = -1;
                        rigaPartenza = 6;
                    }
                    else
                    {
                        direzione = 1;
                        rigaPartenza = 1;
                    }


                    if (deltaColonna == 0 && deltaRiga == direzione && dest == null) return true;

                    if (deltaColonna == 0 && deltaRiga == 2 * direzione && rigaDaPartenza == rigaPartenza && dest == null && scacchiera[rigaDaPartenza + direzione, colonnaDaPartenza] == null) return true;

                    if (valAssDeltaColonna == 1 && deltaRiga == direzione && dest != null && dest.Colore != p.Colore) return true;

                    if (valAssDeltaColonna == 1 && deltaRiga == direzione && dest == null &&
                        rigaArrivo == enPassantRiga && colonnaArrivo == enPassantColonna)
                    {
                        Pezzo pedoneAvversario = scacchiera[rigaDaPartenza, colonnaArrivo];
                        if (pedoneAvversario != null &&
                            pedoneAvversario.Tipo == TipoPezzo.Pedone &&
                            pedoneAvversario.Colore != p.Colore)
                        {
                            return true;
                        }
                    }
                    return false;

                case TipoPezzo.Torre:
                    if (deltaRiga != 0 && deltaColonna != 0) return false;
                    return PercorsoLibero(rigaDaPartenza, colonnaDaPartenza, rigaArrivo, colonnaArrivo);

                case TipoPezzo.Alfiere:
                    if (valAssDeltaRiga != valAssDeltaColonna) return false;
                    return PercorsoLibero(rigaDaPartenza, colonnaDaPartenza, rigaArrivo, colonnaArrivo);

                case TipoPezzo.Regina:
                    if (deltaRiga != 0 && deltaColonna != 0 && valAssDeltaRiga != valAssDeltaColonna) return false;
                    return PercorsoLibero(rigaDaPartenza, colonnaDaPartenza, rigaArrivo, colonnaArrivo);

                case TipoPezzo.Cavallo:
                    return (valAssDeltaRiga == 2 && valAssDeltaColonna == 1) || (valAssDeltaRiga == 1 && valAssDeltaColonna == 2);

                case TipoPezzo.Re:
                    if (ArroccoValido(rigaDaPartenza, colonnaDaPartenza, rigaArrivo, colonnaArrivo)) return true;
                    return valAssDeltaRiga <= 1 && valAssDeltaColonna <= 1;
            }

            return false;
        }


        private bool PercorsoLibero(int rigaDaPartenza, int colonnaDaPartenza, int rigaArrivo, int colonnaArrivo)
        {
            int stepR = Math.Sign(rigaArrivo - rigaDaPartenza);
            int stepC = Math.Sign(colonnaArrivo - colonnaDaPartenza);

            int currR = rigaDaPartenza + stepR;
            int currC = colonnaDaPartenza + stepC;

            while (currR != rigaArrivo || currC != colonnaArrivo)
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
