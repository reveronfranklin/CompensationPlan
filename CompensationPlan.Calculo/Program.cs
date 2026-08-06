using Compensaction.Share;
using CompensationPlan.Calculo.Bussines;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using Timer = System.Timers.Timer;

namespace CompensationPlan.Calculo
{
    class Program
    {
        private static Timer _timer;
        private static SemaphoreSlim _processLock = new SemaphoreSlim(1, 1);
        private static CancellationTokenSource _cancellationTokenSource;

        static void SetTimer()
        {
            _timer = new Timer(2000);
            _timer.Elapsed += TimeronElapsed;
            _timer.AutoReset = true;
            _timer.Enabled = true;
        }

        private static async void TimeronElapsed(object sender, ElapsedEventArgs e)
        {
            Console.WriteLine($"timer event raised at {e.SignalTime}");
            await OnTimedEvent();
        }

        static void Main(string[] args)
        {
            bool procesando = false;
            Console.WriteLine("Aplication Started");
            Console.WriteLine("Press any key to exit");
            
            _cancellationTokenSource = new CancellationTokenSource();
            
            var time = new System.Threading.Timer(async obj => 
            {
                Console.WriteLine($"System.Threading.Timer event raised at:{DateTime.UtcNow:F}");
                
                if (procesando == false)
                {
                    procesando = true;
                    await OnTimedEvent();
                    procesando = false;
                }
            }, null, TimeSpan.FromSeconds(20), TimeSpan.FromSeconds(20));
            
            Console.ReadLine();
            _cancellationTokenSource.Cancel();
        }

        private static async Task OnTimedEvent()
        {
            // Usamos un semáforo para evitar múltiples ejecuciones simultáneas
            if (!await _processLock.WaitAsync(0))
            {
                Console.WriteLine("Proceso ya en ejecución, omitiendo...");
                return;
            }

            try
            {
                using (var db = new LocalDbContext())
                {
                    Console.WriteLine("Iniciado");
                    CalcularComision calcularComision = new CalcularComision(db);
                    var proceso = db.PCProceso.FirstOrDefault();
                    
                    if (proceso != null)
                    {
                        if (proceso.Iniciado == false && proceso.Accion == 1)
                        {
                            DateTime inicio = DateTime.Now;

                            proceso.Iniciado = true;
                            proceso.RegistrosProcesados = 0;
                            proceso.RegistrosCerrados = 0;
                            await db.SaveChangesAsync();
                            
                            await db.Database.ExecuteSqlCommandAsync("PCLimpiaTemporal @p0", "");
                            calcularComision.extraerDatos(proceso.Desde, proceso.Hasta, proceso.UsuarioRegistro);

                            var pCTemporal = await db.PCComisionesTemporal.ToListAsync();
                            
                            if (pCTemporal.Any())
                            {
                                proceso.TotalReg = pCTemporal.Count;
                                await db.SaveChangesAsync();

                                var temporal = pCTemporal.ToList();
                                //var temporal = pCTemporal.Where(x=>x.Documento==363509 && x.Linea==3).ToList();
                                int totalProcessed = 0;
                                object lockObject = new object();

                                // CONCURRENCIA: Procesamiento paralelo de recibos
                                var parallelOptions = new ParallelOptions
                                {
                                    MaxDegreeOfParallelism = 36, //Environment.ProcessorCount, // Usa todos los cores disponibles
                                    CancellationToken = _cancellationTokenSource.Token
                                };

                                try
                                {
                                    await Task.Run(() =>
                                    {
                                        Parallel.ForEach(temporal, parallelOptions, (item) =>
                                        {
                                            // Verificar cancelación
                                            parallelOptions.CancellationToken.ThrowIfCancellationRequested();

                                            int currentCount = 0;
                                            lock (lockObject)
                                            {
                                                totalProcessed++;
                                                currentCount = totalProcessed;
                                            }

                                            proceso.RegistrosProcesados = currentCount;
                                            Console.WriteLine($"Calculando el reg Nro:{item.Id} RC: {item.Documento} (Hilo: {Thread.CurrentThread.ManagedThreadId})");

                                            try
                                            {
                                                // Crear un nuevo contexto para cada hilo (IMPORTANTE)
                                                using (var threadLocalDb = new LocalDbContext())
                                                {
                                                    var threadLocalCalcularComision = new CalcularComision(threadLocalDb);
                                                    threadLocalCalcularComision.CalcularRecibo(item.Id);
                                                }
                                            }
                                            catch (Exception ex)
                                            {
                                                Console.WriteLine($"Error Calculando el reg Nro:{item.Id} RC: {item.Documento}: {ex.Message}");
                                            }

                                            // Actualizar progreso periódicamente (cada 100 registros)
                                            if (currentCount % 100 == 0)
                                            {
                                                lock (lockObject)
                                                {
                                                    // Usar el contexto principal para actualizar el progreso
                                                    using (var updateDb = new LocalDbContext())
                                                    {
                                                        var updateProceso = updateDb.PCProceso.FirstOrDefault();
                                                        if (updateProceso != null)
                                                        {
                                                            updateProceso.RegistrosProcesados = currentCount;
                                                            updateDb.SaveChanges();
                                                        }
                                                    }
                                                }
                                            }
                                        });
                                    });
                                }
                                catch (OperationCanceledException)
                                {
                                    Console.WriteLine("Proceso cancelado por el usuario.");
                                    proceso.Iniciado = false;
                                    await db.SaveChangesAsync();
                                    return;
                                }

                                // Actualizar progreso final
                                using (var finalUpdateDb = new LocalDbContext())
                                {
                                    var finalProceso = finalUpdateDb.PCProceso.FirstOrDefault();
                                    if (finalProceso != null)
                                    {
                                        finalProceso.RegistrosProcesados = totalProcessed;
                                        await finalUpdateDb.SaveChangesAsync();
                                    }
                                }

                                // Continuar con el resto del proceso
                                calcularComision.LimpiaCalculosNoValidos();
                                calcularComision.LimpiaMercaderia(proceso.Desde, proceso.Hasta, proceso.UsuarioRegistro);
                            }

                            DateTime final = DateTime.Now;
                            TimeSpan duracionProceso = final - inicio;
                            proceso.Duracion = (int)duracionProceso.TotalMinutes;

                            proceso.Culminado = true;
                            proceso.Iniciado = false;
                            proceso.Accion = 0;
                            await db.SaveChangesAsync();
                            
                            await db.Database.ExecuteSqlCommandAsync("PCSpResumenComisionTemporal @p0", "");
                        }

                        if (proceso.Iniciado == false && proceso.Accion == 2)
                        {
                            proceso.Iniciado = true;
                            await db.SaveChangesAsync();

                            try
                            {
                                calcularComision.Cierre();
                                await db.Entry(proceso).ReloadAsync();
                            }
                            catch (Exception ex)
                            {
                                await db.Entry(proceso).ReloadAsync();
                                proceso.Iniciado = false;
                                proceso.Culminado = false;
                                proceso.Accion = 2;
                                await db.SaveChangesAsync();
                                throw new InvalidOperationException(
                                    $"Error cerrando el periodo {proceso.IdPeriodo}: {ex.InnerException?.Message ?? ex.Message}",
                                    ex);
                            }
                        }
                    }

                    Console.WriteLine("Culminado");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en el proceso: {ex.Message}");
            }
            finally
            {
                _processLock.Release();
            }
        }
    }
}
