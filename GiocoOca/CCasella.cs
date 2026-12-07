using System;
using System.Collections.Generic;
using System.Text;

namespace GiocoOca
{
    public class CCasella
    {

        public int Numero { get; }
        public string Azione { get; }
        public event EventHandler oca;
        public event EventHandler casa;
        public event EventHandler prigione;
        public event EventHandler labirinto;

        public event EventHandler scheletro;


        public CCasella(int numero, string azione)
        {
            this.Numero = numero;
            this.Azione = azione;
        }

        public void OnCasella()
        {
            if (this.Azione.ToLower() == "oca" || this.Azione.ToLower() == "ponte")
            {
                oca?.Invoke(this, EventArgs.Empty);
            }
            else if (this.Azione.ToLower() == "casa")
            {
                casa?.Invoke(this, EventArgs.Empty);
            }
            else if (this.Azione.ToLower() == "prigione")
            {
                prigione?.Invoke(this, EventArgs.Empty);
            }
            else if (this.Azione.ToLower() == "labirinto")
            {
                labirinto?.Invoke(this, EventArgs.Empty);
            }
            else if (this.Azione.ToLower() == "scheletro")
            {
                scheletro?.Invoke(this, EventArgs.Empty);
            }


        }

    }
}
