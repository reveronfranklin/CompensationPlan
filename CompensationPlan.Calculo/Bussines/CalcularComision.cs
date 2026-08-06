using Compensaction.Share;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CompensationPlan.Calculo.Bussines
{
    public class CalcularComision
    {
        private readonly LocalDbContext _context;

        public CalcularComision(LocalDbContext context)
        {
            _context = context;
        }


        #region MetodosPincipales

        //***********Tabla Uno - Comision Flat ****************************************************
        public ComisionFlatView ComisionFlat(int IdSubcategoria, decimal monto,long orden,string producto,bool pagaPlanActual)
        {
            decimal Porcentaje = 0;
            decimal BsComisionDef = 0;
            ComisionFlatView comisionFlat = new ComisionFlatView();
            Porcentaje = PorcFlat(IdSubcategoria,orden,producto.Trim(),pagaPlanActual);

            BsComisionDef = (monto * Porcentaje) / 100;
            comisionFlat.Comision = BsComisionDef;
            comisionFlat.Porcentaje = Porcentaje;

            return comisionFlat;

        }

        public ComisionFlatView ComisionFlatGerente(int IdSubcategoria, decimal monto, string gerente,string producto="")
        {
            decimal Porcentaje = 0;
            decimal BsComisionDef = 0;
            ComisionFlatView comisionFlat = new ComisionFlatView();
            Porcentaje = PorcFlatGerente(IdSubcategoria, gerente);

            BsComisionDef = (monto * Porcentaje) / 100;
            comisionFlat.Comision = BsComisionDef;
            comisionFlat.Porcentaje = Porcentaje;

          
            var productoPagaPorRango = ProductoPagaPorcentajePorRango(producto.Trim());
            if (productoPagaPorRango==true)
            {
                comisionFlat.Comision = 0;
                comisionFlat.Porcentaje = 0;
            }
            
            return comisionFlat;

        }




        //***********Tabla Dos - ComisionRangoCumplimientoCuotaGeneral*****************************
        public RangoCumplimientoCuotaGeneralView ComisionCumplimientoCuotaGeneral(int Año, int Mes, string Vendedor, decimal BsComisionDef,string producto,bool pagaPlanActual)
        {


            decimal ComisionRangoCumplimientoCuotaGeneral = 0;
            decimal TotalCuota = 0;
            decimal Totalventa = 0;
            RangoCumplimientoCuotaGeneralView rangoCumplimientoCuotaGeneralView = new RangoCumplimientoCuotaGeneralView();
            List<PCCuotaVentas> pCCuotaVentas = new List<PCCuotaVentas>();
            pCCuotaVentas = _context.PCCuotaVentas.Where(c => c.Año == Año && c.Mes == Mes && c.Vendedor == Vendedor.Trim()  ).ToList();
            if (!pagaPlanActual)
            {
                TotalCuota = pCCuotaVentas.Sum(x => x.Cuota);
                Totalventa = pCCuotaVentas.Sum(x => x.Venta);
            }
            else
            {
                TotalCuota = pCCuotaVentas.Where(x=>x.LineaNegocio!=2).Sum(x => x.Cuota);
                Totalventa = pCCuotaVentas.Where(x=>x.LineaNegocio!=2).Sum(x => x.Venta);
            }
            
            /*
            pCCuotaVentas = _context.PCCuotaVentas.Where(c => c.Año == Año && c.Mes == Mes && c.Vendedor == Vendedor.Trim() && c.LineaNegocio != 2 ).ToList();
            if (pCCuotaVentas != null)
            {
                foreach (var cuota in pCCuotaVentas)
                {
                    TotalCuota = TotalCuota + cuota.Cuota;
                    Totalventa = Totalventa + cuota.Venta;
                }
            }
            */
            
            

            decimal PorcCumplimiento = 0;

            if (TotalCuota > 0)
            {
                PorcCumplimiento = (Totalventa * 100) / TotalCuota;

            }


            decimal RangoCumplimientoCuotaGeneral = 0;

            RangoCumplimientoCuotaGeneral = PorcRangoCumplimientoCuotaGeneral(PorcCumplimiento,pagaPlanActual);

            ComisionRangoCumplimientoCuotaGeneral = (BsComisionDef * RangoCumplimientoCuotaGeneral) / 100;

            rangoCumplimientoCuotaGeneralView.Porcentaje = RangoCumplimientoCuotaGeneral;
            rangoCumplimientoCuotaGeneralView.Comision = ComisionRangoCumplimientoCuotaGeneral;
            rangoCumplimientoCuotaGeneralView.TotalCuota = TotalCuota;
            rangoCumplimientoCuotaGeneralView.TotalVenta = Totalventa;
            
            var productoPagaPorRango = ProductoPagaPorcentajePorRango(producto.Trim());
            if (productoPagaPorRango==true && pagaPlanActual)
            {
                rangoCumplimientoCuotaGeneralView.Porcentaje = 0;
                rangoCumplimientoCuotaGeneralView.Comision = 0;
                rangoCumplimientoCuotaGeneralView.TotalCuota = 0;
                rangoCumplimientoCuotaGeneralView.TotalVenta = 0;
            }
            return rangoCumplimientoCuotaGeneralView;

        }

        public RangoCumplimientoCuotaGeneralView ComisionCumplimientoCuotaGeneralGerente(int Año, int Mes, string Vendedor, decimal BsComisionDef,string producto)
        {


            decimal ComisionRangoCumplimientoCuotaGeneral = 0;
            decimal TotalCuota = 0;
            decimal Totalventa = 0;
            string Supervisor = "";

            Supervisor = Gerente(Vendedor.Trim());
            RangoCumplimientoCuotaGeneralView rangoCumplimientoCuotaGeneralView = new RangoCumplimientoCuotaGeneralView();
            List<PCCuotaVentas> pCCuotaVentas = new List<PCCuotaVentas>();
            pCCuotaVentas = _context.PCCuotaVentas.Where(c => c.Año == Año && c.Mes == Mes && c.Supervisor == Supervisor.Trim() && c.LineaNegocio != 2 ).ToList();
            if (pCCuotaVentas != null)
            {
                foreach (var cuota in pCCuotaVentas)
                {
                    TotalCuota = TotalCuota + cuota.Cuota;
                    Totalventa = Totalventa + cuota.Venta;
                }
            }

            decimal PorcCumplimiento = 0;

            if (TotalCuota > 0)
            {
                PorcCumplimiento = (Totalventa * 100) / TotalCuota;

            }


            decimal RangoCumplimientoCuotaGeneral = 0;

            RangoCumplimientoCuotaGeneral = PorcRangoCumplimientoCuotaGeneralGerente(PorcCumplimiento);

            ComisionRangoCumplimientoCuotaGeneral = (BsComisionDef * RangoCumplimientoCuotaGeneral) / 100;

            rangoCumplimientoCuotaGeneralView.Porcentaje = RangoCumplimientoCuotaGeneral;
            rangoCumplimientoCuotaGeneralView.Comision = ComisionRangoCumplimientoCuotaGeneral;
            rangoCumplimientoCuotaGeneralView.TotalCuota = TotalCuota;
            rangoCumplimientoCuotaGeneralView.TotalVenta = Totalventa;
            
            var productoPagaPorRango = ProductoPagaPorcentajePorRango(producto.Trim());
            if (productoPagaPorRango==true)
            {
                rangoCumplimientoCuotaGeneralView.Porcentaje = 0;
                rangoCumplimientoCuotaGeneralView.Comision = 0;
                rangoCumplimientoCuotaGeneralView.TotalCuota = 0;
                rangoCumplimientoCuotaGeneralView.TotalVenta = 0;
            }
            
            return rangoCumplimientoCuotaGeneralView;

        }

        //***********Tabla Tres - Cantidad de Cuotas Cumplidas **** 
        public ComisionCantidadCuotasCumplidasView ComisionCantidadCuotasCumplidas(int Año, int Mes, string Vendedor, decimal BsComisionDef,string producto,bool pagaPlanActual)
        {
            decimal Comision = 0;
            decimal Porcentaje = 0;
            int CantidadCuotasCumplidas = 0;
            decimal cumplimiento = 0;

            PCSysFile pCSysfile = new PCSysFile();
            pCSysfile = _context.PCSysfile.FirstOrDefault();

            if (pagaPlanActual)
            {
                cumplimiento = pCSysfile.PorcCunplimiento;
            }
            else
            {
                cumplimiento = pCSysfile.PorcCunplimientoPlanAnterior;
            }
            
            ComisionCantidadCuotasCumplidasView comisionCantidadCuotasCumplidasView = new ComisionCantidadCuotasCumplidasView();
            List<PCCuotaVentas> pCCuotaVentas = new List<PCCuotaVentas>();

            PCPorcCantidadCategoriasCubiertas pCPorcCantidadCategoriasCubiertas = new PCPorcCantidadCategoriasCubiertas();
            if (!pagaPlanActual)
            {
                pCCuotaVentas = _context.PCCuotaVentas.Where(c => c.Año == Año && c.Mes == Mes && c.Vendedor == Vendedor && c.PorcCumplimiento >= cumplimiento ).ToList();

            }
            else
            {
                pCCuotaVentas = _context.PCCuotaVentas.Where(c => c.Año == Año && c.Mes == Mes && c.Vendedor == Vendedor && c.PorcCumplimiento >= cumplimiento && c.LineaNegocio != 2 ).ToList();

            }
          
            
            if (pCCuotaVentas != null)
            {
                CantidadCuotasCumplidas = pCCuotaVentas.Count;
                pCPorcCantidadCategoriasCubiertas = _context.PCPorcCantidadCategoriasCubiertas.Where(c => c.Cantidad <= CantidadCuotasCumplidas).OrderByDescending(c => c.Cantidad).FirstOrDefault();
                if (pCPorcCantidadCategoriasCubiertas != null)
                {
                    if (pagaPlanActual)
                    {
                        Comision = (BsComisionDef * pCPorcCantidadCategoriasCubiertas.Porcentaje) / 100;
                        Porcentaje = pCPorcCantidadCategoriasCubiertas.Porcentaje;
                    }
                    else
                    {
                        Comision = (BsComisionDef * pCPorcCantidadCategoriasCubiertas.PorcentajePlanAnterior) / 100;
                        Porcentaje = pCPorcCantidadCategoriasCubiertas.PorcentajePlanAnterior;
                    }
                  
                }
            }

            comisionCantidadCuotasCumplidasView.Comision = Comision;
            comisionCantidadCuotasCumplidasView.Porcentaje = Porcentaje;
            comisionCantidadCuotasCumplidasView.CantidadCuotasCumplidas = CantidadCuotasCumplidas;


            var productoPagaPorRango = ProductoPagaPorcentajePorRango(producto.Trim());
            if (productoPagaPorRango==true && pagaPlanActual)
            {
                comisionCantidadCuotasCumplidasView.Comision = 0;
                comisionCantidadCuotasCumplidasView.Porcentaje = 0;
                comisionCantidadCuotasCumplidasView.CantidadCuotasCumplidas = 0;
            }
            
            return comisionCantidadCuotasCumplidasView;



        }

        public ComisionCantidadCuotasCumplidasView ComisionCantidadCuotasCumplidasGerente(int Año, int Mes, string Vendedor, decimal BsComisionDef,string producto)
        {
            decimal Comision = 0;
            decimal Porcentaje = 0;
            int CantidadCuotasCumplidas = 0;
            decimal cumplimiento = 0;

            PCSysFile pCSysfile = new PCSysFile();
            pCSysfile = _context.PCSysfile.FirstOrDefault();
            cumplimiento = pCSysfile.PorcCunplimiento;

            string Supervisor = "";
            ComisionCantidadCuotasCumplidasView comisionCantidadCuotasCumplidasView = new ComisionCantidadCuotasCumplidasView();
            List<PCCuotaVentasGerente> pCCuotaVentas = new List<PCCuotaVentasGerente>();

            PCPorcCantidadCategoriasCubiertas pCPorcCantidadCategoriasCubiertas = new PCPorcCantidadCategoriasCubiertas();
            Supervisor = Gerente(Vendedor.Trim());
            pCCuotaVentas = _context.PCCuotaVentasGerente.Where(c => c.Año == Año && c.Mes == Mes && c.Gerente == Supervisor && c.PorcCumplimiento >= cumplimiento ).ToList();
            if (pCCuotaVentas != null)
            {
                CantidadCuotasCumplidas = pCCuotaVentas.Count;
                pCPorcCantidadCategoriasCubiertas = _context.PCPorcCantidadCategoriasCubiertas.Where(c => c.Cantidad <= CantidadCuotasCumplidas).OrderByDescending(c => c.Cantidad).FirstOrDefault();
                if (pCPorcCantidadCategoriasCubiertas != null)
                {
                    Comision = (BsComisionDef * pCPorcCantidadCategoriasCubiertas.PorcentajeGerente) / 100;
                    Porcentaje = pCPorcCantidadCategoriasCubiertas.PorcentajeGerente;
                }
            }

            comisionCantidadCuotasCumplidasView.Comision = Comision;
            comisionCantidadCuotasCumplidasView.Porcentaje = Porcentaje;
            comisionCantidadCuotasCumplidasView.CantidadCuotasCumplidas = CantidadCuotasCumplidas;

            var productoPagaPorRango = ProductoPagaPorcentajePorRango(producto.Trim());
            if (productoPagaPorRango==true)
            {
                comisionCantidadCuotasCumplidasView.Comision = 0;
                comisionCantidadCuotasCumplidasView.Porcentaje = 0;
                comisionCantidadCuotasCumplidasView.CantidadCuotasCumplidas = 0;
            }
            

            return comisionCantidadCuotasCumplidasView;



        }

        //*****************Calcula Bonificacion compensatoria
        public PagoCompensatorioView CalculaPagoCompensatorio(decimal factor, decimal BsComisionDef,decimal porcDef)
        {
            
            PagoCompensatorioView result = new PagoCompensatorioView();
            decimal Comision = 0;
            decimal Porcentaje = 0;
            if (BsComisionDef==0)
            {
                result.Comision = 0;
                result.Porcentaje= 0;
                result.Factor = 0;
                return result;
            }
           
            
            
        
           
            Comision = (BsComisionDef / factor) - BsComisionDef;
            Porcentaje = (Comision/BsComisionDef) *100;
            result.Comision = Comision;
            result.Porcentaje= Porcentaje;
            result.Factor = factor;


            return result;



            
            
            
        }

        //*************Calculo comision SobrePrecio***************
        public ComisionSobrePrecioView CalculaComisionSobrePrecio(decimal factor, decimal montoReal,decimal concesion)
        {
            
            ComisionSobrePrecioView result = new ComisionSobrePrecioView();
            decimal Comision = 0;
            decimal Porcentaje = 0;
            if (montoReal==0 || factor==0 || concesion>0)
            {
                result.Comision = 0;
                result.Porcentaje= 0;
                result.Concesion = 0;
                return result;
            }


            concesion = concesion * -1;


            decimal sobreprecio = 0;

            var concesionMas1 = (concesion / 100) + 1;
            var  basesinsobreprecio = montoReal / concesionMas1;
            
            sobreprecio =montoReal-basesinsobreprecio;
            Comision = (sobreprecio * factor)/100 ;
            Porcentaje = (Comision/sobreprecio) *100;
         
                result.Comision = Comision;
                result.Porcentaje= Porcentaje;
                result.Concesion = concesion;
                result.Sobreprecio = sobreprecio;
           


            return result;



            
            
            
        }


        public bool PagaPlanActual(DateTime fechaOrden,DateTime fechaInicioPlanCompensacion)
        {
            bool result=fechaOrden >= fechaInicioPlanCompensacion;

            return result;

        }
        
        
        //************Calcula Recibo Por id de Tabla ****************************************************
        public async Task CalcularRecibo(decimal IdTabla)
        {

            PCSysFile pCSysfile = new PCSysFile();
            pCSysfile =  _context.PCSysfile.FirstOrDefault();

            int idSubcategoria = 0;
            PCComisionesTemporal pCComisionesTemporal = new PCComisionesTemporal();
            PCTipoPago pCTipoPago = new PCTipoPago();



            pCComisionesTemporal =  _context.PCComisionesTemporal.Where(x=>x.Id==IdTabla).FirstOrDefault();
            if (pCComisionesTemporal != null)
            {
               
                
                DateTime fechaOrden;
                if (pCComisionesTemporal.Orden > 0)
                {
                    fechaOrden = (DateTime)GetfechaOrden(pCComisionesTemporal.Orden.ToString());
                    if (fechaOrden==null)
                    {
                        fechaOrden = (DateTime)pCComisionesTemporal.FechaIngreso;
                    }
                }
                else
                {
                    fechaOrden = (DateTime)pCComisionesTemporal.FechaIngreso;

                }

                var pagaPlanActual = PagaPlanActual(fechaOrden, pCSysfile.FechaInicioPlanCompensacion);   
                
                var productoPagaPorRango = ProductoPagaPorcentajePorRango(pCComisionesTemporal.Producto.Trim());
                bool clientePagaComisionDoble = false;
                if (pCComisionesTemporal.Orden>0)
                {
                    clientePagaComisionDoble= ClientePagaComisionDoble(pCComisionesTemporal.IdCliente, (DateTime)fechaOrden,pagaPlanActual);
                  
                    if (productoPagaPorRango==true && pagaPlanActual==true)
                    {
                        clientePagaComisionDoble = false;
                    }
                    
                }
                pCComisionesTemporal.FechaOrden = fechaOrden;
              

                pCTipoPago = _context.PCTipoPago.Where(t => t.Id == pCComisionesTemporal.IdTipoPago).FirstOrDefault();
                if (pCTipoPago.FlagCalcular)
                {

                    var añoMesOrden = AñoOrden(pCComisionesTemporal.Orden.ToString(),(DateTime) pCComisionesTemporal.FechaIngreso);

                    idSubcategoria = SubcategoriaProducto(pCComisionesTemporal.Producto.Trim());
                    //Comision Flat vendedor
                    var comisionFlat = ComisionFlat(idSubcategoria, (decimal)pCComisionesTemporal.MontoReal,(long)pCComisionesTemporal.Orden,pCComisionesTemporal.Producto.Trim(),pagaPlanActual);

                 
                    var historicoComisionFlat = GetHistorico(pCComisionesTemporal.Transaccion, (decimal)pCComisionesTemporal.Documento, (short)pCComisionesTemporal.Linea, pCComisionesTemporal.Producto, (long)pCComisionesTemporal.Orden, 3);
                    if (historicoComisionFlat != null)
                    {
                        var totalpagado= GetToTalPagadoHistorico(pCComisionesTemporal.Transaccion, (decimal)pCComisionesTemporal.Documento, (short)pCComisionesTemporal.Linea, pCComisionesTemporal.Producto, (long)pCComisionesTemporal.Orden, 3);

                        comisionFlat.Comision = totalpagado;
                    }
                   

                    pCComisionesTemporal.BsComision = comisionFlat.Comision;
                    pCComisionesTemporal.PorcFlat = comisionFlat.Porcentaje;
                    if (clientePagaComisionDoble)
                    {
                        pCComisionesTemporal.BsComisionNuevoReactivado = comisionFlat.Comision;
                    }

                    //********** Plus SobrePrecio ************
                    decimal concesion = GetConcesion((long)pCComisionesTemporal.Orden);
                    decimal factorConcesion = GetFactorConcesion(concesion);
                    
                    pCComisionesTemporal.Concesion = concesion;

                    
                    pCComisionesTemporal.ComisionPlusSobrePrecio =0;
                    pCComisionesTemporal.FactorPlusSobrePrecio = 0;
                    pCComisionesTemporal.PorcentajePlusSobrePrecio =0;
                    pCComisionesTemporal.Sobreprecio = 0;
                    if (pagaPlanActual  && !productoPagaPorRango)
                    {
                        var plusSobreprecio = CalculaComisionSobrePrecio(factorConcesion, (decimal)pCComisionesTemporal.MontoReal, concesion);
                        pCComisionesTemporal.ComisionPlusSobrePrecio = plusSobreprecio.Comision;
                        pCComisionesTemporal.FactorPlusSobrePrecio = factorConcesion;
                        pCComisionesTemporal.PorcentajePlusSobrePrecio = plusSobreprecio.Porcentaje;
                        pCComisionesTemporal.Sobreprecio = plusSobreprecio.Sobreprecio;
                      
                    }


                 
                    pCComisionesTemporal.ComisionCompensatorioComisionFlat = 0;
                    pCComisionesTemporal.PorcCompensatorioComisionFlat =0;
                    pCComisionesTemporal.FactorComisionFlat =0;
                    if (pagaPlanActual  && !productoPagaPorRango)
                    {
                        //Comision Flat vendedor Compensatoria
                        var flatCompensatoria = CalculaPagoCompensatorio(pCSysfile.FactorComisionFlat,
                           (decimal) pCComisionesTemporal.BsComision, comisionFlat.Porcentaje);
                        pCComisionesTemporal.ComisionCompensatorioComisionFlat = flatCompensatoria.Comision;
                        pCComisionesTemporal.PorcCompensatorioComisionFlat = flatCompensatoria.Porcentaje;
                        pCComisionesTemporal.FactorComisionFlat = flatCompensatoria.Factor;
                    }
                   
                    
                    
                    
                    //Cumplimiento Cuota General Vendedor
                    var comisionCumplimientoCuotaGeneral = ComisionCumplimientoCuotaGeneral(añoMesOrden.Año, añoMesOrden.Mes, pCComisionesTemporal.IdVendedor.Trim(),(decimal) pCComisionesTemporal.BsComision, pCComisionesTemporal.Producto.Trim(),pagaPlanActual);
                    pCComisionesTemporal.ComisionRangoCumplimientoCuotaGeneral = comisionCumplimientoCuotaGeneral.Comision;
                    pCComisionesTemporal.PorcRangoCumplimientoCuotaGeneral = comisionCumplimientoCuotaGeneral.Porcentaje;
                    pCComisionesTemporal.TotalCuotaMes = comisionCumplimientoCuotaGeneral.TotalCuota;
                    pCComisionesTemporal.TotalVentasMes = comisionCumplimientoCuotaGeneral.TotalVenta;
                    
                    //Cumplimiento Cuota General Vendedor Compensatoria
                    if (pagaPlanActual && !productoPagaPorRango)
                    {
                        var comisionCumplimientoCuotaGeneralCompensatoria = CalculaPagoCompensatorio(pCSysfile.FactorCumplimientoCuotaGeneral,
                            (decimal)pCComisionesTemporal.ComisionRangoCumplimientoCuotaGeneral, (decimal)pCComisionesTemporal.PorcRangoCumplimientoCuotaGeneral);
                        pCComisionesTemporal.ComisionCompensatorioCumplimientoCuotaGeneral = comisionCumplimientoCuotaGeneralCompensatoria.Comision;
                        pCComisionesTemporal.PorcCompensatorioCumplimientoCuotaGeneral = comisionCumplimientoCuotaGeneralCompensatoria.Porcentaje;
                        pCComisionesTemporal.FactorCumplimientoCuotaGeneral = comisionCumplimientoCuotaGeneralCompensatoria.Factor;

                    }
                   
                    
                    //Cantidad Cuotas Cumplidas Vendedor
                    var comisionCantidadCuotasCumplidas = ComisionCantidadCuotasCumplidas(añoMesOrden.Año, añoMesOrden.Mes, pCComisionesTemporal.IdVendedor, (decimal)pCComisionesTemporal.BsComision,pCComisionesTemporal.Producto.Trim(),pagaPlanActual);
                    
                    pCComisionesTemporal.PorcCantidadCuotasCumplidas = comisionCantidadCuotasCumplidas.Porcentaje;
                    pCComisionesTemporal.ComisionCantidadCuotasCumplidas = comisionCantidadCuotasCumplidas.Comision;
                    pCComisionesTemporal.CantidadCuotasCumplidas = comisionCantidadCuotasCumplidas.CantidadCuotasCumplidas;

                    //Cantidad Cuotas Cumplidas Vendedor Compensatoria
                    if (pagaPlanActual)
                    {
                        var comisionCantidadCuotasCumplidasCompensatoria = CalculaPagoCompensatorio(pCSysfile.FactorCantidadCuotasCumplidas,
                            (decimal)pCComisionesTemporal.ComisionCantidadCuotasCumplidas,  (decimal)pCComisionesTemporal.PorcCantidadCuotasCumplidas);
                        pCComisionesTemporal.ComisionCompensatorioCantidadCuotasCumplidas  = comisionCantidadCuotasCumplidasCompensatoria.Comision;
                        pCComisionesTemporal.PorcCompensatorioCantidadCuotasCumplidas = comisionCantidadCuotasCumplidasCompensatoria.Porcentaje;
                        pCComisionesTemporal.FactorCantidadCuotasCumplidas = comisionCantidadCuotasCumplidasCompensatoria.Factor;

                    }
                  
                    
                    
                    //Comision Flat Gerente
                    /*var comisionFlatGerente = ComisionFlatGerente(idSubcategoria, pCComisionesTemporal.MontoReal, Gerente(pCComisionesTemporal.IdVendedor));
                    pCComisionesTemporal.BsComisionGrte = comisionFlatGerente.Comision;
                    pCComisionesTemporal.PorcFlatGerente = comisionFlatGerente.Porcentaje;
                    if (clientePagaComisionDoble)
                    {
                        pCComisionesTemporal.BsComisionNuevoReactivadoGerente = comisionFlatGerente.Comision;
                    }*/

                 

                    //Cumplimiento Cuota General Gerente
                    /*var comisionCumplimientoCuotaGeneralGerente = ComisionCumplimientoCuotaGeneralGerente(añoMesOrden.Año, añoMesOrden.Mes, pCComisionesTemporal.IdVendedor.Trim(), pCComisionesTemporal.BsComisionGrte,pCComisionesTemporal.Producto.Trim());
                    pCComisionesTemporal.ComisionRangoCumplimientoCuotaGeneralGerente = comisionCumplimientoCuotaGeneralGerente.Comision;
                    pCComisionesTemporal.PorcRangoCumplimientoCuotaGeneralGerente = comisionCumplimientoCuotaGeneralGerente.Porcentaje;
                    pCComisionesTemporal.TotalCuotaMesGerente = comisionCumplimientoCuotaGeneralGerente.TotalCuota;
                    pCComisionesTemporal.TotalVentasMesGerente = comisionCumplimientoCuotaGeneralGerente.TotalVenta;
                    */


                   
                    //Cantidad Cuotas Cumplidas Gerente
                    /*var comisionCantidadCuotasCumplidasGerente = ComisionCantidadCuotasCumplidasGerente(añoMesOrden.Año, añoMesOrden.Mes, pCComisionesTemporal.IdVendedor, pCComisionesTemporal.BsComisionGrte,pCComisionesTemporal.Producto.Trim());
                    pCComisionesTemporal.PorcCantidadCuotasCumplidasGerente = comisionCantidadCuotasCumplidasGerente.Porcentaje;
                    pCComisionesTemporal.ComisionCantidadCuotasCumplidasGerente = comisionCantidadCuotasCumplidasGerente.Comision;
                    pCComisionesTemporal.CantidadCuotasCumplidasGerente = comisionCantidadCuotasCumplidasGerente.CantidadCuotasCumplidas;
                    */


                    _context.Entry(pCComisionesTemporal).State = EntityState.Modified;
                    _context.SaveChanges();
                }
                CreaDetalleTemporal(pCComisionesTemporal,pagaPlanActual);
            }

            

        }


        //********************Cierre del Periodo******************************

        public void Cierre()
        {
            var procesoCierre = _context.PCProceso.FirstOrDefault();
            if (procesoCierre == null)
            {
                throw new InvalidOperationException("No existe el proceso de compensación a cerrar.");
            }

            _context.Database.ExecuteSqlCommand(
                "sp_CompensationPlan_CloseLegacyPeriod @p0, @p1, @p2",
                procesoCierre.Id,
                procesoCierre.UsuarioRegistro ?? "SYSTEM",
                Guid.NewGuid());
            return;

#pragma warning disable CS0162 // Flujo legacy conservado temporalmente como referencia de compatibilidad.
            List<PCTemporal> pCTemporal = new List<PCTemporal>();
            PCHistorico pCHistorico = new PCHistorico();
            PCTipoPago pCTipoPago = new PCTipoPago();
            var proceso = _context.PCProceso.FirstOrDefault();
            if (proceso != null)
            {

                pCTemporal = _context.PCTemporal.ToList();
                if (pCTemporal != null)
                {
                    int cant = 1;
                    foreach (var item in pCTemporal.Where(t=>t.Transaccion=="PM" || t.Transaccion=="PN"))
                    {
                        //pCHistorico.Id = Guid.NewGuid().ToString();
                        //pCHistorico.IdCliente = item.IdCliente;
                        //pCHistorico.Transaccion = item.Transaccion;
                        //pCHistorico.Documento = item.Documento;
                        //pCHistorico.Linea = item.Linea;
                        //pCHistorico.IdVendedor = item.IdVendedor;
                        //pCHistorico.Orden = item.Orden;
                        //pCHistorico.Producto = item.Producto;
                        //pCHistorico.MontoReal = item.MontoReal;
                        //pCHistorico.BsComision = item.BsComision;
                        //pCHistorico.PorcFlat = item.PorcFlat;
                        //pCHistorico.TotalVentasMes = item.TotalVentasMes;
                        //pCHistorico.TotalCuotaMes = item.TotalCuotaMes;
                        //pCHistorico.IdTipoPago = item.IdTipoPago;
                        //pCHistorico.CantidadCuotasCumplidas = item.CantidadCuotasCumplidas;
                        //pCHistorico.PeriodoDesde = item.PeriodoDesde;
                        //pCHistorico.PeriodoHasta = item.PeriodoHasta;
                        //pCHistorico.ComisionRangoCumplimientoCuotaGeneral = item.ComisionRangoCumplimientoCuotaGeneral;
                        //pCHistorico.PorcRangoCumplimientoCuotaGeneral = item.PorcRangoCumplimientoCuotaGeneral;
                        //pCHistorico.PorcCantidadCuotasCumplidas = item.PorcCantidadCuotasCumplidas;
                        //pCHistorico.ComisionCantidadCuotasCumplidas = item.ComisionCantidadCuotasCumplidas;
                        //pCHistorico.FechaRegistro = DateTime.UtcNow;
                        //pCHistorico.DescripcionTipoPago = item.DescripcionTipoPago;
                        //pCHistorico.MontoString = ToCurrencyString(item.BsComision);
                        //pCHistorico.OrdenString = item.Orden.ToString();
                        //pCHistorico.DocumentoString = item.Documento.ToString();
                        //pCHistorico.MontoRealString = ToCurrencyString(item.MontoReal);
                        //pCHistorico.IdPeriodo = item.IdPeriodo;

                        //pCTipoPago = _context.PCTipoPago.Find(item.IdTipoPago);
                        //if (pCTipoPago!=null)
                        //{
                        //    if (pCHistorico.BsComision>0)
                        //    {
                        //        pCHistorico.ConceptoNomina = pCTipoPago.ConceptoNominaPago;
                        //    }
                        //    if (pCHistorico.BsComision < 0)
                        //    {
                        //        pCHistorico.ConceptoNomina = pCTipoPago.ConceptoNominaDescuento;

                        //    }

                        //}


                        //_context.PCHistorico.Add(pCHistorico);

               

                        //Console.WriteLine($"Cerrando el reg Nro:{item.Id}");

                        //_context.SaveChanges();


                        proceso.RegistrosCerrados = cant++;
                        _context.SaveChanges();
                        //***** Marca el Pago Manual
                        if (item.Transaccion == "PM" || item.Transaccion == "PN" )
                        {
                            MarcaPagosManuales(item);
                        }



                    }

                }
            
                _context.Database.ExecuteSqlCommand("PCPaseTemporalHistorico @p0", "");
                _context.Database.ExecuteSqlCommand("PCSpResumenComisionHistorico @p0", proceso.IdPeriodo);
                _context.Database.ExecuteSqlCommand("PCLimpiaTemporal @p0", "");
            }
#pragma warning restore CS0162


           
             
        }


        #endregion


        #region MetodosAuxiliares
        public void extraerDatos(string desde, string hasta, string usuario)
        {

            try
            {
                _context.Database.ExecuteSqlCommand("PCPaNpcETL_CXC_Comisiones @p0, @p1,@p2", desde, hasta, usuario);
                _context.Database.ExecuteSqlCommand("PaNpcETL_CXC_ComisionesUpdateTipoPagoMercaderia @p0, @p1,@p2", desde, hasta, usuario);
          
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        

        }
        
        public void LimpiaMercaderia(string desde, string hasta, string usuario)
        {

            try
            {
                _context.Database.ExecuteSqlCommand("PaNpcETL_CXC_ComisionesUpdateTipoPagoMercaderia @p0, @p1,@p2", desde, hasta, usuario);

                _context.Database.ExecuteSqlCommand("PaNpcETL_CXC_ComisionesLimpiaAceleradoresMercaderia @p0, @p1,@p2", desde, hasta, usuario);
              
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        

        }
        
        

        
        
        public void MarcaPagosManuales(PCTemporal pCTemporal)
        {

            WSMY685 pagoManual = new WSMY685();
            pagoManual = _context.WSMY685.Where(p => p.IdPago == pCTemporal.Documento).FirstOrDefault();
            if (pagoManual != null)
            {
                pagoManual.FlagPagado = true;
                pagoManual.FechaPagado = DateTime.UtcNow;
                _context.Entry(pagoManual).State = EntityState.Modified;
                _context.SaveChanges();
            }

        }

        public decimal GetFactorConcesion(decimal concesion)
        {
            decimal result=0;
            PcRangosFactorConcesion factorConcesion = new PcRangosFactorConcesion();
            
            //factorConcesion = _context.PcRangosFactorConcesion.Where(p => concesion < p.Desde).OrderBy(x=> x.Desde).FirstOrDefault();

            factorConcesion = _context.PcRangosFactorConcesion
                .Where(x => (concesion >= x.Desde && concesion <= x.Hasta) || (concesion >= x.Hasta && concesion <= x.Desde)).FirstOrDefault();
            
            if (factorConcesion != null)
            {
                result = factorConcesion.Porcentaje;
            }
            return result;

        }
        
        public decimal GetConcesion(long orden)
        {
            decimal result=0;
            try
            {
                _context.Database.ExecuteSqlCommand("PCAñoOrden @p0", orden);

                PCAñoMesOrden pCAñoMesOrden = new PCAñoMesOrden();
                pCAñoMesOrden = _context.PCAñoMesOrden.Where(v => v.Orden == orden.ToString()).FirstOrDefault();
                if (pCAñoMesOrden != null)
                {
                    result = pCAñoMesOrden.Concesion;
                }
                return result;

            }
            catch (Exception)
            {

                return result;
            }
           
        }

        public void CreaDetalleTemporalPotTipoPago(PCComisionesTemporal pCComisionesTemporal, int tipoPago,decimal bsComision,decimal montoRecibo,decimal concesion)
        {
         
            var proceso = _context.PCProceso.FirstOrDefault();

            string[] _desde = proceso.PeriodoDesde.Split("/");
            string diadesde = "00" + _desde[0];
            string mesdesde = "00" + _desde[1]; ;
            string añodesde = _desde[2];
            string periodoDesde = $"{Right(mesdesde, 2)}/{Right(diadesde, 2)}/{añodesde}";

            string[] _hasta = proceso.PeriodoHasta.Split("/");
            string diahasta = "00" + _hasta[0];
            string meshasta = "00" + _hasta[1];
            string añodhasta = _hasta[2];
            string periodoHasta = $"{Right(meshasta, 2)}/{Right(diahasta, 2)}/{añodhasta}";
            
            
            PCTemporal pCTemporal = new PCTemporal();
            pCTemporal.Id = Guid.NewGuid().ToString();
            pCTemporal.IdCliente = pCComisionesTemporal.IdCliente;
            pCTemporal.Transaccion = pCComisionesTemporal.Transaccion;
            pCTemporal.Documento = (decimal)pCComisionesTemporal.Documento;
            pCTemporal.Linea = (short)pCComisionesTemporal.Linea;
            pCTemporal.IdVendedor = pCComisionesTemporal.IdVendedor;
            pCTemporal.Orden = (long)pCComisionesTemporal.Orden;
            pCTemporal.Producto = pCComisionesTemporal.Producto;
            pCTemporal.MontoReal = (decimal)pCComisionesTemporal.MontoReal;
            pCTemporal.BsComision = bsComision;
            pCTemporal.Porcentaje = pCComisionesTemporal.Porcentaje;
            pCTemporal.Concesion = concesion;
            pCTemporal.PorcFlat = (decimal)pCComisionesTemporal.PorcFlat;
            pCTemporal.TotalVentasMes = (decimal)pCComisionesTemporal.TotalVentasMes;
            pCTemporal.TotalCuotaMes = (decimal)pCComisionesTemporal.TotalCuotaMes;
                
            pCTemporal.PeriodoDesde = periodoDesde;
            pCTemporal.PeriodoHasta = periodoHasta;
            pCTemporal.ComisionRangoCumplimientoCuotaGeneral = 0;
            pCTemporal.PorcRangoCumplimientoCuotaGeneral = 0;
            pCTemporal.CantidadCuotasCumplidas = 0;
            pCTemporal.PorcCantidadCuotasCumplidas = 0;
            pCTemporal.ComisionCantidadCuotasCumplidas = 0;
            pCTemporal.FechaRegistro = DateTime.UtcNow;
            pCTemporal.DescripcionTipoPago = GetDesripcionTipoPago(tipoPago);
            pCTemporal.MontoString = ToCurrencyString(bsComision);
            pCTemporal.OrdenString = pCComisionesTemporal.Orden.ToString();
            pCTemporal.DocumentoString = pCComisionesTemporal.Documento.ToString();
            pCTemporal.MontoRealString = ToCurrencyString((decimal)pCComisionesTemporal.MontoReal);
            pCTemporal.IdTipoPago = tipoPago;
            pCTemporal.IdPeriodo = proceso.IdPeriodo;
            pCTemporal.FechaOrden = pCComisionesTemporal.FechaOrden;
            pCTemporal.Concesion = pCComisionesTemporal.Concesion;
            pCTemporal.MontoRecibo = montoRecibo;
            var  pCTipoPago = _context.PCTipoPago.Where(t => t.Id == pCTemporal.IdTipoPago).FirstOrDefault();
            if (pCTipoPago != null)
            {
                pCTemporal.AfectaBeneficio = pCTipoPago.AfectaBeneficio;
            }
            if (!ExisteHistorico(pCTemporal))
            {
                _context.PCTemporal.Add(pCTemporal);
            }
            _context.SaveChanges();
            
        }
        
        public void CreaDetalleTemporal(PCComisionesTemporal pCComisionesTemporal,bool pagaPlanActual)
        {
            //Pago Manual
            PCTemporal pCTemporalPM = new PCTemporal();
            
            //Comision Flat
            PCTemporal pCTemporalCF = new PCTemporal();
            
            //Comision Flat Compensatoria
            PCTemporal pCTemporalFlatCompensatoria = new PCTemporal();
            
            
            //Cumplimiento Cuota General
            PCTemporal pCTemporalCC = new PCTemporal();
            
            //Cumplimiento Cuota General Compensatoria
            PCTemporal pCTemporalCuotaGeneralCompensatoria = new PCTemporal();
            
            
            //Cantidad Cuotas Cumplidas
            PCTemporal pCTemporalCA = new PCTemporal();
            
            //Cantidad Cuotas Cumplidas Compensatorias
            PCTemporal pCTemporalCantidadCuotasCumplidasCompensatorias = new PCTemporal();


            
            
            
            //Comision Flat Cliente Nuevo
            PCTemporal pCTemporalCFNuevo = new PCTemporal();
            
            //Comision SobrePrecio
            PCTemporal pCTemporalSobreprecio = new PCTemporal();
          
          
          
            //Comision Flat Gerente
            //PCTemporal pCTemporalFG = new PCTemporal();
            //Comision Flat Gerente Cliente Nevo
            //PCTemporal pCTemporalFGNuevo = new PCTemporal();
            //Cumplimiento Cuota General Gerente
            //PCTemporal pCTemporalCG = new PCTemporal();
            //CantidadCuotasCumplidasGerente
            //PCTemporal pCTemporalCB = new PCTemporal();

            PCTemporal pCTemporal = new PCTemporal();
            PCTipoPago pCTipoPago = new PCTipoPago();
            PCTemporal apagar = new PCTemporal();

         

            var proceso = _context.PCProceso.FirstOrDefault();

            string[] _desde = proceso.PeriodoDesde.Split("/");
            string diadesde = "00" + _desde[0];
            string mesdesde = "00" + _desde[1]; ;
            string añodesde = _desde[2];
            string periodoDesde = $"{Right(mesdesde, 2)}/{Right(diadesde, 2)}/{añodesde}";

            string[] _hasta = proceso.PeriodoHasta.Split("/");
            string diahasta = "00" + _hasta[0];
            string meshasta = "00" + _hasta[1];
            string añodhasta = _hasta[2];
            string periodoHasta = $"{Right(meshasta, 2)}/{Right(diahasta, 2)}/{añodhasta}";
            DateTime fechaOrden;
            if (pCComisionesTemporal.Orden>0)
            {
                fechaOrden = (DateTime)GetfechaOrden(pCComisionesTemporal.Orden.ToString());
            }
            else
            {
                fechaOrden = (DateTime)pCComisionesTemporal.FechaIngreso;

            }
          
            bool clientePagaComisionDoble = ClientePagaComisionDoble(pCComisionesTemporal.IdCliente, fechaOrden,pagaPlanActual);

            bool ordenPignorada = OrdenPignorada(pCComisionesTemporal.Orden.ToString());
            var productoPagaPorRango = ProductoPagaPorcentajePorRango(pCComisionesTemporal.Producto.Trim());

            pCTipoPago = _context.PCTipoPago.Where(t => t.Id == pCComisionesTemporal.IdTipoPago).FirstOrDefault();
            if (pCTipoPago.FlagCalcular)
            {


                /*ComisionFlat = 3,
                CumplimientoCuotaGeneral = 4,
                CantidadCuotasCumplidas = 5,
                RecibosAnticipos = 6,
                ComisionFlatGerente = 7,
                CumplimientoCuotaGeneralGerente = 8,
                CantidadCuotasCumplidasGerente = 9,
                ComisionFlatClienteNuevoReactivado = 10,
                ComisionFlatClienteNuevoReactivadoGerente = 11,
                ComisionFlatCompensatoria = 13,
                CumplimientoCuotaGeneralCompensatoria = 14,
                CantidadCuotasCumplidasCompensatoria = 15,
                
                */

                //Se Crea Registro de Comision Flat (TipoPagoEnum.ComisionFlat=3)
                pCTemporalCF.Id = Guid.NewGuid().ToString();
                pCTemporalCF.IdCliente = pCComisionesTemporal.IdCliente;
                pCTemporalCF.Transaccion = pCComisionesTemporal.Transaccion;
                pCTemporalCF.Documento = (decimal)pCComisionesTemporal.Documento;
                pCTemporalCF.Linea = (short)pCComisionesTemporal.Linea;
                pCTemporalCF.IdVendedor = pCComisionesTemporal.IdVendedor;
                pCTemporalCF.Orden = (long)pCComisionesTemporal.Orden;
                pCTemporalCF.Producto = pCComisionesTemporal.Producto;
                pCTemporalCF.MontoReal = (decimal)pCComisionesTemporal.MontoReal;
                pCTemporalCF.MontoRecibo = (decimal)pCComisionesTemporal.MontoReal;
                pCTemporalCF.BsComision = (decimal)pCComisionesTemporal.BsComision;
                pCTemporalCF.PorcFlat = (decimal)pCComisionesTemporal.PorcFlat;
                pCTemporalCF.Porcentaje = pCComisionesTemporal.PorcFlat;
                pCTemporalCF.TotalVentasMes = (decimal)pCComisionesTemporal.TotalVentasMes;
                pCTemporalCF.TotalCuotaMes = (decimal)pCComisionesTemporal.TotalCuotaMes;
                pCTemporalCF.FechaOrden = pCComisionesTemporal.FechaOrden;
                pCTemporalCF.Concesion = pCComisionesTemporal.Concesion;
                pCTemporalCF.PeriodoDesde = periodoDesde;
                pCTemporalCF.PeriodoHasta = periodoHasta;
                pCTemporalCF.ComisionRangoCumplimientoCuotaGeneral = 0;
                pCTemporalCF.PorcRangoCumplimientoCuotaGeneral = 0;
                pCTemporalCF.CantidadCuotasCumplidas = 0;
                pCTemporalCF.PorcCantidadCuotasCumplidas = 0;
                pCTemporalCF.ComisionCantidadCuotasCumplidas = 0;
                pCTemporalCF.FechaRegistro = DateTime.UtcNow;
                if (productoPagaPorRango && pagaPlanActual)
                {
                   
                    pCTemporalCF.IdTipoPago = (int)TipoPagoEnum.BonoMercaderia;
                    pCTemporalCF.DescripcionTipoPago = GetDesripcionTipoPago((int)TipoPagoEnum.BonoMercaderia);
                    pCTemporalCF.AfectaBeneficio = 0;
                }
                else
                {
                    pCTemporalCF.IdTipoPago = (int)TipoPagoEnum.ComisionFlat;
                    pCTemporalCF.DescripcionTipoPago = GetDesripcionTipoPago((int)TipoPagoEnum.ComisionFlat);
                    pCTemporalCF.AfectaBeneficio = 1;
                }
               
                
                
                pCTemporalCF.MontoString = ToCurrencyString(pCTemporalCF.BsComision);
                pCTemporalCF.OrdenString = pCTemporalCF.Orden.ToString();
                pCTemporalCF.DocumentoString = pCTemporalCF.Documento.ToString();
                pCTemporalCF.MontoRealString = ToCurrencyString(pCTemporalCF.MontoReal);
                pCTemporalCF.IdPeriodo = proceso.IdPeriodo;
                
                var flatExisteHistorico = ExisteHistorico(pCTemporalCF);
                if (!flatExisteHistorico)
                {
                    _context.PCTemporal.Add(pCTemporalCF);
                }
                
                
               //Se crea registro para pago por SobrePrecio
               if (pagaPlanActual && !productoPagaPorRango)
               {
                   
                   
                   
                   pCTemporalSobreprecio.Id = Guid.NewGuid().ToString();
                   pCTemporalSobreprecio.IdCliente = pCComisionesTemporal.IdCliente;
                   pCTemporalSobreprecio.Transaccion = pCComisionesTemporal.Transaccion;
                   pCTemporalSobreprecio.Documento = (decimal)pCComisionesTemporal.Documento;
                   pCTemporalSobreprecio.Linea = (short)pCComisionesTemporal.Linea;
                   pCTemporalSobreprecio.IdVendedor = pCComisionesTemporal.IdVendedor;
                   pCTemporalSobreprecio.Orden = (long)pCComisionesTemporal.Orden;
                   pCTemporalSobreprecio.Producto = pCComisionesTemporal.Producto;
                   pCTemporalSobreprecio.MontoReal = (decimal)pCComisionesTemporal.Sobreprecio;
                   pCTemporalSobreprecio.MontoRecibo = (decimal)pCComisionesTemporal.MontoReal;
                   pCTemporalSobreprecio.BsComision = (decimal)pCComisionesTemporal.ComisionPlusSobrePrecio;
                   pCTemporalSobreprecio.Porcentaje = pCTemporalFlatCompensatoria.PorcentajePlusSobrePrecio;
                   pCTemporalSobreprecio.ComisionPlusSobrePrecio =
                   (decimal)pCComisionesTemporal.ComisionPlusSobrePrecio;
                   pCTemporalSobreprecio.Sobreprecio = (decimal)pCComisionesTemporal.Sobreprecio;
                   pCTemporalSobreprecio.FactorPlusSobrePrecio = pCComisionesTemporal.FactorPlusSobrePrecio;
                   pCTemporalSobreprecio.Porcentaje = pCComisionesTemporal.FactorPlusSobrePrecio;
                   pCTemporalSobreprecio.PorcentajePlusSobrePrecio = pCComisionesTemporal.PorcentajePlusSobrePrecio;
                   pCTemporalSobreprecio.Concesion = pCComisionesTemporal.Concesion;
                   pCTemporalSobreprecio.FechaOrden = pCComisionesTemporal.FechaOrden;
                   
                   pCTemporalSobreprecio.PorcCompensatorioComisionFlat = 0;
                   pCTemporalSobreprecio.FactorComisionFlat = 0;
                 
                   pCTemporalSobreprecio.ComisionCompensatorioCantidadCuotasCumplidas = 0;
                   pCTemporalSobreprecio.ComisionCompensatorioCumplimientoCuotaGeneral = 0;
                   pCTemporalSobreprecio.PorcCompensatorioCantidadCuotasCumplidas = 0;
                   pCTemporalSobreprecio.PorcCompensatorioCumplimientoCuotaGeneral = 0;
                   pCTemporalSobreprecio.FactorCantidadCuotasCumplidas = 0;
                   pCTemporalSobreprecio.FactorCumplimientoCuotaGeneral = 0;
               
               
                   pCTemporalSobreprecio.PorcCantidadCuotasCumplidas =0;
                   pCTemporalSobreprecio.CantidadCuotasCumplidas =0;
                   pCTemporalSobreprecio.ComisionCantidadCuotasCumplidas = 0;
                   pCTemporalSobreprecio.ComisionRangoCumplimientoCuotaGeneral = 0;
                   pCTemporalSobreprecio.PorcRangoCumplimientoCuotaGeneral = 0;
                   pCTemporalSobreprecio.PorcFlat = 0;
                   pCTemporalSobreprecio.TotalVentasMes = (decimal)pCComisionesTemporal.TotalVentasMes;
                   pCTemporalSobreprecio.TotalCuotaMes = (decimal)pCComisionesTemporal.TotalCuotaMes;
                   pCTemporalSobreprecio.IdTipoPago = (int)TipoPagoEnum.PlusSobreprecio;
                   pCTemporalSobreprecio.PeriodoDesde = periodoDesde;
                   pCTemporalSobreprecio.PeriodoHasta = periodoHasta;
                   pCTemporalSobreprecio.FechaRegistro = DateTime.UtcNow;
                   pCTemporalSobreprecio.DescripcionTipoPago = GetDesripcionTipoPago((int)TipoPagoEnum.PlusSobreprecio);
                   pCTemporalSobreprecio.MontoString = ToCurrencyString(pCTemporalFlatCompensatoria.BsComision);
                   pCTemporalSobreprecio.OrdenString = pCTemporalFlatCompensatoria.Orden.ToString();
                   pCTemporalSobreprecio.DocumentoString = pCTemporalFlatCompensatoria.Documento.ToString();
                   pCTemporalSobreprecio.MontoRealString = ToCurrencyString(pCTemporalFlatCompensatoria.MontoReal);
                   pCTemporalSobreprecio.IdPeriodo = proceso.IdPeriodo;
           
                   pCTipoPago = _context.PCTipoPago.Where(t => t.Id == pCTemporalSobreprecio.IdTipoPago).FirstOrDefault();
                   if (pCTipoPago != null)
                   {
                       pCTemporalSobreprecio.AfectaBeneficio = pCTipoPago.AfectaBeneficio;
                   }
                   var flatExisteHistoricoSobrePrecio = ExisteHistorico(pCTemporalSobreprecio);
                   if (!flatExisteHistoricoSobrePrecio && !productoPagaPorRango && pagaPlanActual)
                   {
                       _context.PCTemporal.Add(pCTemporalSobreprecio);
                   }
               }
               
                
                
               //Se Crea Registro de Comision Flat Compensatoria(TipoPagoEnum.ComisionFlatCompensatoria=13)
               pCTemporalFlatCompensatoria.Id = Guid.NewGuid().ToString();
               pCTemporalFlatCompensatoria.IdCliente = pCComisionesTemporal.IdCliente;
               pCTemporalFlatCompensatoria.Transaccion = pCComisionesTemporal.Transaccion;
               pCTemporalFlatCompensatoria.Documento = (decimal)pCComisionesTemporal.Documento;
               pCTemporalFlatCompensatoria.Linea = (short)pCComisionesTemporal.Linea;
               pCTemporalFlatCompensatoria.IdVendedor = pCComisionesTemporal.IdVendedor;
               pCTemporalFlatCompensatoria.Orden = (long)pCComisionesTemporal.Orden;
               pCTemporalFlatCompensatoria.Producto = pCComisionesTemporal.Producto;
               pCTemporalFlatCompensatoria.MontoReal = (decimal)pCComisionesTemporal.BsComision;
               pCTemporalFlatCompensatoria.MontoRecibo = (decimal)pCComisionesTemporal.MontoReal;
               pCTemporalFlatCompensatoria.BsComision = (decimal)pCComisionesTemporal.ComisionCompensatorioComisionFlat;
               pCTemporalFlatCompensatoria.ComisionCompensatorioComisionFlat =
                   (decimal)pCComisionesTemporal.ComisionCompensatorioComisionFlat;
               pCTemporalFlatCompensatoria.PorcCompensatorioComisionFlat = (decimal)pCComisionesTemporal.PorcCompensatorioComisionFlat;
               pCTemporalFlatCompensatoria.FactorComisionFlat = (decimal)pCComisionesTemporal.FactorComisionFlat;
               pCTemporalFlatCompensatoria.Porcentaje = pCTemporalFlatCompensatoria.PorcCompensatorioComisionFlat;
               pCTemporalFlatCompensatoria.FechaOrden = pCComisionesTemporal.FechaOrden;
               pCTemporalFlatCompensatoria.Concesion = pCComisionesTemporal.Concesion;
               pCTemporalFlatCompensatoria.ComisionCompensatorioCantidadCuotasCumplidas = 0;
               pCTemporalFlatCompensatoria.ComisionCompensatorioCumplimientoCuotaGeneral = 0;
               pCTemporalFlatCompensatoria.PorcCompensatorioCantidadCuotasCumplidas = 0;
               pCTemporalFlatCompensatoria.PorcCompensatorioCumplimientoCuotaGeneral = 0;
               pCTemporalFlatCompensatoria.FactorCantidadCuotasCumplidas = 0;
               pCTemporalFlatCompensatoria.FactorCumplimientoCuotaGeneral = 0;
               
               
               pCTemporalFlatCompensatoria.PorcCantidadCuotasCumplidas =0;
               pCTemporalFlatCompensatoria.CantidadCuotasCumplidas =0;
               pCTemporalFlatCompensatoria.ComisionCantidadCuotasCumplidas = 0;
               pCTemporalFlatCompensatoria.ComisionRangoCumplimientoCuotaGeneral = 0;
               pCTemporalFlatCompensatoria.PorcRangoCumplimientoCuotaGeneral = 0;
               pCTemporalFlatCompensatoria.PorcFlat = 0;
               pCTemporalFlatCompensatoria.TotalVentasMes = (decimal)pCComisionesTemporal.TotalVentasMes;
               pCTemporalFlatCompensatoria.TotalCuotaMes = (decimal)pCComisionesTemporal.TotalCuotaMes;
               pCTemporalFlatCompensatoria.IdTipoPago = (int)TipoPagoEnum.ComisionFlatCompensatoria;
               pCTemporalFlatCompensatoria.PeriodoDesde = periodoDesde;
               pCTemporalFlatCompensatoria.PeriodoHasta = periodoHasta;
               pCTemporalFlatCompensatoria.FechaRegistro = DateTime.UtcNow;
               pCTemporalFlatCompensatoria.DescripcionTipoPago = GetDesripcionTipoPago((int)TipoPagoEnum.ComisionFlatCompensatoria);
               pCTemporalFlatCompensatoria.MontoString = ToCurrencyString(pCTemporalFlatCompensatoria.BsComision);
               pCTemporalFlatCompensatoria.OrdenString = pCTemporalFlatCompensatoria.Orden.ToString();
               pCTemporalFlatCompensatoria.DocumentoString = pCTemporalFlatCompensatoria.Documento.ToString();
               pCTemporalFlatCompensatoria.MontoRealString = ToCurrencyString(pCTemporalFlatCompensatoria.MontoReal);
               pCTemporalFlatCompensatoria.IdPeriodo = proceso.IdPeriodo;
               pCTipoPago = _context.PCTipoPago.Where(t => t.Id == pCTemporalFlatCompensatoria.IdTipoPago).FirstOrDefault();
               if (pCTipoPago != null)
               {
                   pCTemporalFlatCompensatoria.AfectaBeneficio = pCTipoPago.AfectaBeneficio;
               }
               var flatExisteHistoricoCompensatorio = ExisteHistorico(pCTemporalFlatCompensatoria);
               if (!flatExisteHistoricoCompensatorio && !productoPagaPorRango && pagaPlanActual)
               {
                   _context.PCTemporal.Add(pCTemporalFlatCompensatoria);
               }
             
                
                
                
                //Se Crea Registro de Comision Flat Clente Nuevo o Reactivado(TipoPagoEnum.ComisionFlatClienteNuevoReactivado=10)
                if (clientePagaComisionDoble && ordenPignorada == false )
                {

                    if (pagaPlanActual)
                    {
                        pCTemporalCFNuevo.IdTipoPago = (int)TipoPagoEnum.BonoClienteNuevoReactivado;
                    }
                    else
                    {
                        pCTemporalCFNuevo.IdTipoPago = (int)TipoPagoEnum.ComisionFlatClienteNuevoReactivado;
                    }
                    pCTemporalCFNuevo.Id = Guid.NewGuid().ToString();
                    pCTemporalCFNuevo.IdCliente = pCComisionesTemporal.IdCliente;
                    pCTemporalCFNuevo.Transaccion = pCComisionesTemporal.Transaccion;
                    pCTemporalCFNuevo.Documento = (decimal)pCComisionesTemporal.Documento;
                    pCTemporalCFNuevo.Linea = (short)pCComisionesTemporal.Linea;
                    pCTemporalCFNuevo.IdVendedor = pCComisionesTemporal.IdVendedor;
                    pCTemporalCFNuevo.Orden = (long)pCComisionesTemporal.Orden;
                    pCTemporalCFNuevo.Producto = pCComisionesTemporal.Producto;
                    pCTemporalCFNuevo.MontoReal = (decimal)pCComisionesTemporal.MontoReal;
                    pCTemporalCFNuevo.MontoRecibo = (decimal)pCComisionesTemporal.MontoReal;
                    pCTemporalCFNuevo.BsComision = (decimal)pCComisionesTemporal.BsComision;
                    pCTemporalCFNuevo.PorcFlat = (decimal)pCComisionesTemporal.PorcFlat;
                    pCTemporalCFNuevo.Porcentaje = pCComisionesTemporal.PorcFlat;
                    pCTemporalCFNuevo.FechaOrden = pCComisionesTemporal.FechaOrden;
                    pCTemporalCFNuevo.Concesion = pCComisionesTemporal.Concesion;
                    pCTemporalCFNuevo.TotalVentasMes = (decimal)pCComisionesTemporal.TotalVentasMes;
                    pCTemporalCFNuevo.TotalCuotaMes = (decimal)pCComisionesTemporal.TotalCuotaMes;
                
                    pCTemporalCFNuevo.PeriodoDesde = periodoDesde;
                    pCTemporalCFNuevo.PeriodoHasta = periodoHasta;
                    pCTemporalCFNuevo.ComisionRangoCumplimientoCuotaGeneral = 0;
                    pCTemporalCFNuevo.PorcRangoCumplimientoCuotaGeneral = 0;
                    pCTemporalCFNuevo.CantidadCuotasCumplidas = 0;
                    pCTemporalCFNuevo.PorcCantidadCuotasCumplidas = 0;
                    pCTemporalCFNuevo.ComisionCantidadCuotasCumplidas = 0;
                    pCTemporalCFNuevo.FechaRegistro = DateTime.UtcNow;
                    pCTemporalCFNuevo.DescripcionTipoPago = GetDesripcionTipoPago((int)TipoPagoEnum.ComisionFlatClienteNuevoReactivado);
                    pCTemporalCFNuevo.MontoString = ToCurrencyString(pCTemporalCFNuevo.BsComision);
                    pCTemporalCFNuevo.OrdenString = pCTemporalCFNuevo.Orden.ToString();
                    pCTemporalCFNuevo.DocumentoString = pCTemporalCFNuevo.Documento.ToString();
                    pCTemporalCFNuevo.MontoRealString = ToCurrencyString(pCTemporalCFNuevo.MontoReal);
                    pCTemporalCFNuevo.IdPeriodo = proceso.IdPeriodo;
                    pCTipoPago = _context.PCTipoPago.Where(t => t.Id == pCTemporalCFNuevo.IdTipoPago).FirstOrDefault();
                    if (pCTipoPago != null)
                    {
                        pCTemporalCFNuevo.AfectaBeneficio = pCTipoPago.AfectaBeneficio;
                    }
                    if (!ExisteHistorico(pCTemporalCFNuevo))
                    {
                        _context.PCTemporal.Add(pCTemporalCFNuevo);
                    }

                }



                //Se Crea Registro de Comision Flat Gerente (TipoPagoEnum.ComisionFlatGerente=7)
                /*pCTemporalFG.Id = Guid.NewGuid().ToString();
                pCTemporalFG.IdCliente = pCComisionesTemporal.IdCliente;
                pCTemporalFG.Transaccion = pCComisionesTemporal.Transaccion;
                pCTemporalFG.Documento = pCComisionesTemporal.Documento;
                pCTemporalFG.Linea = pCComisionesTemporal.Linea;
                pCTemporalFG.IdVendedor = Gerente(pCComisionesTemporal.IdVendedor);
                pCTemporalFG.Orden = pCComisionesTemporal.Orden;
                pCTemporalFG.Producto = pCComisionesTemporal.Producto;
                pCTemporalFG.MontoReal = pCComisionesTemporal.MontoReal;
                pCTemporalFG.BsComision = pCComisionesTemporal.BsComisionGrte;
                pCTemporalFG.PorcFlat = pCComisionesTemporal.PorcFlatGerente;
                pCTemporalFG.TotalVentasMes = pCComisionesTemporal.TotalVentasMesGerente;
                pCTemporalFG.TotalCuotaMes = pCComisionesTemporal.TotalCuotaMesGerente;
                pCTemporalFG.IdTipoPago = (int)TipoPagoEnum.ComisionFlatGerente;
                pCTemporalFG.PeriodoDesde = periodoDesde;
                pCTemporalFG.PeriodoHasta = periodoHasta;
                pCTemporalFG.ComisionRangoCumplimientoCuotaGeneral = 0;
                pCTemporalFG.PorcRangoCumplimientoCuotaGeneral = 0;
                pCTemporalFG.CantidadCuotasCumplidas = 0;
                pCTemporalCF.PorcCantidadCuotasCumplidas = 0;
                pCTemporalFG.ComisionCantidadCuotasCumplidas = 0;
                pCTemporalFG.FechaRegistro = DateTime.UtcNow;
                pCTemporalFG.DescripcionTipoPago = GetDesripcionTipoPago((int)TipoPagoEnum.ComisionFlatGerente);
                pCTemporalFG.MontoString = ToCurrencyString(pCTemporalFG.BsComision);
                pCTemporalFG.OrdenString = pCTemporalFG.Orden.ToString();
                pCTemporalFG.DocumentoString = pCTemporalFG.Documento.ToString();
                pCTemporalFG.MontoRealString = ToCurrencyString(pCTemporalFG.MontoReal);
                pCTemporalFG.IdPeriodo = proceso.IdPeriodo;
                if (!ExisteHistorico(pCTemporalFG))
                {
                    _context.PCTemporal.Add(pCTemporalFG);
                }*/

                //Se Crea Registro de Comision Flat Gerente Cliente nuevo(TipoPagoEnum.ComisionFlatClienteNuevoReactivadoGerente=11)
                /*if (clientePagaComisionDoble && ordenPignorada == false)
                {
                    pCTemporalFGNuevo.Id = Guid.NewGuid().ToString();
                    pCTemporalFGNuevo.IdCliente = pCComisionesTemporal.IdCliente;
                    pCTemporalFGNuevo.Transaccion = pCComisionesTemporal.Transaccion;
                    pCTemporalFGNuevo.Documento = pCComisionesTemporal.Documento;
                    pCTemporalFGNuevo.Linea = pCComisionesTemporal.Linea;
                    pCTemporalFGNuevo.IdVendedor = Gerente(pCComisionesTemporal.IdVendedor);
                    pCTemporalFGNuevo.Orden = pCComisionesTemporal.Orden;
                    pCTemporalFGNuevo.Producto = pCComisionesTemporal.Producto;
                    pCTemporalFGNuevo.MontoReal = pCComisionesTemporal.MontoReal;
                    pCTemporalFGNuevo.BsComision = pCComisionesTemporal.BsComisionGrte;
                    pCTemporalFGNuevo.PorcFlat = pCComisionesTemporal.PorcFlatGerente;
                    pCTemporalFGNuevo.TotalVentasMes = pCComisionesTemporal.TotalVentasMesGerente;
                    pCTemporalFGNuevo.TotalCuotaMes = pCComisionesTemporal.TotalCuotaMesGerente;
                    pCTemporalFGNuevo.IdTipoPago = (int)TipoPagoEnum.ComisionFlatClienteNuevoReactivadoGerente;
                    pCTemporalFGNuevo.PeriodoDesde = periodoDesde;
                    pCTemporalFGNuevo.PeriodoHasta = periodoHasta;
                    pCTemporalFGNuevo.ComisionRangoCumplimientoCuotaGeneral = 0;
                    pCTemporalFGNuevo.PorcRangoCumplimientoCuotaGeneral = 0;
                    pCTemporalFGNuevo.CantidadCuotasCumplidas = 0;
                    pCTemporalFGNuevo.PorcCantidadCuotasCumplidas = 0;
                    pCTemporalFGNuevo.ComisionCantidadCuotasCumplidas = 0;
                    pCTemporalFGNuevo.FechaRegistro = DateTime.UtcNow;
                    pCTemporalFGNuevo.DescripcionTipoPago = GetDesripcionTipoPago((int)TipoPagoEnum.ComisionFlatClienteNuevoReactivadoGerente);
                    pCTemporalFGNuevo.MontoString = ToCurrencyString(pCTemporalFGNuevo.BsComision);
                    pCTemporalFGNuevo.OrdenString = pCTemporalFGNuevo.Orden.ToString();
                    pCTemporalFGNuevo.DocumentoString = pCTemporalFGNuevo.Documento.ToString();
                    pCTemporalFGNuevo.MontoRealString = ToCurrencyString(pCTemporalFGNuevo.MontoReal);
                    pCTemporalFGNuevo.IdPeriodo = proceso.IdPeriodo;
                    if (!ExisteHistorico(pCTemporalFGNuevo))
                    {
                        _context.PCTemporal.Add(pCTemporalFGNuevo);
                    }
                }*/

          
                if (ordenPignorada==false)
                {
                    //Se Crea Registro de Comision Rango Cumplimiento Cuota General (TipoPagoEnum.CumplimientoCuotaGeneral=4)
                    pCTemporalCC.Id = Guid.NewGuid().ToString();
                    pCTemporalCC.IdCliente = pCComisionesTemporal.IdCliente;
                    pCTemporalCC.Transaccion = pCComisionesTemporal.Transaccion;
                    pCTemporalCC.Documento = (decimal)pCComisionesTemporal.Documento;
                    pCTemporalCC.Linea = (short)pCComisionesTemporal.Linea;
                    pCTemporalCC.IdVendedor = pCComisionesTemporal.IdVendedor;
                    pCTemporalCC.Orden = (long)pCComisionesTemporal.Orden;
                    pCTemporalCC.Producto = pCComisionesTemporal.Producto;
                    pCTemporalCC.MontoReal = (decimal)pCComisionesTemporal.BsComision;
                    pCTemporalCC.MontoRecibo = (decimal)pCComisionesTemporal.MontoReal;
                    pCTemporalCC.BsComision = (decimal)pCComisionesTemporal.ComisionRangoCumplimientoCuotaGeneral;
                    pCTemporalCC.Porcentaje = pCComisionesTemporal.PorcRangoCumplimientoCuotaGeneral;
                    pCTemporalCC.PorcFlat = 0;
                    pCTemporalCC.FechaOrden = pCComisionesTemporal.FechaOrden;
                    pCTemporalCC.Concesion = pCComisionesTemporal.Concesion;
                    pCTemporalCC.ComisionRangoCumplimientoCuotaGeneral = (decimal)pCComisionesTemporal.ComisionRangoCumplimientoCuotaGeneral;
                    pCTemporalCC.PorcRangoCumplimientoCuotaGeneral = (decimal)pCComisionesTemporal.PorcRangoCumplimientoCuotaGeneral;

                    pCTemporalCC.TotalVentasMes = (decimal)pCComisionesTemporal.TotalVentasMes;
                    pCTemporalCC.TotalCuotaMes = (decimal)pCComisionesTemporal.TotalCuotaMes;
                    pCTemporalCC.IdTipoPago = (int)TipoPagoEnum.CumplimientoCuotaGeneral;
                    pCTemporalCC.PeriodoDesde = periodoDesde;
                    pCTemporalCC.PeriodoHasta = periodoHasta;
                    pCTemporalCC.FechaRegistro = DateTime.UtcNow;
                    pCTemporalCC.CantidadCuotasCumplidas = 0;
                    pCTemporalCC.PorcCantidadCuotasCumplidas = 0;
                    pCTemporalCC.ComisionCantidadCuotasCumplidas = 0;
                    pCTemporalCC.DescripcionTipoPago = GetDesripcionTipoPago((int)TipoPagoEnum.CumplimientoCuotaGeneral);
                    pCTemporalCC.MontoString = ToCurrencyString(pCTemporalCC.BsComision);
                    pCTemporalCC.OrdenString = pCTemporalCC.Orden.ToString();
                    pCTemporalCC.DocumentoString = pCTemporalCC.Documento.ToString();
                    pCTemporalCC.MontoRealString = ToCurrencyString(pCTemporalCC.MontoReal);
                    pCTemporalCC.IdPeriodo = proceso.IdPeriodo;
                    apagar = CacularDiferenciaPagar(pCTemporalCC);
                    pCTipoPago = _context.PCTipoPago.Where(t => t.Id == pCTemporalCC.IdTipoPago).FirstOrDefault();
                    if (pCTipoPago != null)
                    {
                        apagar.AfectaBeneficio = pCTipoPago.AfectaBeneficio;
                    }
                    if (apagar.BsComision != 0)
                    {
                        _context.PCTemporal.Add(apagar);
                    }
                    
                    //14
                    //CumplimientoCuotaGeneralCompensatoria = 14

                    if (!productoPagaPorRango && pagaPlanActual)
                    {
                          pCTemporalCuotaGeneralCompensatoria.Id = Guid.NewGuid().ToString();
                    pCTemporalCuotaGeneralCompensatoria.IdCliente = pCComisionesTemporal.IdCliente;
                    pCTemporalCuotaGeneralCompensatoria.Transaccion = pCComisionesTemporal.Transaccion;
                    pCTemporalCuotaGeneralCompensatoria.Documento = (decimal)pCComisionesTemporal.Documento;
                    pCTemporalCuotaGeneralCompensatoria.Linea = (short)pCComisionesTemporal.Linea;
                    pCTemporalCuotaGeneralCompensatoria.IdVendedor = pCComisionesTemporal.IdVendedor;
                    pCTemporalCuotaGeneralCompensatoria.Orden = (long)pCComisionesTemporal.Orden;
                    pCTemporalCuotaGeneralCompensatoria.Producto = pCComisionesTemporal.Producto;
                    pCTemporalCuotaGeneralCompensatoria.MontoReal = pCTemporalCC.BsComision;
                    pCTemporalCuotaGeneralCompensatoria.MontoRecibo = (decimal)pCComisionesTemporal.MontoReal;
                    pCTemporalCuotaGeneralCompensatoria.BsComision =  (decimal)pCComisionesTemporal.ComisionCompensatorioCumplimientoCuotaGeneral ;
                    pCTemporalCuotaGeneralCompensatoria.Porcentaje = pCComisionesTemporal.PorcCompensatorioCumplimientoCuotaGeneral;
                    pCTemporalCuotaGeneralCompensatoria.PorcFlat = 0;
                    pCTemporalCuotaGeneralCompensatoria.FechaOrden = pCComisionesTemporal.FechaOrden;
                    pCTemporalCuotaGeneralCompensatoria.Concesion = pCComisionesTemporal.Concesion;
                    pCTemporalCuotaGeneralCompensatoria.ComisionCompensatorioCumplimientoCuotaGeneral =(decimal)pCComisionesTemporal.ComisionCompensatorioCumplimientoCuotaGeneral ;
                    pCTemporalCuotaGeneralCompensatoria.PorcCompensatorioCumplimientoCuotaGeneral = (decimal)pCComisionesTemporal.PorcCompensatorioCumplimientoCuotaGeneral;

                    pCTemporalCuotaGeneralCompensatoria.TotalVentasMes = (decimal)pCComisionesTemporal.TotalVentasMes;
                    pCTemporalCuotaGeneralCompensatoria.TotalCuotaMes = (decimal)pCComisionesTemporal.TotalCuotaMes;
                    pCTemporalCuotaGeneralCompensatoria.IdTipoPago = (int)TipoPagoEnum.CumplimientoCuotaGeneralCompensatoria;
                    pCTemporalCuotaGeneralCompensatoria.PeriodoDesde = periodoDesde;
                    pCTemporalCuotaGeneralCompensatoria.PeriodoHasta = periodoHasta;
                    pCTemporalCuotaGeneralCompensatoria.FechaRegistro = DateTime.UtcNow;
                    pCTemporalCuotaGeneralCompensatoria.CantidadCuotasCumplidas = 0;
                    pCTemporalCuotaGeneralCompensatoria.PorcCantidadCuotasCumplidas = 0;
                    pCTemporalCuotaGeneralCompensatoria.ComisionCantidadCuotasCumplidas = 0;
                    pCTemporalCuotaGeneralCompensatoria.DescripcionTipoPago = GetDesripcionTipoPago((int)TipoPagoEnum.CumplimientoCuotaGeneralCompensatoria);
                    pCTemporalCuotaGeneralCompensatoria.MontoString = ToCurrencyString( pCTemporalCuotaGeneralCompensatoria.BsComision);
                    pCTemporalCuotaGeneralCompensatoria.OrdenString = pCTemporalCuotaGeneralCompensatoria.Orden.ToString();
                    pCTemporalCuotaGeneralCompensatoria.DocumentoString = pCTemporalCuotaGeneralCompensatoria.Documento.ToString();
                    pCTemporalCuotaGeneralCompensatoria.MontoRealString = ToCurrencyString( pCTemporalCuotaGeneralCompensatoria.MontoReal);
                    pCTemporalCuotaGeneralCompensatoria.IdPeriodo = proceso.IdPeriodo;
                    apagar = CacularDiferenciaPagar(pCTemporalCuotaGeneralCompensatoria);
                    pCTipoPago = _context.PCTipoPago.Where(t => t.Id == pCTemporalCuotaGeneralCompensatoria.IdTipoPago).FirstOrDefault();
                    if (pCTipoPago != null)
                    {
                        apagar.AfectaBeneficio = pCTipoPago.AfectaBeneficio;
                    }
                    if (apagar.BsComision != 0)
                    {
                        _context.PCTemporal.Add(apagar);
                    }   
                    }
                  
                    
                    
                    
                    
                    //Se Crea Registro de Comision Rango Cumplimiento Cuota General Gerente(TipoPagoEnum.CumplimientoCuotaGeneralGerente)
                    /*pCTemporalCG.Id = Guid.NewGuid().ToString();
                    pCTemporalCG.IdCliente = pCComisionesTemporal.IdCliente;
                    pCTemporalCG.Transaccion = pCComisionesTemporal.Transaccion;
                    pCTemporalCG.Documento = pCComisionesTemporal.Documento;
                    pCTemporalCG.Linea = pCComisionesTemporal.Linea;
                    pCTemporalCG.IdVendedor = Gerente(pCComisionesTemporal.IdVendedor);
                    pCTemporalCG.Orden = pCComisionesTemporal.Orden;
                    pCTemporalCG.Producto = pCComisionesTemporal.Producto;
                    pCTemporalCG.MontoReal = pCComisionesTemporal.BsComision;
                    pCTemporalCG.BsComision = pCComisionesTemporal.ComisionRangoCumplimientoCuotaGeneralGerente;
                    pCTemporalCG.PorcFlat = 0;
                    pCTemporalCG.ComisionRangoCumplimientoCuotaGeneral = pCComisionesTemporal.ComisionRangoCumplimientoCuotaGeneralGerente;
                    pCTemporalCG.PorcRangoCumplimientoCuotaGeneral = pCComisionesTemporal.PorcRangoCumplimientoCuotaGeneralGerente;
                    pCTemporalCG.TotalVentasMes = pCComisionesTemporal.TotalVentasMesGerente;
                    pCTemporalCG.TotalCuotaMes = pCComisionesTemporal.TotalCuotaMesGerente;
                    pCTemporalCG.IdTipoPago = (int)TipoPagoEnum.CumplimientoCuotaGeneralGerente;
                    pCTemporalCG.PeriodoDesde = periodoDesde;
                    pCTemporalCG.PeriodoHasta = periodoHasta;
                    pCTemporalCG.FechaRegistro = DateTime.UtcNow;
                    pCTemporalCG.CantidadCuotasCumplidas = 0;
                    pCTemporalCG.PorcCantidadCuotasCumplidas = 0;
                    pCTemporalCG.ComisionCantidadCuotasCumplidas = 0;
                    pCTemporalCG.DescripcionTipoPago = GetDesripcionTipoPago((int)TipoPagoEnum.CumplimientoCuotaGeneralGerente);
                    pCTemporalCG.MontoString = ToCurrencyString(pCTemporalCG.BsComision);
                    pCTemporalCG.OrdenString = pCTemporalCG.Orden.ToString();
                    pCTemporalCG.DocumentoString = pCTemporalCG.Documento.ToString();
                    pCTemporalCG.MontoRealString = ToCurrencyString(pCTemporalCG.MontoReal);
                    pCTemporalCG.IdPeriodo = proceso.IdPeriodo;
                    apagar = CacularDiferenciaPagar(pCTemporalCG);
                    if (apagar.BsComision != 0)
                    {
                        _context.PCTemporal.Add(apagar);
                    }*/

                    //Se Crea Registro de Comision Cantidad cuotas cumplidas (TipoPagoEnum.CantidadCuotasCumplidas=5)
                    pCTemporalCA.Id = Guid.NewGuid().ToString();
                    pCTemporalCA.IdCliente = pCComisionesTemporal.IdCliente;
                    pCTemporalCA.Transaccion = pCComisionesTemporal.Transaccion;
                    pCTemporalCA.Documento = (decimal)pCComisionesTemporal.Documento;
                    pCTemporalCA.Linea = (short)pCComisionesTemporal.Linea;
                    pCTemporalCA.IdVendedor = pCComisionesTemporal.IdVendedor;
                    pCTemporalCA.Orden = (long)pCComisionesTemporal.Orden;
                    pCTemporalCA.Producto = pCComisionesTemporal.Producto;
                    pCTemporalCA.MontoReal = (decimal)pCComisionesTemporal.BsComision;
                    pCTemporalCA.MontoRecibo = (decimal)pCComisionesTemporal.MontoReal;
                    pCTemporalCA.BsComision = (decimal)pCComisionesTemporal.ComisionCantidadCuotasCumplidas;
                    pCTemporalCA.PorcCantidadCuotasCumplidas = (decimal)pCComisionesTemporal.PorcCantidadCuotasCumplidas;
                    pCTemporalCA.Porcentaje = pCTemporalCA.PorcCantidadCuotasCumplidas;
                    pCTemporalCA.FechaOrden = pCComisionesTemporal.FechaOrden;
                    pCTemporalCA.Concesion = pCComisionesTemporal.Concesion;
                    pCTemporalCA.CantidadCuotasCumplidas = (int)pCComisionesTemporal.CantidadCuotasCumplidas;
                    pCTemporalCA.ComisionCantidadCuotasCumplidas = (decimal)pCComisionesTemporal.ComisionCantidadCuotasCumplidas;
                    pCTemporalCA.ComisionRangoCumplimientoCuotaGeneral = 0;
                    pCTemporalCA.PorcRangoCumplimientoCuotaGeneral = 0;
                    pCTemporalCA.PorcFlat = 0;
                    pCTemporalCA.TotalVentasMes = (decimal)pCComisionesTemporal.TotalVentasMes;
                    pCTemporalCA.TotalCuotaMes = (decimal)pCComisionesTemporal.TotalCuotaMes;
                    pCTemporalCA.IdTipoPago = (int)TipoPagoEnum.CantidadCuotasCumplidas;
                    pCTemporalCA.PeriodoDesde = periodoDesde;
                    pCTemporalCA.PeriodoHasta = periodoHasta;
                    pCTemporalCA.FechaRegistro = DateTime.UtcNow;
                    pCTemporalCA.DescripcionTipoPago = GetDesripcionTipoPago((int)TipoPagoEnum.CantidadCuotasCumplidas);
                    pCTemporalCA.MontoString = ToCurrencyString(pCTemporalCA.BsComision);
                    pCTemporalCA.OrdenString = pCTemporalCA.Orden.ToString();
                    pCTemporalCA.DocumentoString = pCTemporalCA.Documento.ToString();
                    pCTemporalCA.MontoRealString = ToCurrencyString(pCTemporalCA.MontoReal);
                    pCTemporalCA.IdPeriodo = proceso.IdPeriodo;
                    apagar = CacularDiferenciaPagar(pCTemporalCA);
                    pCTipoPago = _context.PCTipoPago.Where(t => t.Id == pCTemporalCA.IdTipoPago).FirstOrDefault();
                    if (pCTipoPago != null)
                    {
                        apagar.AfectaBeneficio = pCTipoPago.AfectaBeneficio;
                    }
                    if (apagar.BsComision != 0)
                    {
                        _context.PCTemporal.Add(apagar);
                    }


                    //15
                     //Se Crea Registro de Comision Cantidad cuotas cumplidas (TipoPagoEnum.=15)
                     if (!productoPagaPorRango && pagaPlanActual)
                     { 
                         pCTemporalCantidadCuotasCumplidasCompensatorias.Id = Guid.NewGuid().ToString();
                     pCTemporalCantidadCuotasCumplidasCompensatorias.IdCliente = pCComisionesTemporal.IdCliente;
                     pCTemporalCantidadCuotasCumplidasCompensatorias.Transaccion = pCComisionesTemporal.Transaccion;
                     pCTemporalCantidadCuotasCumplidasCompensatorias.Documento = (decimal)pCComisionesTemporal.Documento;
                     pCTemporalCantidadCuotasCumplidasCompensatorias.Linea = (short)pCComisionesTemporal.Linea;
                     pCTemporalCantidadCuotasCumplidasCompensatorias.IdVendedor = pCComisionesTemporal.IdVendedor;
                     pCTemporalCantidadCuotasCumplidasCompensatorias.Orden = (long)pCComisionesTemporal.Orden;
                     pCTemporalCantidadCuotasCumplidasCompensatorias.Producto = pCComisionesTemporal.Producto;
                     pCTemporalCantidadCuotasCumplidasCompensatorias.MontoReal = (decimal)pCComisionesTemporal.BsComision;
                     pCTemporalCantidadCuotasCumplidasCompensatorias.MontoRecibo = (decimal)pCComisionesTemporal.MontoReal;
                     pCTemporalCantidadCuotasCumplidasCompensatorias.BsComision = (decimal)pCComisionesTemporal.ComisionCompensatorioCantidadCuotasCumplidas;
                     pCTemporalCantidadCuotasCumplidasCompensatorias.ComisionCompensatorioCantidadCuotasCumplidas = (decimal)pCComisionesTemporal.ComisionCompensatorioCantidadCuotasCumplidas;
                     pCTemporalCantidadCuotasCumplidasCompensatorias.Porcentaje = pCComisionesTemporal.PorcCompensatorioCantidadCuotasCumplidas;
                     pCTemporalCantidadCuotasCumplidasCompensatorias.FechaOrden = pCComisionesTemporal.FechaOrden;
                     pCTemporalCantidadCuotasCumplidasCompensatorias.Concesion = pCComisionesTemporal.Concesion;
                     pCTemporalCantidadCuotasCumplidasCompensatorias.CantidadCuotasCumplidas = 0;
                     pCTemporalCantidadCuotasCumplidasCompensatorias.ComisionCantidadCuotasCumplidas = 0;
                     pCTemporalCantidadCuotasCumplidasCompensatorias.ComisionRangoCumplimientoCuotaGeneral = 0;
                     pCTemporalCantidadCuotasCumplidasCompensatorias.PorcRangoCumplimientoCuotaGeneral = 0;
                     pCTemporalCantidadCuotasCumplidasCompensatorias.PorcFlat = 0;
                     pCTemporalCantidadCuotasCumplidasCompensatorias.TotalVentasMes = (decimal)pCComisionesTemporal.TotalVentasMes;
                     pCTemporalCantidadCuotasCumplidasCompensatorias.TotalCuotaMes = (decimal)pCComisionesTemporal.TotalCuotaMes;
                     pCTemporalCantidadCuotasCumplidasCompensatorias.IdTipoPago = (int)TipoPagoEnum.CantidadCuotasCumplidasCompensatoria;
                     pCTemporalCantidadCuotasCumplidasCompensatorias.PeriodoDesde = periodoDesde;
                     pCTemporalCantidadCuotasCumplidasCompensatorias.PeriodoHasta = periodoHasta;
                     pCTemporalCantidadCuotasCumplidasCompensatorias.FechaRegistro = DateTime.UtcNow;
                     pCTemporalCantidadCuotasCumplidasCompensatorias.DescripcionTipoPago = GetDesripcionTipoPago((int)TipoPagoEnum.CantidadCuotasCumplidasCompensatoria);
                     pCTemporalCantidadCuotasCumplidasCompensatorias.MontoString = ToCurrencyString(pCTemporalCantidadCuotasCumplidasCompensatorias.BsComision);
                     pCTemporalCantidadCuotasCumplidasCompensatorias.OrdenString = pCTemporalCantidadCuotasCumplidasCompensatorias.Orden.ToString();
                     pCTemporalCantidadCuotasCumplidasCompensatorias.DocumentoString = pCTemporalCantidadCuotasCumplidasCompensatorias.Documento.ToString();
                     pCTemporalCantidadCuotasCumplidasCompensatorias.MontoRealString = ToCurrencyString(pCTemporalCantidadCuotasCumplidasCompensatorias.MontoReal);
                     pCTemporalCantidadCuotasCumplidasCompensatorias.IdPeriodo = proceso.IdPeriodo;
                    apagar = CacularDiferenciaPagar(pCTemporalCantidadCuotasCumplidasCompensatorias);
                    pCTipoPago = _context.PCTipoPago.Where(t => t.Id == pCTemporalCantidadCuotasCumplidasCompensatorias.IdTipoPago).FirstOrDefault();
                    if (pCTipoPago != null)
                    {
                        apagar.AfectaBeneficio = pCTipoPago.AfectaBeneficio;
                    }
                    if (apagar.BsComision != 0)
                    {
                        _context.PCTemporal.Add(apagar);
                    }

                     }
                    
                    
                    //Se Crea Registro de Comision Cantidad cuotas cumplidas Gerente(TipoPagoEnum.CantidadCuotasCumplidasGerente=9)
                    /*pCTemporalCB.Id = Guid.NewGuid().ToString();
                    pCTemporalCB.IdCliente = pCComisionesTemporal.IdCliente;
                    pCTemporalCB.Transaccion = pCComisionesTemporal.Transaccion;
                    pCTemporalCB.Documento = pCComisionesTemporal.Documento;
                    pCTemporalCB.Linea = pCComisionesTemporal.Linea;
                    pCTemporalCB.IdVendedor = Gerente(pCComisionesTemporal.IdVendedor);
                    pCTemporalCB.Orden = pCComisionesTemporal.Orden;
                    pCTemporalCB.Producto = pCComisionesTemporal.Producto;
                    pCTemporalCB.MontoReal = pCComisionesTemporal.BsComision;
                    pCTemporalCB.BsComision = pCComisionesTemporal.ComisionCantidadCuotasCumplidasGerente;
                    pCTemporalCB.PorcCantidadCuotasCumplidas = pCComisionesTemporal.PorcCantidadCuotasCumplidasGerente;
                    pCTemporalCB.CantidadCuotasCumplidas = pCComisionesTemporal.CantidadCuotasCumplidasGerente;
                    pCTemporalCB.ComisionCantidadCuotasCumplidas = pCComisionesTemporal.ComisionCantidadCuotasCumplidasGerente;
                    pCTemporalCB.ComisionRangoCumplimientoCuotaGeneral = 0;
                    pCTemporalCB.PorcRangoCumplimientoCuotaGeneral = 0;
                    pCTemporalCB.PorcFlat = 0;
                    pCTemporalCB.TotalVentasMes = pCComisionesTemporal.TotalVentasMesGerente;
                    pCTemporalCB.TotalCuotaMes = pCComisionesTemporal.TotalCuotaMesGerente;
                    pCTemporalCB.IdTipoPago = (int)TipoPagoEnum.CantidadCuotasCumplidasGerente;
                    pCTemporalCB.PeriodoDesde = periodoDesde;
                    pCTemporalCB.PeriodoHasta = periodoHasta;
                    pCTemporalCB.FechaRegistro = DateTime.UtcNow;
                    pCTemporalCB.DescripcionTipoPago = GetDesripcionTipoPago((int)TipoPagoEnum.CantidadCuotasCumplidasGerente);
                    pCTemporalCB.MontoString = ToCurrencyString(pCTemporalCB.BsComision);
                    pCTemporalCB.OrdenString = pCTemporalCB.Orden.ToString();
                    pCTemporalCB.DocumentoString = pCTemporalCB.Documento.ToString();
                    pCTemporalCB.MontoRealString = ToCurrencyString(pCTemporalCB.MontoReal);
                    pCTemporalCB.IdPeriodo = proceso.IdPeriodo;
                    apagar = CacularDiferenciaPagar(pCTemporalCB);
                    if (apagar.BsComision != 0)
                    {
                        _context.PCTemporal.Add(apagar);
                    }*/

                }
               



            }
            else
            {
                //Se Crea Registro de Comision  no calculada
                pCTemporal.Id = Guid.NewGuid().ToString();
                pCTemporal.IdCliente = pCComisionesTemporal.IdCliente;
                pCTemporal.Transaccion = pCComisionesTemporal.Transaccion;
                pCTemporal.Documento = (decimal)pCComisionesTemporal.Documento;
                pCTemporal.Linea = (short)pCComisionesTemporal.Linea;
                pCTemporal.IdVendedor = pCComisionesTemporal.IdVendedor;
                pCTemporal.Orden = (long)pCComisionesTemporal.Orden;
                pCTemporal.Producto = pCComisionesTemporal.Producto;
                if (pCComisionesTemporal.MontoReal != null)
                {
                    pCTemporal.MontoReal = (decimal)pCComisionesTemporal.MontoReal;
                    if (pCComisionesTemporal.MontoReal != null)
                        pCTemporal.MontoRecibo = (decimal)pCComisionesTemporal.MontoReal;
                }

                if (pCComisionesTemporal.BsComision != null)
                    pCTemporal.BsComision = (decimal)pCComisionesTemporal.BsComision;
                pCTemporal.Porcentaje = 0;
                pCTemporal.PorcFlat = 0;
                if (pCComisionesTemporal.TotalVentasMes != null)
                    pCTemporal.TotalVentasMes = (decimal)pCComisionesTemporal.TotalVentasMes;
                if (pCComisionesTemporal.TotalCuotaMes != null)
                    pCTemporal.TotalCuotaMes = (decimal)pCComisionesTemporal.TotalCuotaMes;
                if (pCComisionesTemporal.IdTipoPago != null)
                    pCTemporal.IdTipoPago = (int)pCComisionesTemporal.IdTipoPago;
                pCTemporal.CantidadCuotasCumplidas = 0;
                pCTemporal.PeriodoDesde = periodoDesde;
                pCTemporal.PeriodoHasta = periodoHasta;

                pCTemporal.ComisionRangoCumplimientoCuotaGeneral = 0;
                pCTemporal.PorcRangoCumplimientoCuotaGeneral = 0;
                pCTemporal.FechaRegistro = DateTime.UtcNow;
                pCTemporal.DescripcionTipoPago = GetDesripcionTipoPago(pCTemporal.IdTipoPago);
                pCTemporal.MontoString = ToCurrencyString(pCTemporal.BsComision);
                pCTemporal.OrdenString = pCTemporal.Orden.ToString();
                pCTemporal.DocumentoString = pCTemporal.Documento.ToString();
                pCTemporal.MontoRealString = ToCurrencyString(pCTemporal.MontoReal);
                pCTemporal.IdPeriodo = proceso.IdPeriodo;
                pCTipoPago = _context.PCTipoPago.Where(t => t.Id == pCTemporal.IdTipoPago).FirstOrDefault();
                if (pCTipoPago != null)
                {
                    pCTemporal.AfectaBeneficio = pCTipoPago.AfectaBeneficio;
                }
                _context.PCTemporal.Add(pCTemporal);
            }
    



            _context.SaveChanges();
            
            //TODO AGREGAR CALCULO POR CONCESION
            
            decimal concesion = GetConcesion((long)pCComisionesTemporal.Orden);
            decimal factorConcesion = GetFactorConcesion(concesion);
            decimal totalComision = 0;
            decimal comision = 0;
            if (concesion > 0)
            {
                var detente = 0;
            }
            if (pCTipoPago.FlagCalcular && concesion>0 && pagaPlanActual)
            {
                
                var temporal =  _context.PCTemporal.Where(t => t.Documento == pCComisionesTemporal.Documento && t.Orden==pCComisionesTemporal.Orden).ToList();
                if (temporal.Count() > 0)
                {
                    decimal totalAfectaBeneficio = temporal.Where(x=> x.AfectaBeneficio==1).Sum(p => p.BsComision);
                    decimal totalNoAfectaBeneficio = temporal.Where(x=> x.AfectaBeneficio==0).Sum(p => p.BsComision);

                    comision = (totalNoAfectaBeneficio * factorConcesion)/100;
                 
                    if (totalNoAfectaBeneficio != 0)
                    {
                        pCComisionesTemporal.Porcentaje = factorConcesion;
                        pCComisionesTemporal.MontoReal = totalNoAfectaBeneficio;
                        CreaDetalleTemporalPotTipoPago(pCComisionesTemporal, 17, comision,(decimal)pCComisionesTemporal.MontoReal,concesion);
                    }
                    
                    comision = (totalAfectaBeneficio * factorConcesion)/100;
                    if (totalAfectaBeneficio != 0)
                    {
                        pCComisionesTemporal.Porcentaje = factorConcesion;
                        pCComisionesTemporal.MontoReal = totalAfectaBeneficio;
                        CreaDetalleTemporalPotTipoPago(pCComisionesTemporal, 16, comision,(decimal)pCComisionesTemporal.MontoReal,concesion);
                    }
                    
                }
                
            }
          



        }

        public PCHistorico GetHistorico(string transaccion,decimal documento,short linea,string producto,long orden,int idTipoPago)
        {
            PCHistorico pCHistorico = new PCHistorico();
            pCHistorico = _context.PCHistorico
                .Where(h => h.Transaccion == transaccion &&
                                                    h.Documento == documento && h.Linea == linea &&
                                                    h.Producto == producto && h.Orden == orden && h.IdTipoPago == idTipoPago)
                                             .FirstOrDefault();

            return pCHistorico;
        }
        public  decimal GetToTalPagadoHistorico(string transaccion, decimal documento, short linea, string producto, long orden, int idTipoPago)
        {
            // Ejecutamos la suma directamente en la base de datos
            var totalComision = _context.PCHistorico
                .Where(h => h.Transaccion == transaccion &&
                            h.Documento == documento &&
                            h.Linea == linea &&
                            h.Producto == producto &&
                            h.Orden == orden &&
                            h.IdTipoPago == idTipoPago)
                .Sum(h => h.BsComision);

            return totalComision;
        }


        public bool ExisteHistorico(PCTemporal pCTemporal)
        {
            bool existe = false;

            PCHistorico pCHistorico = new PCHistorico();
            pCHistorico = _context.PCHistorico.Where(h => h.Transaccion == pCTemporal.Transaccion &&
                                                      h.Documento == pCTemporal.Documento && h.Linea == pCTemporal.Linea &&
                                                      h.Producto == pCTemporal.Producto && h.Orden==pCTemporal.Orden && h.IdTipoPago == pCTemporal.IdTipoPago)
                                               .FirstOrDefault();
            if (pCHistorico == null)
            {
                existe = false;
            }
            else
            {
                existe = true;
            }

            return existe;

        }


        public bool CambioCuota(PCTemporal pCTemporal)
        {
            bool result = false;
            if (ExisteHistorico(pCTemporal))
            {

                if (pCTemporal.IdTipoPago == (int)TipoPagoEnum.CumplimientoCuotaGeneral)
                {
                    var ultimaCuota = UltimaCuotaDelDocumento(pCTemporal);
                    if (pCTemporal.TotalCuotaMes != ultimaCuota)
                    {
                        result = true;
                    }
                }
                if (pCTemporal.IdTipoPago == (int)TipoPagoEnum.CantidadCuotasCumplidas)
                {
                    var cantidaCuotaCumplida = UltimaCAntidadCuotaCumplida(pCTemporal);
                    if (pCTemporal.CantidadCuotasCumplidas != cantidaCuotaCumplida)
                    {
                        result = true;
                    }
                }
                return result;
            }


            return result;
        }
        public PCTemporal CacularDiferenciaPagar(PCTemporal pCTemporal)
        {
            decimal pagadoHistorico = 0;
            decimal diferenciaComision = 0;
            decimal ultimaCuota = 0;
            int cantidaCuotaCumplida = 0;
            PCSysFile pCSysfile = new PCSysFile();
            pCSysfile = _context.PCSysfile.FirstOrDefault();
            /*var cambioCuota = CambioCuota(pCTemporal);
            if (!cambioCuota)
            {
                pCTemporal.BsComision = diferenciaComision;
                return pCTemporal;
            }*/

            if (!ExisteHistorico(pCTemporal))
            {
                return pCTemporal;
            }
            else
            {

                pagadoHistorico = TotalPagadoDocumento(pCTemporal);
                var comision = pCTemporal.BsComision;
                diferenciaComision = comision - pagadoHistorico;


                bool EnTolerancia = IsWithin(diferenciaComision, pCSysfile.ToleranciaDesde, pCSysfile.ToleranciaHasta);
                if (EnTolerancia)
                {
                    diferenciaComision = 0;
                }

                if (diferenciaComision > 0)
                {
                    pCTemporal.BsComision = diferenciaComision;
                }
                else if (diferenciaComision == 0)
                {
                    pCTemporal.BsComision = 0;

                }
                else
                {

                    pCTemporal.BsComision = diferenciaComision;
                    if (pCTemporal.IdTipoPago == (int)TipoPagoEnum.CumplimientoCuotaGeneral)
                    {
                        ultimaCuota = UltimaCuotaDelDocumento(pCTemporal);
                        if (pCTemporal.TotalCuotaMes != ultimaCuota)
                        {
                            pCTemporal.BsComision = 0;
                        }
                    }
                    if (pCTemporal.IdTipoPago == (int)TipoPagoEnum.CantidadCuotasCumplidas)
                    {
                        cantidaCuotaCumplida = UltimaCAntidadCuotaCumplida(pCTemporal);
                        if (pCTemporal.CantidadCuotasCumplidas != cantidaCuotaCumplida)
                        {
                            pCTemporal.BsComision = diferenciaComision;
                        }
                    }

                }

                return pCTemporal;
            }


        }
        public decimal UltimaCuotaDelDocumento(PCTemporal pCTemporal)
        {
            decimal cuota = 0;

            PCHistorico pCHistorico = new PCHistorico();
            pCHistorico = _context.PCHistorico.Where(h => h.Transaccion == pCTemporal.Transaccion &&
                                                      h.Documento == pCTemporal.Documento && h.Linea == pCTemporal.Linea &&
                                                      h.Producto == pCTemporal.Producto && h.IdTipoPago == pCTemporal.IdTipoPago)
                                                      .OrderBy(h => h.FechaRegistro)
                                                      .FirstOrDefault();
            if (pCHistorico == null)
            {
                cuota = 0;
            }
            else
            {
                cuota = pCHistorico.TotalCuotaMes;
            }

            return cuota;

        }


        public bool PagarCantidadCuotasCumplidas(PCTemporal pCTemporal)
        {
            bool pagar = false;




            return pagar;

        }

        public int UltimaCAntidadCuotaCumplida(PCTemporal pCTemporal)
        {
            int cantidad = 0;

            PCHistorico pCHistorico = new PCHistorico();
            pCHistorico = _context.PCHistorico.Where(h => h.Transaccion == pCTemporal.Transaccion &&
                                                      h.Documento == pCTemporal.Documento && h.Linea == pCTemporal.Linea &&
                                                      h.Producto == pCTemporal.Producto && h.IdTipoPago == pCTemporal.IdTipoPago)
                                                      .OrderBy(h => h.FechaRegistro)
                                                      .FirstOrDefault();
            if (pCHistorico == null)
            {
                cantidad = 0;
            }
            else
            {
                cantidad = pCHistorico.CantidadCuotasCumplidas;
            }

            return cantidad;

        }

        public decimal TotalPagadoDocumento(PCTemporal pCTemporal)
        {
            decimal totalPagadoDocumento = 0;


            List<PCHistorico> pCHistorico = new List<PCHistorico>();
            pCHistorico = _context.PCHistorico.Where(h => h.Transaccion == pCTemporal.Transaccion &&
                                                      h.Documento == pCTemporal.Documento && h.Linea == pCTemporal.Linea &&
                                                      h.Producto == pCTemporal.Producto && h.Orden==pCTemporal.Orden && h.IdTipoPago == pCTemporal.IdTipoPago)
                                               .ToList();
            if (pCHistorico == null)
            {
                totalPagadoDocumento = 0;
            }
            else
            {

                foreach (var item in pCHistorico)
                {
                    totalPagadoDocumento = totalPagadoDocumento + item.BsComision;
                }
            }



            return totalPagadoDocumento;

        }
        public decimal PorcRangoCumplimientoCuotaGeneral(decimal PorcCumplimiento,bool pagaPlanActual)
        {

            decimal porc = 0;

            PCRangoCumplimientoCuotaGeneral pCRangoCumplimientoCuotaGeneral = new PCRangoCumplimientoCuotaGeneral();
            pCRangoCumplimientoCuotaGeneral = _context.PCRangoCumplimientoCuotaGeneral.Where(r => PorcCumplimiento >= r.Desde && PorcCumplimiento <= r.Hasta).FirstOrDefault();
            if (pCRangoCumplimientoCuotaGeneral != null)
            {
                if (pagaPlanActual)
                {
                    porc = pCRangoCumplimientoCuotaGeneral.Porcentaje;
                }
                else
                {
                    porc = pCRangoCumplimientoCuotaGeneral.PorcentajePlanAnterior;
                }
                
            }
            return porc;

        }
        public decimal PorcRangoCumplimientoCuotaGeneralGerente(decimal PorcCumplimiento)
        {

            decimal porc = 0;

            PCRangoCumplimientoCuotaGeneral pCRangoCumplimientoCuotaGeneral = new PCRangoCumplimientoCuotaGeneral();
            pCRangoCumplimientoCuotaGeneral = _context.PCRangoCumplimientoCuotaGeneral.Where(r => PorcCumplimiento >= r.Desde && PorcCumplimiento <= r.Hasta).FirstOrDefault();
            if (pCRangoCumplimientoCuotaGeneral != null)
            {
                porc = pCRangoCumplimientoCuotaGeneral.PorcentajeGerente;
            }
            return porc;

        }


        public int GetPeriodoOrden(long orden)
        {
            int result;
            var periodo = orden.ToString().Substring(3, 4);
            var month= periodo.Substring(0, 2);
            var year= periodo.Substring(2, 2);
            var monthYear = $"20{year}{month}";
            result = int.Parse(monthYear);
            return result;
        }
        public decimal PorcFlat(int IdSubcategoria,long orden,string producto,bool pagaPlanActual)
        {

       
            
            int IdTablaFlatComision = 0;
            decimal porcFlat = 0;

            //WSMY437 Tabla de Subcategoria de productos
            WSMY437 _WSMY437 = new WSMY437();

            PCFlatComision pCFlatComision = new PCFlatComision();

            _WSMY437 = _context.WSMY437.Find(IdSubcategoria);

            if (_WSMY437 != null)
            {
                IdTablaFlatComision = (int)_WSMY437.IdTablaFlatComision;

                pCFlatComision = _context.PCFlatComision.Find(IdTablaFlatComision);

                if (pCFlatComision != null)
                {
                    if (pagaPlanActual)
                    {
                        porcFlat = pCFlatComision.Porcentaje;
                    }
                    else
                    {
                        porcFlat = pCFlatComision.PorcentajePlanAnterior;
                    }
                   
                }
            }

            var productoPagaPorRango = ProductoPagaPorcentajePorRango(producto.Trim());
            if (productoPagaPorRango==true && pagaPlanActual)
            {
                var cantidadOrden = GetCantidadOrden(orden.ToString(), producto);
                porcFlat = GetPorcentajePorRango(producto, cantidadOrden);
            }


            return porcFlat;

        }
        public decimal PorcFlatGerente(int IdSubcategoria, string gerente,string producto="")
        {

            int IdTablaFlatComision = 0;
            decimal porcFlat = 0;

            //WSMY437 Tabla de Subcategoria de productos
            WSMY437 _WSMY437 = new WSMY437();

            PCFlatComisionGerente pCFlatComision = new PCFlatComisionGerente();

            _WSMY437 = _context.WSMY437.Find(IdSubcategoria);

            if (_WSMY437 != null)
            {
                IdTablaFlatComision = (int)_WSMY437.IdTablaFlatComision;

                pCFlatComision = _context.PCFlatComisionGerente.Where(f => f.IdFlatComision == IdTablaFlatComision && f.Gerente == gerente).FirstOrDefault();

                if (pCFlatComision != null)
                {
                    porcFlat = pCFlatComision.Porcentaje;
                }
            }
            var productoPagaPorRango = ProductoPagaPorcentajePorRango(producto);
            if (productoPagaPorRango==true)
            {
                porcFlat = 0;
            }


            return porcFlat;

        }
        public PCAñoMesOrden AñoOrden(string Orden,DateTime fechaIngreso)
        {

           // PCAñoMesOrden pCAñoMesOrden = new PCAñoMesOrden();
            PCAñoMesOrden result = new PCAñoMesOrden();
            _context.Database.ExecuteSqlCommand("PCAñoOrden @p0", Orden);

            var pcAñoMesOrden = _context.PCAñoMesOrden.Where(o => o.Orden == Orden).FirstOrDefault();
            if (pcAñoMesOrden == null)
            {
                result.Año = fechaIngreso.Year;
                result.Mes = fechaIngreso.Month;
                result.Orden = Orden;
            }
            else
            {
                result.Año = pcAñoMesOrden.Año;
                result.Mes = pcAñoMesOrden.Mes;
                result.Orden = pcAñoMesOrden.Orden;
                result.Concesion = pcAñoMesOrden.Concesion;
                result.Cantidad = pcAñoMesOrden.Cantidad;
            }



            return result;

        }
        public int SubcategoriaProducto(string Producto)
        {


            int Subcategoria = 0;
            _context.Database.ExecuteSqlCommand("PCSpProducto @p0", Producto.Trim());

            var pcProducto = _context.PCProducto.Where(o => o.Producto == Producto.Trim()).FirstOrDefault();
            if (pcProducto != null)
            {
                Subcategoria = pcProducto.IdSubcategoria;
            }


            return Subcategoria;

        }

        public string Right(string param, int length)
        {
            string result = param.Substring(param.Length - length, length);
            return result;
        }



        public bool IsWithin(decimal value, decimal minimum, decimal maximum)
        {
            bool result = false;
            if (value >= minimum && value <= maximum)
            {
                result = true;
            }
            return result;
        }


        public string GetDesripcionTipoPago(int idTipoPago)
        {
            string descripcion = "";
            var pCTipoPago = _context.PCTipoPago.Where(t => t.Id == idTipoPago).FirstOrDefault();
            if (pCTipoPago != null)
            {
                descripcion = pCTipoPago.Descripcion;
            }
            return descripcion;
        }
        public string ToCurrencyString(decimal d)
        {


            return String.Format("{0:0,0.0}", d);
        }


        public string Gerente(string Vendedor)
        {
            string Supervisor = "";
            PCVendedor pCVendedor = new PCVendedor();
            pCVendedor = _context.PCVendedor.Where(v => v.IdVendedor == Vendedor.Trim()).FirstOrDefault();
            if (pCVendedor != null)
            {
                Supervisor = pCVendedor.Supervisor;
            }

            return Supervisor;
        }

        public bool ClientePagaComisionDoble(string cliente, DateTime fechaOrden,bool pagaPlanActual)
        {

            _context.Database.ExecuteSqlCommand("PCSpActualizaCliente @p0", cliente);
            PCSysFile pCSysfile = new PCSysFile();
            pCSysfile = _context.PCSysfile.FirstOrDefault();
            int DiasNuevo = 0;
            int DiasReactivado = 0;

            if (pagaPlanActual)
            {
                DiasNuevo = pCSysfile.DiasClienteNuevo; 
                DiasReactivado = pCSysfile.DiasPagoDoble;

            }
            else
            {
                DiasNuevo = pCSysfile.DiasClienteNuevoPlanAnterior;
                DiasReactivado = pCSysfile.DiasPagoDoblePlanAnterior;
            }
            
            bool result = false;
            DateTime? FechaReactivacion;
            DateTime? FechaApertura;
            PCCliente pCCliente = new PCCliente();

            pCCliente = _context.PCCliente.Where(t => t.Cliente == cliente).FirstOrDefault();
            if (pCCliente != null)
            {
                FechaReactivacion = pCCliente.FechaReactivado;
                FechaApertura = pCCliente.F_Apertura;

                TimeSpan? ts = fechaOrden - FechaApertura;
                int diasApertura = ts.Value.Days;


                if (diasApertura <= DiasNuevo)
                {
                    result = true;
                }
                if (FechaReactivacion!=null)
                {
                    ts = fechaOrden - FechaReactivacion;
                    int diasUltimaCompra = ts.Value.Days;
                    if (diasUltimaCompra <= DiasReactivado)
                    {
                        result = true;
                    }
                }


                

            }


            return result;
        }

        public DateTime? GetfechaOrden(string orden)
        {
            try
            {
                _context.Database.ExecuteSqlCommand("PCAñoOrden @p0", orden);
                DateTime? result = null;
                PCAñoMesOrden pCAñoMesOrden = new PCAñoMesOrden();
                pCAñoMesOrden = _context.PCAñoMesOrden.Where(v => v.Orden == orden).FirstOrDefault();
                if (pCAñoMesOrden != null)
                {
                    result = pCAñoMesOrden.FechaOrden;
                }

                return result;
            }
            catch (Exception e)
            {
                var a = e.Message;
                return DateTime.Now;
            }
           
        }
        
     
        public decimal GetCantidadOrden(string orden,string producto)
        {
            _context.Database.ExecuteSqlCommand("PCAñoOrden @p0", orden);
            decimal result = 0;
            PCAñoMesOrden pCAñoMesOrden = new PCAñoMesOrden();
            pCAñoMesOrden = _context.PCAñoMesOrden.Where(v => v.Orden == orden && v.Producto==producto).FirstOrDefault();
            if (pCAñoMesOrden != null)
            {
                result = pCAñoMesOrden.Cantidad;
            }
          
            return result;
        }

        public decimal GetPorcentajePorRango(string producto, decimal cantidad)
        {
            decimal result = 0;
            var rango = _context.PCRangoComision
                .Where(x => x.Producto == producto && cantidad >= x.Desde && cantidad <= x.Hasta).FirstOrDefault();
            if (rango != null)
            {
                result = rango.Porcentaje;
            }
            return result;

        }
        public bool ProductoPagaPorcentajePorRango(string producto)
        {
            bool result = false;
            var rango = _context.PCRangoComision
                .Where(x => x.Producto == producto).FirstOrDefault();
            if (rango != null)
            {
                result = true;
            }
            return result;

        }
        
        
        
        

        public bool OrdenPignorada(string orden)
        {
            bool result = false;


            PCOrdenesPignoradas pCOrdenesPignoradas = new PCOrdenesPignoradas();
            pCOrdenesPignoradas = _context.PCOrdenesPignoradas.Where(v => v.Orden == orden).FirstOrDefault();
            if (pCOrdenesPignoradas != null)
            {
                result = true;
            }


            return result;

        }

        public void LimpiaCalculosNoValidos()
        {
            List<PCTemporal> pCTemporal = new List<PCTemporal>();
            pCTemporal = _context.PCTemporal.ToList();
            bool aplicaGerente = false;
            PCTipoPago pCTipoPago = new PCTipoPago();
            foreach (var item in pCTemporal)
            {
                pCTipoPago = _context.PCTipoPago.Where(t => t.Id == item.IdTipoPago).FirstOrDefault();
                aplicaGerente = pCTipoPago.AplicaGerente;

                if (PagaComicion(item.IdVendedor, aplicaGerente) == false || item.BsComision==0)
                {
                   
                    _context.PCTemporal.Remove(item);
                }
            }
            _context.SaveChanges();
            
        }


        public bool PagaComicion(string Vendedor,bool aplicaGerente)
        {
            bool paga = true;
            PCVendedor pCVendedor = new PCVendedor();
            pCVendedor = _context.PCVendedor.Where(v => v.IdVendedor == Vendedor.Trim()).FirstOrDefault();
            if (pCVendedor != null)
            {
                if (pCVendedor.Activo==false)
                {
                    return false;
                    
                }

                if (pCVendedor.Gerente == true && pCVendedor.NoPagarComision == true && aplicaGerente== true)
                {
                    return false;
                }
            }
            

            return paga;
        }

        
        #endregion

    }
}
