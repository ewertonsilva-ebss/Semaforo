using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace semaforo
{
    internal class Semaforo
    {
        private byte estado;

        public void setVerde(int rua)
        {
            int ligarVerde = rua == 1 ? 4 : 128;
            this.estado = (byte)ligarVerde;
        }

        public void setAmarelo(int rua)
        {
            int ligarAmarelo = rua == 1 ? 2 : 64;
            this.estado = (byte)ligarAmarelo;
        }

        public void setVermelho(int rua)
        {
            int ligarVermelho = rua == 1 ? 1 : 32;
            this.estado = (byte)ligarVermelho;
        }
        
        public byte getEstado()
        {
            return this.estado;
        }

        public void getEstado(int rua)
        {

        }

        public void alterarEstado(int rua)
        {
            int reset_rua = rua == 1 ? 248 : 31;
            resetarEstado((byte)reset_rua);

        }

        public void resetarEstado(byte estado)
        {
            this.estado = estado;
        }
    }
}
