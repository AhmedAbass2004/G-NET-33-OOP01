namespace oop__1;

enum TicketType
{
    Standard,
    VIP,
    IMAX
}

struct SeatLocatin
{
    public char Row { get; set; }
    public int Number { get; set; }
}

internal class Ticket
{
    public String MovieName { get; set; }
    public TicketType Type { get; set; }
    public SeatLocatin SeatLocation { get; set; }
    private double Price { get; set; }

    public Ticket(String movieName) : this(movieName, TicketType.Standard, 'A', 1, 50) { }

    public Ticket(
        string movieName,
        TicketType ticketType,
        char SeatRow,
        int SeatNumber,
        double price 
    )
    {
        MovieName = movieName;
        Type = ticketType;
        SeatLocation = new SeatLocatin { Row = SeatRow, Number = SeatNumber };
        Price = price;
    }

    public double CalcTotal(double taxPercentage)
    {
        return Price + (Price * taxPercentage / 100);
    }

    public void ApplyDiscount(ref double discountAmount)
    {
        if (discountAmount > 0 && discountAmount <= Price)
        {
            Price -= discountAmount;
            discountAmount = 0;
        }
    }

    public void PrintTicket()
    {
        Console.WriteLine($"Movie: {MovieName}");
        Console.WriteLine($"Type: {Type}");
        Console.WriteLine($"Seat: {SeatLocation.Row}{SeatLocation.Number}");
        Console.WriteLine($"Price: {Price}");
    }
}