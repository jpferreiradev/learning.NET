using System.Globalization;

Console.Clear();

//var data = new DateTime(2020,10,12,8,23,14);

var data = DateTime.Now; // Pegando a data de hoje;

Console.WriteLine(data);
Console.WriteLine(data.Year);
Console.WriteLine(data.Month);
Console.WriteLine(data.Day);
Console.WriteLine(data.Hour);
Console.WriteLine(data.Minute);
Console.WriteLine(data.Second);

Console.WriteLine(data.DayOfWeek); // DayofWeek é um enum 
Console.WriteLine((int)data.DayOfWeek); // Fazendo o casting para o int
Console.WriteLine(data.DayOfYear);

Console.WriteLine();
// Formatação de datas

// Y/M/D/h/s
var dataFormatada = String.Format("{0:y}", data);
var dataFormatada2 = String.Format("{0:M}", data);
var dataFormatada3 = String.Format("{0:yyyy/MM/dd}", data);
var dataFormatada4 = String.Format("{0:dd/MM/yyyy hh:mm:ss}", data);
var dataFormatada5 = String.Format("{0:d}", data); //d,T,f,g,y,r,s - formato json [r,s,u - Ficar ligado nessas] 



Console.WriteLine(dataFormatada);
Console.WriteLine(dataFormatada2);
Console.WriteLine(dataFormatada3);
Console.WriteLine("Data formato BR: " + dataFormatada4);
Console.WriteLine(dataFormatada5);

Console.WriteLine();
Console.WriteLine();
// Adicionando valores

//var dia = data.Day + 1; [Evitar]

// Mais recomendado
Console.WriteLine(data.AddDays(12));
Console.WriteLine(data.AddMonths(1));
Console.WriteLine(data.AddYears(1));

// Comparando datas

// Exemplo de data que pode ser nula
//DateTime? data = null;

if(data.Date == DateTime.Now.Date) // Aqui estamos comparando as datas
{
    Console.WriteLine("É igual...");

}

Console.WriteLine();
Console.WriteLine();
// Globalização 

//var pt = new System.Globalization.CultureInfo("pt-br");
var pt = new CultureInfo("pt-BR");
var pt2= new CultureInfo("pt-PT");
var en = new CultureInfo("en-US");
var en2 = new CultureInfo("en-UK");
var de = new CultureInfo("de-DE");
var jp = new CultureInfo("ja-JP");
var atual = CultureInfo.CurrentCulture;



Console.WriteLine(DateTime.Now.ToString("D",pt));
Console.WriteLine(DateTime.Now.ToString("D",en));
Console.WriteLine(DateTime.Now.ToString("D",jp));
Console.WriteLine(DateTime.Now.ToString("D",atual));

Console.WriteLine();
Console.WriteLine();

// TimeZone 

var dateTimeUTC = DateTime.UtcNow;

Console.WriteLine(DateTime.Now);
Console.WriteLine(dateTimeUTC);
Console.WriteLine(dateTimeUTC.ToLocalTime());

// Classe TimeZoneInfo

var timezoneAustralia = TimeZoneInfo.FindSystemTimeZoneById("Pacific/Auckland"); // time zone da australia 
Console.WriteLine(timezoneAustralia);

var horaAustralia = TimeZoneInfo.ConvertTimeFromUtc(dateTimeUTC, timezoneAustralia);

// País -> UTC || UTC <- País

Console.WriteLine(horaAustralia);

// Mostrando todos os timezones

var timeZones = TimeZoneInfo.GetSystemTimeZones();

//foreach(var timezone in timeZones)
//{
//    Console.WriteLine(timezone.Id);
//    Console.WriteLine(timezone);
//    Console.WriteLine(TimeZoneInfo.ConvertTimeFromUtc(dateTimeUTC,timezone));
//    Console.WriteLine("--------");
//}


// TimeSpan -> Unidade de medida

Console.WriteLine();
Console.WriteLine();

var timeSpan = new TimeSpan();

Console.WriteLine(timeSpan);

// TimeNineSpan em nanosegundos

var timeSpanNanosegundos = new TimeSpan(1);
Console.WriteLine(timeSpanNanosegundos);

var timeSpanHoraMinutoSegundo = new TimeSpan(5,12,8); // Escolhe uma hora, tem dia|hora|minuto|segundo|milisegundo
Console.WriteLine(timeSpanHoraMinutoSegundo);

var timeSpanDiaHoraMinutoSegundoMilissegundo = new TimeSpan(15, 12, 55, 8, 100);
Console.WriteLine(timeSpanDiaHoraMinutoSegundoMilissegundo);

// Exemplo calculo com timeSpan

Console.WriteLine(timeSpanDiaHoraMinutoSegundoMilissegundo.Days); // Quantidade de dias
Console.WriteLine(timeSpanDiaHoraMinutoSegundoMilissegundo.Add(new TimeSpan(12,0,0))); // Adicionando 12 dias

Console.WriteLine();
Console.WriteLine(" --------------------------");
// Finalizando 

// Quantos dias tem o mes
Console.WriteLine(DateTime.DaysInMonth(2020,2));
// Se é fim de semana ou não
static bool EFimDeSemana(DayOfWeek hoje)
{
    return hoje == DayOfWeek.Saturday || hoje == DayOfWeek.Sunday; // hoje é igual a sabado ou domingo
}

Console.WriteLine(EFimDeSemana(DateTime.Now.DayOfWeek));

// Se é horario de verão
Console.WriteLine(DateTime.Now.IsDaylightSavingTime());


Console.WriteLine();

Console.ReadKey();