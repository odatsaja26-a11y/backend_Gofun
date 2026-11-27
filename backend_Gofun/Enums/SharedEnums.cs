namespace backend_Gofun.Enums
{

    public enum LookupMajorCodes
    {
        BookingStatus = 0,
        ExperienceCategory = 1,
        MoodType = 2,
        City = 3


    }
    public enum BookingStatus
    {
        Pending = 0,
        Confirmed = 1,
        Cancelled = 2,
        Completed = 3
    }

    public enum ExperienceCategory
    {

        Adventure = 0,
        EcoTourism = 1,
        Culture = 2,
        Diving = 3,
        FoodAndRelax = 4

    }

    public enum MoodType
    {
        Relaxed = 0,
        Adventurous = 1,
        Family = 2,
        Youth = 3,
        FoodAndRelax = 4
    }

    public enum City
    {

        Amman = 0,
        Irbid = 1,
        Ajloun = 2,
        Jerash = 3,
        Aqaba = 4,
        WadiRum = 5,
        Petra = 6,
        DeadSea = 7

    }
}
