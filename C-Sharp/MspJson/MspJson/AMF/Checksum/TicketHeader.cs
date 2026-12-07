
namespace MspJson.AMF.Checksum
{
    public class TicketHeader
    {

        public string Ticket { get; set; }
        public string anyAttribute { get; set; }

        public TicketHeader(string ticket)
            => Ticket = ticket;

    }
}
