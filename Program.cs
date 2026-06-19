using System;
using Spectre.Console;
using System.Globalization; // <- Asegúrate de que esté esta línea

// Asegurar que la consola use UTF-8 para símbolos monetarios
Console.OutputEncoding = System.Text.Encoding.UTF8;

// Forzar el formato de moneda a Pesos Dominicanos ($)
Thread.CurrentThread.CurrentCulture = new CultureInfo("es-DO");

// Título estilizado para dar la bienvenida al usuario
AnsiConsole.Write(
    new Rule("[bold blue]SISTEMA DE AMORTIZACIÓN DE PRÉSTAMOS[/]")
    {
        Justification = Justify.Left
    }
);
AnsiConsole.WriteLine();
// --- CAPTURA DE DATOS REQUERIDOS ---

// 1. Solicitar el Monto del préstamo (M)
decimal monto = AnsiConsole.Prompt(
    new TextPrompt<decimal>("[green]Ingrese el monto del préstamo (ej. 100000):[/]")
        .ValidationErrorMessage("[red]Por favor, ingrese un monto válido.[/]")
);

// 2. Solicitar la Tasa de Interés Anual (en porcentaje, ej. 18 para 18%)
double tasaAnualPorcentaje = AnsiConsole.Prompt(
    new TextPrompt<double>("[green]Ingrese la tasa de interés anual % (ej. 12 o 18):[/]")
        .ValidationErrorMessage("[red]Por favor, ingrese una tasa válida.[/]")
);

// 3. Solicitar el Plazo en meses (n)
int meses = AnsiConsole.Prompt(
    new TextPrompt<int>("[green]Ingrese el plazo en meses (ej. 12 o 24):[/]")
        .ValidationErrorMessage("[red]Por favor, ingrese un número de meses válido.[/]")
);

AnsiConsole.WriteLine();
// --- CÁLCULOS INICIALES ---

// 1. Obtener la tasa de interés mensual (i) en formato decimal
// Convertimos el double a decimal para que todos los cálculos monetarios sean precisos
double iDouble = (tasaAnualPorcentaje / 12) / 100;
decimal i = (decimal)iDouble;
// 2. Calcular la cuota fija (C) usando la fórmula 
// C = M * i * ((1 + i)^n / ((1 + i)^n - 1))
double basePotencia = (double)(1 + i);
double potencia = Math.Pow(basePotencia, meses);

decimal factorAmortizacion = (decimal)(potencia / (potencia - 1));
decimal cuotaFija = monto * i * factorAmortizacion;

// Redondeamos la cuota fija a 2 decimales 
cuotaFija = Math.Round(cuotaFija, 2);
// --- CONFIGURACIÓN DE LA TABLA CON SPECTRE.CONSOLE ---

var tablaAmortizacion = new Table()
    .Border(TableBorder.Rounded)
    .Title("[yellow]TABLA DE AMORTIZACIÓN[/]")
    .AddColumn(new TableColumn("[blue]No. de cuota[/]").Centered())
    .AddColumn(new TableColumn("[blue]Pago de cuota[/]").RightAligned())
    .AddColumn(new TableColumn("[blue]Interés a pagar[/]").RightAligned())
    .AddColumn(new TableColumn("[blue]Abono a capital[/]").RightAligned())
    .AddColumn(new TableColumn("[blue]Saldo[/]").RightAligned());
    // Variable para controlar el saldo restante mes a mes
decimal saldoPendiente = monto;

// Bucle para calcular los datos de cada mes
for (int periodo = 1; periodo <= meses; periodo++)
{
// A. Calcular el interés de este mes
    decimal interesMes = saldoPendiente * i;
    interesMes = Math.Round(interesMes, 2);
    
    // B. Calcular lo que realmente se abona a la deuda
    decimal abonoDeuda = cuotaFija - interesMes;
    abonoDeuda = Math.Round(abonoDeuda, 2);
    
    // C. Actualizar el saldo restando el abono
    saldoPendiente = saldoPendiente - abonoDeuda;
    saldoPendiente = Math.Round(saldoPendiente, 2);
// D. Agregar la fila con los resultados formateados como moneda (:C2)
    tablaAmortizacion.AddRow(
        periodo.ToString(),
        $"{cuotaFija:C2}",
        $"{interesMes:C2}",
        $"{abonoDeuda:C2}",
        $"{saldoPendiente:C2}"
    );
} // <- Esta es tu llave actual de cierre del ciclo 'for'

// --- IMPRIMIR LA TABLA FINAL EN LA CONSOLA ---
AnsiConsole.Write(tablaAmortizacion);
AnsiConsole.WriteLine();

