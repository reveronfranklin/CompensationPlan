using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Compensaction.Share
{
    public class PCSysFile
    {
        public int Id { get; set; }
                
        public decimal ToleranciaDesde { get; set; }

        public decimal ToleranciaHasta { get; set; }

        public decimal PorcCunplimiento { get; set; }
        public decimal PorcCunplimientoPlanAnterior { get; set; }
        
        

        public int DiasClienteNuevo { get; set; }

        public int DiasClienteReactivado { get; set; }



        public decimal UmbralOrdenesPignoradas{ get; set; }

        public int DiasPagoDoble { get; set; }

        public decimal FactorComisionFlat{ get; set; }   
        public decimal FactorCumplimientoCuotaGeneral{ get; set; }   
        public decimal FactorCantidadCuotasCumplidas{ get; set; }

        public DateTime FechaInicioPlanCompensacion { get; set; }
        
        public int DiasClienteNuevoPlanAnterior { get; set; }

        public int DiasClienteReactivadoPlanAnterior { get; set; }
        public int DiasPagoDoblePlanAnterior { get; set; }
    }

}
