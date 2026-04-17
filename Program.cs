using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace ControlCobranzas
{
    class Cobranza
    {
        public string Nombre { get; set; }
        public DateTime Vencimiento { get; set; }
        public double Monto { get; set; }
        public string Estado { get; set; }

        public Cobranza(string nombre, DateTime vencimiento, double monto, string estado)
        {
            Nombre = nombre;
            Vencimiento = vencimiento;
            Monto = monto;
            Estado = estado.ToLower().Trim();
        }
    }

    class ResumenCobranzas
    {
        public int TotalRegistros { get; set; }
        public int CantidadPagadas { get; set; }
        public int CantidadPendientes { get; set; }
        public int CantidadVencidas { get; set; }
        public double TotalPagado { get; set; }
        public double TotalPendiente { get; set; }
        public double TotalVencido { get; set; }
        public List<Cobranza> DetalleVencidas { get; set; }

        public ResumenCobranzas()
        {
            DetalleVencidas = new List<Cobranza>();
        }
    }

    class Program
    {
    static void Main(string[] args)
{
    string archivoCsv = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\cobranzas.csv"));
    string archivoReporte = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\reporte_cobranzas.txt"));

    List<Cobranza> registros = LeerCobranzasDesdeCsv(archivoCsv);

    if (registros.Count == 0)
    {
        Console.WriteLine("No se encontraron datos para procesar.");
        return;
    }

    ResumenCobranzas resumen = AnalizarCobranzas(registros);

    MostrarResumen(resumen);
    GenerarReporte(archivoReporte, resumen);

    Console.WriteLine();
    Console.WriteLine("Reporte generado correctamente en: " + archivoReporte);
}

        static List<Cobranza> LeerCobranzasDesdeCsv(string nombreArchivo)
        {
            List<Cobranza> lista = new List<Cobranza>();

            if (!File.Exists(nombreArchivo))
            {
                Console.WriteLine("Error: no se encontró el archivo " + nombreArchivo);
                return lista;
            }

            try
            {
                string[] lineas = File.ReadAllLines(nombreArchivo);

                if (lineas.Length <= 1)
                {
                    Console.WriteLine("El archivo CSV no contiene registros.");
                    return lista;
                }

                for (int i = 1; i < lineas.Length; i++)
                {
                    string linea = lineas[i].Trim();

                    if (linea == "")
                    {
                        continue;
                    }

                    string[] partes = linea.Split(',');

                    if (partes.Length != 4)
                    {
                        Console.WriteLine("Línea ignorada por formato inválido: " + linea);
                        continue;
                    }

                    string nombre = partes[0].Trim();
                    string fechaTexto = partes[1].Trim();
                    string montoTexto = partes[2].Trim();
                    string estado = partes[3].Trim();

                    DateTime vencimiento;
                    double monto;

                    bool fechaValida = DateTime.TryParseExact(
                        fechaTexto,
                        "yyyy-MM-dd",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out vencimiento
                    );

                    bool montoValido = double.TryParse(
                        montoTexto,
                        NumberStyles.Any,
                        CultureInfo.InvariantCulture,
                        out monto
                    );

                    if (!fechaValida || !montoValido)
                    {
                        Console.WriteLine("Línea ignorada por datos inválidos: " + linea);
                        continue;
                    }

                    Cobranza registro = new Cobranza(nombre, vencimiento, monto, estado);
                    lista.Add(registro);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al leer el archivo: " + ex.Message);
            }

            return lista;
        }

        static ResumenCobranzas AnalizarCobranzas(List<Cobranza> registros)
        {
            ResumenCobranzas resumen = new ResumenCobranzas();
            DateTime hoy = DateTime.Today;

            resumen.TotalRegistros = registros.Count;

            foreach (Cobranza registro in registros)
            {
                if (registro.Estado == "pagado")
                {
                    resumen.CantidadPagadas++;
                    resumen.TotalPagado += registro.Monto;
                }
                else if (registro.Estado == "pendiente")
                {
                    if (registro.Vencimiento < hoy)
                    {
                        resumen.CantidadVencidas++;
                        resumen.TotalVencido += registro.Monto;
                        resumen.DetalleVencidas.Add(registro);
                    }
                    else
                    {
                        resumen.CantidadPendientes++;
                        resumen.TotalPendiente += registro.Monto;
                    }
                }
            }

            return resumen;
        }

        static void MostrarResumen(ResumenCobranzas resumen)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("        REPORTE DE COBRANZAS");
            Console.WriteLine("========================================");
            Console.WriteLine("Total de registros: " + resumen.TotalRegistros);
            Console.WriteLine("Pagadas: " + resumen.CantidadPagadas);
            Console.WriteLine("Pendientes no vencidas: " + resumen.CantidadPendientes);
            Console.WriteLine("Vencidas: " + resumen.CantidadVencidas);
            Console.WriteLine();
            Console.WriteLine("Total pagado: " + resumen.TotalPagado.ToString("N2", CultureInfo.InvariantCulture));
            Console.WriteLine("Total pendiente: " + resumen.TotalPendiente.ToString("N2", CultureInfo.InvariantCulture));
            Console.WriteLine("Total vencido: " + resumen.TotalVencido.ToString("N2", CultureInfo.InvariantCulture));
        }

        static void GenerarReporte(string nombreArchivo, ResumenCobranzas resumen)
        {
            try
            {
                using (StreamWriter archivo = new StreamWriter(nombreArchivo))
                {
                    archivo.WriteLine("REPORTE DE COBRANZAS");
                    archivo.WriteLine("========================================");
                    archivo.WriteLine();

                    archivo.WriteLine("Total de registros: " + resumen.TotalRegistros);
                    archivo.WriteLine("Pagadas: " + resumen.CantidadPagadas);
                    archivo.WriteLine("Pendientes no vencidas: " + resumen.CantidadPendientes);
                    archivo.WriteLine("Vencidas: " + resumen.CantidadVencidas);
                    archivo.WriteLine();

                    archivo.WriteLine("Total pagado: " + resumen.TotalPagado.ToString("N2", CultureInfo.InvariantCulture));
                    archivo.WriteLine("Total pendiente: " + resumen.TotalPendiente.ToString("N2", CultureInfo.InvariantCulture));
                    archivo.WriteLine("Total vencido: " + resumen.TotalVencido.ToString("N2", CultureInfo.InvariantCulture));
                    archivo.WriteLine();

                    archivo.WriteLine("DETALLE DE CUOTAS VENCIDAS");
                    archivo.WriteLine("----------------------------------------");

                    if (resumen.DetalleVencidas.Count == 0)
                    {
                        archivo.WriteLine("No hay cuotas vencidas.");
                    }
                    else
                    {
                        foreach (Cobranza registro in resumen.DetalleVencidas)
                        {
                            archivo.WriteLine(
                                "Nombre: " + registro.Nombre +
                                " | Vencimiento: " + registro.Vencimiento.ToString("yyyy-MM-dd") +
                                " | Monto: " + registro.Monto.ToString("N2", CultureInfo.InvariantCulture) +
                                " | Estado: " + registro.Estado
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al generar el reporte: " + ex.Message);
            }
        }
    }
} 