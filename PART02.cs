using System;

class Ticket
{
    private static int counter = 0;

    public int TicketId { get; }
    public string MovieName { get; set; }

    private decimal price;
    public decimal Price
    {
        get { return price; }
        set
        {
            if (value > 0)
                price = value;
        }
    }

    public decimal PriceAfterTax
    {
        get { return Price * 1.14m; }
    }

    public Ticket(string movieName, decimal price)
    {
        counter++;
        TicketId = counter;
        MovieName = movieName;
        Price = price;
    }

    public static int GetTotalTickets()
    {
        return counter;
    }

    public override string ToString()
    {
        return $"Ticket #{TicketId} | {MovieName} | Price: {Price} EGP | After Tax: {PriceAfterTax:F2} EGP";
    }
}


class StandardTicket : Ticket
{
    public string SeatNumber { get; set; }

    public StandardTicket(string movieName, decimal price, string seat)
        : base(movieName, price)
    {
        SeatNumber = seat;
    }

    public override string ToString()
    {
        return base.ToString() + $" | Seat: {SeatNumber}";
    }
}

class VIPTicket : Ticket
{
    public bool LoungeAccess { get; set; }
    public decimal ServiceFee { get; } = 50;

    public VIPTicket(string movieName, decimal price, bool loungeAccess)
        : base(movieName, price)
    {
        LoungeAccess = loungeAccess;
    }

    public override string ToString()
    {
        return base.ToString() +
               $" | Lounge: {(LoungeAccess ? "Yes" : "No")} | Service Fee: {ServiceFee} EGP";
    }
}

class IMAXTicket : Ticket
{
    public bool Is3D { get; set; }

    public IMAXTicket(string movieName, decimal price, bool is3D)
        : base(movieName, is3D ? price + 30 : price)
    {
        Is3D = is3D;
    }

    public override string ToString()
    {
        return base.ToString() +
               $" | IMAX 3D: {(Is3D ? "Yes" : "No")}";
    }
}

sealed class Projector
{
    public void Start()
    {
        Console.WriteLine("Projector started.");
    }

    public void Stop()
    {
        Console.WriteLine("Projector stopped.");
    }
}

class Cinema
{
    public string CinemaName { get; set; }

    private Projector projector = new Projector();
    private Ticket[] tickets = new Ticket[20];

    public Cinema(string name)
    {
        CinemaName = name;
    }

    public bool AddTicket(Ticket t)
    {
        for (int i = 0; i < tickets.Length; i++)
        {
            if (tickets[i] == null)
            {
                tickets[i] = t;
                return true;
            }
        }
        return false;
    }

    public void PrintAllTickets()
    {
        Console.WriteLine("\n========== All Tickets ==========\n");

        foreach (var t in tickets)
        {
            if (t != null)
                Console.WriteLine(t);
        }
    }

    public void OpenCinema()
    {
        Console.WriteLine("========== Cinema Opened ==========");
        projector.Start();
    }

    public void CloseCinema()
    {
        Console.WriteLine("\n========== Cinema Closed ==========");
        projector.Stop();
    }
}

static class BookingHelper
{
    private static int counter = 0;

    public static string GenerateBookingReference()
    {
        counter++;
        return $"BK-{counter}";
    }

    public static decimal CalcGroupDiscount(int numberOfTickets, decimal pricePerTicket)
    {
        decimal total = numberOfTickets * pricePerTicket;

        if (numberOfTickets >= 5)
            total *= 0.9m;

        return total;
    }
}

class Program
{
    static void Main()
    {
        Cinema cinema = new Cinema("Grand Cinema");

        cinema.OpenCinema();

        Ticket t1 = new StandardTicket("Inception", 120, "A-5");
        Ticket t2 = new VIPTicket("Avengers", 200, true);
        Ticket t3 = new IMAXTicket("Dune", 180, false);

        cinema.AddTicket(t1);
        cinema.AddTicket(t2);
        cinema.AddTicket(t3);

        cinema.PrintAllTickets();

        Console.WriteLine("\n========== Statistics ==========");
        Console.WriteLine("Total Tickets Created: " + Ticket.GetTotalTickets());

        Console.WriteLine("\nBooking Ref 1: " + BookingHelper.GenerateBookingReference());
        Console.WriteLine("Booking Ref 2: " + BookingHelper.GenerateBookingReference());

        Console.WriteLine("\nGroup Discount (5 x 100 EGP): " +
            BookingHelper.CalcGroupDiscount(5, 100) + " EGP (10% off)");

        cinema.CloseCinema();
    }
}
