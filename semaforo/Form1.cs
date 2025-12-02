using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using semaforo;

namespace semaforo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnVermelho_Click(object sender, EventArgs e)
        {
            Semaforo semaforo = new Semaforo();
            semaforo.setVermelho(1);
            txtEstadoAtual.Text = semaforo.getEstado().ToString();
        }

        private void btnAmarelo_Click(object sender, EventArgs e)
        {
            Semaforo semaforo = new Semaforo();
            semaforo.setAmarelo(1);
            txtEstadoAtual.Text = semaforo.getEstado().ToString();
        }

        private void btnVerde_Click(object sender, EventArgs e)
        {
            Semaforo semaforo = new Semaforo();
            semaforo.setVerde(1);
            txtEstadoAtual.Text = semaforo.getEstado().ToString();
        }

        private void btnVermelhoRua2_Click(object sender, EventArgs e)
        {
            Semaforo semaforo = new Semaforo();
            semaforo.setVermelho(2);
            txtEstadoAtual.Text = semaforo.getEstado().ToString();
        }

        private void btnAmareloRua2_Click(object sender, EventArgs e)
        {
            Semaforo semaforo = new Semaforo();
            semaforo.setAmarelo(2);
            txtEstadoAtual.Text = semaforo.getEstado().ToString();
        }

        private void btnVerdeRua2_Click(object sender, EventArgs e)
        {
            Semaforo semaforo = new Semaforo();
            semaforo.setVerde(2);
            txtEstadoAtual.Text = semaforo.getEstado().ToString();
        }
    }
}
