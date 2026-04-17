namespace Trava.Domain.Enums

{
    public enum DestinationType
    {
        Local = 0,
        Domestic = 1,
        International = 2,
        MultipleDestinationType = 3,
    }

    public enum TravelType
    {
        None = 0,
        Event = 1,
        Ride = 2,
        Camp = 3,
        Hike = 4,
        Bike = 5,
        OutOfTheCountry = 6,
    }

    public enum Status
    {
        Draft = 0,
        Upcoming = 1,
        Ongoing = 2,
        Completed = 3,
        Archieved = 4,
        Cancelled = 5,
        Deleted = 6,
    }

    public enum AdventureType
    {
        Camper = 1,
        MotoCamper = 2,
        MotoRider = 3,
        Hiker  = 4,
        Climber  = 5,
        Biker = 6,
        Backpacker = 7,
    }

    public enum TravelRole
    {
        Admin = 1,
        Coordinator = 2,
        Viewer = 3,
    }
}
