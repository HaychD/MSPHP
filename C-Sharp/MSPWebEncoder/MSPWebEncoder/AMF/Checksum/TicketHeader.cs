
namespace MSPCS.AMF.Checksum
{
    public class TicketHeader(string? ticket)
    {

        public string? Ticket = ticket;
        public string? anyAttribute { get; set; }

    }
}
