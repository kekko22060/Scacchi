using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace progettoIndividualeInfo
{
    public partial class MainWindow : Window
    {
        private Button[] caselle = new Button[64];
        private string[] scacchiera = new string[64];

        private int rigaSelezionata = -1;
        private int colonnaSelezionata = -1;
        private bool turnoBianco = true;

        public MainWindow()
        {
            InitializeComponent();
            InizializzaScacchieraLogica();
            DisegnaScacchieraGrafica();
        }

        private void InizializzaScacchieraLogica()
        {
            for (int indice = 0; indice < 64; indice++)
            {
                scacchiera[indice] = "";
            }

            // Riga 0: Pezzi neri maggiori
            scacchiera[0] = "♜"; scacchiera[1] = "♞"; scacchiera[2] = "♝"; scacchiera[3] = "♛";
            scacchiera[4] = "♚"; scacchiera[5] = "♝"; scacchiera[6] = "♞"; scacchiera[7] = "♜";

            // Riga 1: Pedoni neri
            for (int colonna = 0; colonna < 8; colonna++)
            {
                scacchiera[1 * 8 + colonna] = "♟";
            }

            // Riga 6: Pedoni bianchi
            for (int colonna = 0; colonna < 8; colonna++)
            {
                scacchiera[6 * 8 + colonna] = "♙";
            }

            // Riga 7: Pezzi bianchi maggiori
            scacchiera[7 * 8 + 0] = "♖"; scacchiera[7 * 8 + 1] = "♘"; scacchiera[7 * 8 + 2] = "♗"; scacchiera[7 * 8 + 3] = "♕";
            scacchiera[7 * 8 + 4] = "♔"; scacchiera[7 * 8 + 5] = "♗"; scacchiera[7 * 8 + 6] = "♘"; scacchiera[7 * 8 + 7] = "♖";
        }

        private void DisegnaScacchieraGrafica()
        {
            ChessGrid.Children.Clear();

            for (int riga = 0; riga < 8; riga++)
            {
                for (int colonna = 0; colonna < 8; colonna++)
                {
                    Button bottone = new Button();
                    bottone.FontSize = 32;
                    int indice = riga * 8 + colonna;
                    bottone.Content = scacchiera[indice];

                    bool casellaScura = (riga + colonna) % 2 == 1;
                    if (casellaScura)
                    {
                        bottone.Background = new SolidColorBrush(Color.FromRgb(118, 150, 86));
                    }
                    else
                    {
                        bottone.Background = new SolidColorBrush(Colors.White);
                    }
                    bottone.BorderBrush = Brushes.Transparent;

                    int rigaCorrente = riga;
                    int colonnaCorrente = colonna;
                    bottone.Click += (mittente, argomenti) => Casella_Click(rigaCorrente, colonnaCorrente);

                    Grid.SetRow(bottone, riga);
                    Grid.SetColumn(bottone, colonna);
                    ChessGrid.Children.Add(bottone);
                    caselle[indice] = bottone;
                }
            }
        }

        private void Casella_Click(int riga, int colonna)
        {
            int indice = riga * 8 + colonna;
            string pezzo = scacchiera[indice];

            if (rigaSelezionata == -1)
            {
                if (pezzo != "")
                {
                    if (IsPezzoDelGiocatoreDiTurno(pezzo))
                    {
                        rigaSelezionata = riga;
                        colonnaSelezionata = colonna;
                        caselle[indice].Background = Brushes.Khaki;
                    }
                }
            }
            else
            {
                int rigaPartenza = rigaSelezionata;
                int colonnaPartenza = colonnaSelezionata;
                int indicePartenza = rigaPartenza * 8 + colonnaPartenza;

                if (rigaPartenza == riga && colonnaPartenza == colonna)
                {
                    RipristinaColoreCasella(rigaPartenza, colonnaPartenza);
                    rigaSelezionata = -1;
                    colonnaSelezionata = -1;
                    return;
                }

                string pezzoSelezionato = scacchiera[indicePartenza];

                // 1. Verifica se il movimento geometrico del pezzo è valido
                if (VerificaRegoleMovimento(pezzoSelezionato, rigaPartenza, colonnaPartenza, riga, colonna))
                {
                    // 2. Impedisci di mangiare un pezzo della propria squadra
                    if (pezzo != "")
                    {
                        if (IsPezzoDelGiocatoreDiTurno(pezzo))
                        {
                            MessageBox.Show("Mossa illegale: non puoi mangiare i tuoi pezzi!");
                            RipristinaColoreCasella(rigaPartenza, colonnaPartenza);
                            rigaSelezionata = -1;
                            colonnaSelezionata = -1;
                            DisegnaScacchieraGrafica();
                            return;
                        }
                    }

                    // 3. Simula la mossa per controllare se il proprio Re rimane o va sotto scacco
                    string copiaDestinazione = scacchiera[indice];
                    scacchiera[indice] = scacchiera[indicePartenza];
                    scacchiera[indicePartenza] = "";

                    bool siamoSottoScacco = IsReSottoScacco(turnoBianco);

                    // Annulla la simulazione
                    scacchiera[indicePartenza] = scacchiera[indice];
                    scacchiera[indice] = copiaDestinazione;

                    if (siamoSottoScacco)
                    {
                        MessageBox.Show("Mossa illegale: il tuo Re è sotto scacco o la mossa non lo protegge!");
                        RipristinaColoreCasella(rigaPartenza, colonnaPartenza);
                        rigaSelezionata = -1;
                        colonnaSelezionata = -1;
                        DisegnaScacchieraGrafica();
                        return;
                    }

                    // Esegue definitivamente la mossa
                    scacchiera[indice] = scacchiera[indicePartenza];
                    scacchiera[indicePartenza] = "";

                    // Cambia turno
                    if (turnoBianco)
                    {
                        turnoBianco = false;
                    }
                    else
                    {
                        turnoBianco = true;
                    }

                    DisegnaScacchieraGrafica();

                    // 4. Controlla se il giocatore del nuovo turno è in scacco matto
                    if (IsScaccoMatto(turnoBianco))
                    {
                        MessageBox.Show("Scacco matto hai perso");
                        Application.Current.Shutdown();
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Mossa illegale per questo pezzo!");
                }

                rigaSelezionata = -1;
                colonnaSelezionata = -1;
                DisegnaScacchieraGrafica();
            }
        }

        private bool IsPezzoDelGiocatoreDiTurno(string pezzo)
        {
            bool isPezzoBianco = false;
            if (pezzo == "♔")
            {
                isPezzoBianco = true;
            }
            if (pezzo == "♕")
            {
                isPezzoBianco = true;
            }
            if (pezzo == "♖")
            {
                isPezzoBianco = true;
            }
            if (pezzo == "♗")
            {
                isPezzoBianco = true;
            }
            if (pezzo == "♘")
            {
                isPezzoBianco = true;
            }
            if (pezzo == "♙")
            {
                isPezzoBianco = true;
            }

            if (turnoBianco)
            {
                return isPezzoBianco;
            }
            else
            {
                return !isPezzoBianco;
            }
        }

        private bool IsReSottoScacco(bool perGiocatoreBianco)
        {
            string simboloRe = "";
            if (perGiocatoreBianco)
            {
                simboloRe = "♔";
            }
            else
            {
                simboloRe = "♚";
            }

            int rigaRe = -1;
            int colonnaRe = -1;

            for (int riga = 0; riga < 8; riga++)
            {
                for (int colonna = 0; colonna < 8; colonna++)
                {
                    int indice = riga * 8 + colonna;
                    if (scacchiera[indice] == simboloRe)
                    {
                        rigaRe = riga;
                        colonnaRe = colonna;
                    }
                }
            }

            if (rigaRe == -1)
            {
                return false;
            }

            // Controlla se un pezzo avversario può attaccare la casella del Re
            for (int riga = 0; riga < 8; riga++)
            {
                for (int colonna = 0; colonna < 8; colonna++)
                {
                    int indice = riga * 8 + colonna;
                    string pezzo = scacchiera[indice];
                    if (pezzo != "")
                    {
                        bool isPezzoBianco = (pezzo == "♔" || pezzo == "♕" || pezzo == "♖" || pezzo == "♗" || pezzo == "♘" || pezzo == "♙");
                        if (isPezzoBianco != perGiocatoreBianco)
                        {
                            if (VerificaRegoleMovimento(pezzo, riga, colonna, rigaRe, colonnaRe))
                            {
                                return true;
                            }
                        }
                    }
                }
            }

            return false;
        }

        private bool IsScaccoMatto(bool perGiocatoreBianco)
        {
            if (!IsReSottoScacco(perGiocatoreBianco))
            {
                return false;
            }

            // Prova ogni mossa possibile per vedere se esiste una via di salvezza
            for (int rigaPartenza = 0; rigaPartenza < 8; rigaPartenza++)
            {
                for (int colonnaPartenza = 0; colonnaPartenza < 8; colonnaPartenza++)
                {
                    int indicePartenza = rigaPartenza * 8 + colonnaPartenza;
                    string pezzo = scacchiera[indicePartenza];

                    if (pezzo != "")
                    {
                        bool isPezzoBianco = (pezzo == "♔" || pezzo == "♕" || pezzo == "♖" || pezzo == "♗" || pezzo == "♘" || pezzo == "♙");
                        if (isPezzoBianco == perGiocatoreBianco)
                        {
                            for (int rigaArrivo = 0; rigaArrivo < 8; rigaArrivo++)
                            {
                                for (int colonnaArrivo = 0; colonnaArrivo < 8; colonnaArrivo++)
                                {
                                    int indiceArrivo = rigaArrivo * 8 + colonnaArrivo;
                                    string pezzoDestinazione = scacchiera[indiceArrivo];

                                    bool isPezzoDestinazioneBianco = false;
                                    if (pezzoDestinazione != "")
                                    {
                                        isPezzoDestinazioneBianco = (pezzoDestinazione == "♔" || pezzoDestinazione == "♕" || pezzoDestinazione == "♖" || pezzoDestinazione == "♗" || pezzoDestinazione == "♘" || pezzoDestinazione == "♙");
                                    }

                                    bool mangiaProprioPezzo = (pezzoDestinazione != "" && isPezzoDestinazioneBianco == perGiocatoreBianco);

                                    if (!mangiaProprioPezzo && VerificaRegoleMovimento(pezzo, rigaPartenza, colonnaPartenza, rigaArrivo, colonnaArrivo))
                                    {
                                        // Simula la mossa
                                        scacchiera[indiceArrivo] = scacchiera[indicePartenza];
                                        scacchiera[indicePartenza] = "";

                                        bool ancoraScacco = IsReSottoScacco(perGiocatoreBianco);

                                        // Annulla simulazione
                                        scacchiera[indicePartenza] = scacchiera[indiceArrivo];
                                        scacchiera[indiceArrivo] = pezzoDestinazione;

                                        if (!ancoraScacco)
                                        {
                                            return false; // Trovata una mossa valida che salva il Re
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            return true; // Nessuna mossa disponibile per uscire dallo scacco: è matto!
        }

        private bool VerificaRegoleMovimento(string pezzo, int rigaPartenza, int colonnaPartenza, int rigaArrivo, int colonnaArrivo)
        {
            int differenzaRighe = rigaArrivo - rigaPartenza;
            int differenzaColonne = colonnaArrivo - colonnaPartenza;
            int distanzaRighe = Math.Abs(differenzaRighe);
            int distanzaColonne = Math.Abs(differenzaColonne);

            // 1. CAVALLO (♘ / ♞)
            if (pezzo == "♘" || pezzo == "♞")
            {
                if ((distanzaRighe == 2 && distanzaColonne == 1) || (distanzaRighe == 1 && distanzaColonne == 2))
                {
                    return true;
                }
                return false;
            }

            // 2. TORRE (♖ / ♜)
            if (pezzo == "♖" || pezzo == "♜")
            {
                if (rigaPartenza == rigaArrivo || colonnaPartenza == colonnaArrivo)
                {
                    return PercorsoLibero(rigaPartenza, colonnaPartenza, rigaArrivo, colonnaArrivo);
                }
                return false;
            }

            // 3. ALFIERE (♗ / ♝)
            if (pezzo == "♗" || pezzo == "♝")
            {
                if (distanzaRighe == distanzaColonne)
                {
                    return PercorsoLibero(rigaPartenza, colonnaPartenza, rigaArrivo, colonnaArrivo);
                }
                return false;
            }

            // 4. REGINA (♕ / ♛)
            if (pezzo == "♕" || pezzo == "♛")
            {
                if (rigaPartenza == rigaArrivo || colonnaPartenza == colonnaArrivo || distanzaRighe == distanzaColonne)
                {
                    return PercorsoLibero(rigaPartenza, colonnaPartenza, rigaArrivo, colonnaArrivo);
                }
                return false;
            }

            // 5. RE (♔ / ♚)
            if (pezzo == "♔" || pezzo == "♚")
            {
                if (distanzaRighe <= 1 && distanzaColonne <= 1)
                {
                    return true;
                }
                return false;
            }

            // 6. PEDONE BIANCO (♙)
            if (pezzo == "♙")
            {
                int indiceDestinazione = rigaArrivo * 8 + colonnaArrivo;
                string pezzoDestinazione = scacchiera[indiceDestinazione];

                if (differenzaColonne == 0 && differenzaRighe == -1 && pezzoDestinazione == "")
                {
                    return true;
                }
                if (differenzaColonne == 0 && differenzaRighe == -2 && rigaPartenza == 6 && pezzoDestinazione == "")
                {
                    int indiceIntermedio = (rigaPartenza - 1) * 8 + colonnaPartenza;
                    if (scacchiera[indiceIntermedio] == "")
                    {
                        return true;
                    }
                }
                if (distanzaColonne == 1 && differenzaRighe == -1 && pezzoDestinazione != "")
                {
                    return true;
                }
                return false;
            }

            // 7. PEDONE NERO (♟)
            if (pezzo == "♟")
            {
                int indiceDestinazione = rigaArrivo * 8 + colonnaArrivo;
                string pezzoDestinazione = scacchiera[indiceDestinazione];

                if (differenzaColonne == 0 && differenzaRighe == 1 && pezzoDestinazione == "")
                {
                    return true;
                }
                if (differenzaColonne == 0 && differenzaRighe == 2 && rigaPartenza == 1 && pezzoDestinazione == "")
                {
                    int indiceIntermedio = (rigaPartenza + 1) * 8 + colonnaPartenza;
                    if (scacchiera[indiceIntermedio] == "")
                    {
                        return true;
                    }
                }
                if (distanzaColonne == 1 && differenzaRighe == 1 && pezzoDestinazione != "")
                {
                    return true;
                }
                return false;
            }

            return false;
        }

        private bool PercorsoLibero(int rigaPartenza, int colonnaPartenza, int rigaArrivo, int colonnaArrivo)
        {
            int passoRiga = 0;
            if (rigaArrivo > rigaPartenza)
            {
                passoRiga = 1;
            }
            if (rigaArrivo < rigaPartenza)
            {
                passoRiga = -1;
            }

            int passoColonna = 0;
            if (colonnaArrivo > colonnaPartenza)
            {
                passoColonna = 1;
            }
            if (colonnaArrivo < colonnaPartenza)
            {
                passoColonna = -1;
            }

            int rigaCorrente = rigaPartenza + passoRiga;
            int colonnaCorrente = colonnaPartenza + passoColonna;

            while (rigaCorrente != rigaArrivo || colonnaCorrente != colonnaArrivo)
            {
                int indice = rigaCorrente * 8 + colonnaCorrente;
                if (scacchiera[indice] != "")
                {
                    return false;
                }
                rigaCorrente = rigaCorrente + passoRiga;
                colonnaCorrente = colonnaCorrente + passoColonna;
            }

            return true;
        }

        private void RipristinaColoreCasella(int riga, int colonna)
        {
            bool casellaScura = (riga + colonna) % 2 == 1;
            int indice = riga * 8 + colonna;
            if (casellaScura)
            {
                caselle[indice].Background = new SolidColorBrush(Color.FromRgb(118, 150, 86));
            }
            else
            {
                caselle[indice].Background = new SolidColorBrush(Colors.White);
            }
        }
    }
}