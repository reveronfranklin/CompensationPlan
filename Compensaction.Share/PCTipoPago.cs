using System.ComponentModel.DataAnnotations;

namespace Compensaction.Share
{
    public class PCTipoPago
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(2)]
        public string TipoPago { get; set; }

        [Required]
        public string Descripcion { get; set; }

        [Required]
        public bool FlagCalcular { get; set; }

        [Required]
        public bool AplicaGerente { get; set; }

        [Required]
        public string ConceptoNominaPago { get; set; }

        [Required]
        public string ConceptoNominaDescuento { get; set; }

        public int AfectaBeneficio { get; set; }
    }

    public enum TipoPagoEnum
    {
      
        PagoManual = 1,
        ReversoChequeDevuelto = 2,
        ComisionFlat = 3,
        CumplimientoCuotaGeneral = 4,
        CantidadCuotasCumplidas = 5,
        RecibosAnticipos = 6,
        ComisionFlatGerente=7,
        CumplimientoCuotaGeneralGerente = 8,
        CantidadCuotasCumplidasGerente = 9,
        ComisionFlatClienteNuevoReactivado=10,
        ComisionFlatClienteNuevoReactivadoGerente=11,
        BonoMercaderia = 12,
        
        
        ComisionFlatCompensatoria = 13,
        CumplimientoCuotaGeneralCompensatoria = 14,
        CantidadCuotasCumplidasCompensatoria = 15,
        BonoClienteNuevoReactivado=18,
        PlusSobreprecio=19


    }
}
