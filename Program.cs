using Taller01;

namespace Taller01
{
    /// <summary>
    /// Representa una hora del día (0-23h, 0-59min, 0-59seg, 0-999ms).
    /// </summary>
    public class Time
    {
        // ---------- Fields ----------
        private int _hour;
        private int _minute;
        private int _second;
        private int _millisecond;

        // ---------- Properties ----------
        // Cada setter valida el valor y lanza excepción si está fuera de rango.
        // El mensaje reproduce exactamente el formato exigido por el taller:
        // "The hour: 45, is not valid."
        public int Hour
        {
            get => _hour;
            set
            {
                if (!ValidHour(value))
                    throw new ArgumentException($"The hour: {value}, is not valid.");
                _hour = value;
            }
        }

        public int Minute
        {
            get => _minute;
            set
            {
                if (!ValidMinute(value))
                    throw new ArgumentException($"The minute: {value}, is not valid.");
                _minute = value;
            }
        }

        public int Second
        {
            get => _second;
            set
            {
                if (!ValidSecond(value))
                    throw new ArgumentException($"The second: {value}, is not valid.");
                _second = value;
            }
        }

        public int Millisecond
        {
            get => _millisecond;
            set
            {
                if (!ValidMillisecond(value))
                    throw new ArgumentException($"The millisecond: {value}, is not valid.");
                _millisecond = value;
            }
        }

        // ---------- Constructors (5 sobrecargas) ----------
        // Todos delegan en el constructor completo (this(...)), así la
        // validación vive en un único lugar: los setters de las propiedades.
        public Time() : this(0, 0, 0, 0) { }

        public Time(int hour) : this(hour, 0, 0, 0) { }

        public Time(int hour, int minute) : this(hour, minute, 0, 0) { }

        public Time(int hour, int minute, int second) : this(hour, minute, second, 0) { }

        public Time(int hour, int minute, int second, int millisecond)
        {
            // Se asigna Hour primero a propósito: si la hora es inválida
            // (como en t6 = new Time(45, -7, 90, -87)), la excepción se
            // lanza aquí mismo y nunca se llega a evaluar minute/second/ms.
            // Esto reproduce el output exacto: "The hour: 45, is not valid."
            Hour = hour;
            Minute = minute;
            Second = second;
            Millisecond = millisecond;
        }

        // ---------- Validaciones privadas ----------
        private bool ValidHour(int hour) => hour >= 0 && hour <= 23;
        private bool ValidMinute(int minute) => minute >= 0 && minute <= 59;
        private bool ValidSecond(int second) => second >= 0 && second <= 59;
        private bool ValidMillisecond(int millisecond) => millisecond >= 0 && millisecond <= 999;

        // ---------- Conversiones ----------
        // La comprobación "si la hora no es válida, retorna 0" es defensiva:
        // en la práctica un objeto Time nunca queda en estado inválido,
        // porque las propiedades ya lanzan excepción al construirlo.
        // Se deja explícita porque el enunciado la pide.
        public int ToMilliseconds()
        {
            if (!ValidHour(_hour) || !ValidMinute(_minute) || !ValidSecond(_second) || !ValidMillisecond(_millisecond))
                return 0;

            return ((_hour * 3600) + (_minute * 60) + _second) * 1000 + _millisecond;
        }

        public int ToSeconds() => ToMilliseconds() / 1000;

        public int ToMinutes() => ToSeconds() / 60;

        // ---------- Suma de tiempos ----------
        // Acarreo en cascada: milisegundos -> segundos -> minutos -> horas.
        // La hora final se normaliza con % 24 porque Time solo representa
        // una hora dentro de un día (0-23), nunca el día en sí.
        public Time Add(Time other)
        {
            int ms = _millisecond + other._millisecond;
            int carrySec = ms / 1000;
            ms %= 1000;

            int sec = _second + other._second + carrySec;
            int carryMin = sec / 60;
            sec %= 60;

            int min = _minute + other._minute + carryMin;
            int carryHour = min / 60;
            min %= 60;

            int hour = (_hour + other._hour + carryHour) % 24;

            return new Time(hour, min, sec, ms);
        }

        // Reutiliza el mismo acarreo que Add, pero en vez de normalizar la
        // hora, mira si la suma total de horas (antes del módulo) llega a 24.
        public bool IsOtherDay(Time other)
        {
            int ms = _millisecond + other._millisecond;
            int carrySec = ms / 1000;

            int sec = _second + other._second + carrySec;
            int carryMin = sec / 60;

            int min = _minute + other._minute + carryMin;
            int carryHour = min / 60;

            int hour = _hour + other._hour + carryHour;

            return hour >= 24;
        }

        // ---------- ToString ----------
        // Formato NO militar "HH:MM:ss.mmm tt".
        // Para la hora 0 el resultado esperado es "00...AM"
        // (no "12...AM"), por eso se usa hour % 12 sin el ajuste especial
        // de medianoche/mediodía que usarían relojes convencionales.
        public override string ToString()
        {
            int displayHour = _hour % 12;
            string period = _hour < 12 ? "AM" : "PM";
            return $"{displayHour:D2}:{_minute:D2}:{_second:D2}.{_millisecond:D3} {period}";
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        try
        {
            var t1 = new Time();
            var t2 = new Time(14);
            var t3 = new Time(9, 34);
            var t4 = new Time(19, 45, 56);
            var t5 = new Time(23, 3, 45, 678);

            var times = new List<Time> { t1, t2, t3, t4, t5 };

            foreach (Time time in times)
            {
                Console.WriteLine($"Time: {time}");
                Console.WriteLine($"\tMilliseconds: {time.ToMilliseconds(),15:N0}");
                Console.WriteLine($"\tSeconds     : {time.ToSeconds(),15:N0}");
                Console.WriteLine($"\tMinutes     : {time.ToMinutes(),15:N0}");
                Console.WriteLine($"\tAdd         : {time.Add(t3),15:N0}");
                Console.WriteLine($"\tIs Other day: {time.IsOtherDay(t4)}");
                Console.WriteLine();
            }

            var t6 = new Time(45, -7, 90, -87);
        }
        catch (Exception exception)
        {
            Console.WriteLine(exception.Message);
        }
    }
}