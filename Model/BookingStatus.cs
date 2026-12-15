using System.Text.Json.Serialization;
 
namespace BookingWebAPi.Model
{
    [JsonConverter(typeof(JsonStringEnumConverter<BookingStatus>))]
    public enum BookingStatus
    {
        [JsonStringEnumMemberName("függő")]
        Pending,
 
        [JsonStringEnumMemberName("megerősített")]
        Confirmed,
 
        [JsonStringEnumMemberName("bejelentkezett")]
        CheckedIn,
 
        [JsonStringEnumMemberName("kijelentkezett")]
        CheckedOut,
 
        [JsonStringEnumMemberName("lemondott")]
        Cancelled
    }
 
    public static class BookingStatusText
    {
        public static string ToText(this BookingStatus status)
        {
            switch (status)
            {
                case BookingStatus.Pending:
                    return "függő";
                case BookingStatus.Confirmed:
                    return "megerősített";
                case BookingStatus.CheckedIn:
                    return "bejelentkezett";
                case BookingStatus.CheckedOut:
                    return "kijelentkezett";
                case BookingStatus.Cancelled:
                    return "lemondott";
                default:
                    throw new ArgumentOutOfRangeException(nameof(status));
            }
        }
 
        public static BookingStatus Parse(string text)
        {
            switch (text)
            {
                case "függő":
                    return BookingStatus.Pending;
                case "megerősített":
                    return BookingStatus.Confirmed;
                case "bejelentkezett":
                    return BookingStatus.CheckedIn;
                case "kijelentkezett":
                    return BookingStatus.CheckedOut;
                case "lemondott":
                    return BookingStatus.Cancelled;
                default:
                    throw new ArgumentOutOfRangeException(nameof(text));
            }
        }
    }
}
