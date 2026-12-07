using System;
using System.Collections.Generic;
using System.Text;

namespace GiocoOca
{
    public class CTabellone
    {
        public List<CCasella> Caselle;
        public int cont1;
        public int cont2;
        public bool turnog1;
        public int ultimoLancio;
        private int fermog1 = 0;
        private int fermog2 = 0;
        private bool inPrigioneg1;
        private bool inPrigioneg2;

        private Random rnd = new Random();

        public event Action<string> Messaggio;
        public event EventHandler Fine;
        public CTabellone()
        {
            Caselle = new List<CCasella>();
            cont1 = 0;
            cont2 = 0;
            turnog1 = true;

            for (int i = 0; i <= 63; i++)
            {
                string azione = "";
                if (i == 5 || i == 9 || i == 18 || i == 27 || i == 36 || i == 45 || i == 54)
                {
                    azione = "oca";
                }
                else if (i == 6)
                {
                    azione = "ponte";
                }
                else if (i == 19)
                {
                    azione = "casa";
                }
                else if (i == 31)
                {
                    azione = "prigione";
                }
                else if (i == 42)
                {
                    azione = "labirinto";
                }
                else if (i == 58)
                {
                    azione = "scheletro";
                }

                CCasella c = new CCasella(i, azione);
                c.oca += OnOca;
                c.casa += OnCasa;
                c.prigione += OnPrigione;
                c.labirinto += OnLabirinto;
                c.scheletro += OnScheletro;

                Caselle.Add(c);
            }
        }

        void OnOca(object sender, EventArgs e)//tutti i gestori degli eventi
        {
            CCasella c = (CCasella)sender;
            string testo = $"Casella {c.Numero}: sei sull'oca ti muovi avanti di {ultimoLancio}";
            OnMessaggio(testo);
            MuoviPedina(ultimoLancio);
        }
        void OnCasa(object sender, EventArgs e)
        {
            if (turnog1 == true)
            {
                fermog1 = 3;
            }
            else
            {
                fermog2 = 3;
            }
            string testo = $"Casa: resti fermo per 3 turni";
            OnMessaggio(testo);
        }
        void OnPrigione(object sender, EventArgs e)
        {
            if (turnog1 == true)
            {
                if (inPrigioneg2 == true)
                {
                    inPrigioneg2 = false;
                    string testo = "Il giocatore 2 è uscito di prigione";
                    OnMessaggio(testo);
                }


                inPrigioneg1 = true;
            }
            else
            {
                if (inPrigioneg1 == true)
                {
                    inPrigioneg1 = false;
                    string testo = "Il giocatore 1 è uscito di prigione";
                    OnMessaggio(testo);
                }

                inPrigioneg2 = true;
            }
        }
        void OnLabirinto(object sender, EventArgs e)
        {
            string testo;
            if (turnog1 == true)
            {
                cont1 = 39;
                testo = "Il giocatore 1 torna alla casella 39";
            }
            else
            {
                cont2 = 39;
                testo = "Il giocatore 2 torna alla casella 39";
            }
            OnMessaggio(testo);


        }
        void OnScheletro(object sender, EventArgs e)
        {
            string testo;
            if (turnog1 == true)
            {
                cont1 = 1;
                testo = "Il giocatore 1 torna alla casella 1";
            }
            else
            {
                cont2 = 1;
                testo = "Il giocatore 2 torna alla casella 1";
            }
            OnMessaggio(testo);
        }

        void MuoviPedina(int passi)
        {

            int pos = 0;
            if (turnog1 == true)
            {
                pos = cont1;
            }
            else
            {
                pos = cont2;
            }
            int partenza = pos;

            pos += passi;
            if (pos > 63)
            {
                pos = 63 - (pos - 63);
            }
            if (turnog1 == true)
            {
                cont1 = pos;
            }
            else
            {
                cont2 = pos;
            }

            OnMessaggio($"Casella raggiunta: {pos}");

            int posAltro = 0;
            if (turnog1 == true)
            {
                posAltro = cont2;
            }
            else
            {
                posAltro = cont1;
            }
            if (pos == posAltro && pos != 31)
            {
                if (turnog1 == true)
                {
                    cont2 = partenza;
                    OnMessaggio("Il giocatore 1 rispedisce indietro il giocatore 2");
                }
                else
                {
                    cont1 = partenza;
                    OnMessaggio("Il giocatore 2 rispedisce indietro il giocatore 1");
                }
            }

            Caselle[pos].OnCasella();

            if (pos == 63)
            {
                int vincitore = 0;
                if (turnog1 == true)
                {
                    vincitore = 1;
                }
                else
                {
                    vincitore = 2;
                }
                OnMessaggio($"HA VINTO IL GIOCATORE  {vincitore}");
                Fine?.Invoke(this, EventArgs.Empty);
            }
        }

        private void OnMessaggio(string testo)
        {
            Messaggio?.Invoke(testo);
        }

        public void Lancio()
        {
            string turni = "";
            if (turnog1 == true && fermog1 > 0)
            {
                fermog1--;
                turni = $"Mancano {fermog1} turni al giocatore 1 prima di ripartire";
                OnMessaggio(turni);
                turnog1 = false;
                return;
            }
            else if (turnog1 == false && fermog2 > 0)
            {
                fermog2--;
                turni = $"Mancano {fermog2} turni al giocatore 2 prima di ripartire";
                OnMessaggio(turni);
                turnog1 = true;
                return;
            }
            else if (turnog1 == true && inPrigioneg1 == true)
            {
                turni = "Il giocatore 1 è ancora in prigione";
                OnMessaggio(turni);
                turnog1 = false;
                return;
            }
            else if (turnog1 == false && inPrigioneg2 == true)
            {
                turni = "Il giocatore 2 è ancora in prigione";
                OnMessaggio(turni);
                turnog1 = true;
                return;
            }



            int d1 = rnd.Next(1, 7);
            int d2 = rnd.Next(1, 7);


            ultimoLancio = d1 + d2;
            string turno = "";
            if (turnog1 == true)
            {
                turno = "Giocatore 1";
            }
            else
            {
                turno = "Giocatore 2";
            }
            string testo = $"{turno} - Primo dado: {d1}, Secondo dado: {d2} - Somma dei due dadi: {ultimoLancio}";
            OnMessaggio(testo);
            MuoviPedina(ultimoLancio);
            if (turnog1 == true)
            {
                turnog1 = false;
            }
            else
            {
                turnog1 = true;
            }
        }
    }
}
