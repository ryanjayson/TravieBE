namespace Trava.Domain.Enums
{

    public enum ActivityType
    {
        None = 0,
        Flight = 1,
        CheckIn = 2,
        CheckOut = 3,
        Taxi = 4,
        Cafe= 5,
        Food = 6,
        Walk = 7,
        Sightseeing = 8,
        Shopping = 9,
        Preparation = 10,
        Ride = 11,
        Rest = 12,

    }
    public enum ActivityStatus
    {
        Active = 1,
        Deleted = 0,
    }
}
