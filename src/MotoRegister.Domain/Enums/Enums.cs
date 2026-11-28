namespace MotoRegister.Domain.Enums;

public enum MotorcycleCategory
{
    Naked, Sport, Touring, SportTouring, Cruiser, Custom,
    Adventure, Enduro, Motocross, Supermoto, Scooter, Classic, Other
}

public enum EngineLayout
{
    Single, SplitSingle,
    ParallelTwin, VTwin, LTwin, BoxerTwin, TandemTwin,
    InlineThree, VThree, WThree,
    InlineFour, VFour, SquareFour, BoxerFour,
    VFive,
    InlineSix, VSix, BoxerSix,
    VEight,
    UEngine, Radial, Wankel, Turbine, Electric,
    Other
}

public enum StrokeType
{
    TwoStroke, FourStroke, None
}

public enum CoolingType
{
    Air, OilAir, Liquid
}

public enum AspirationType
{
    NaturallyAspirated, Turbocharged, Supercharged
}

public enum FuelType
{
    Petrol, Diesel, Methanol, Ethanol, FlexFuel,
    Lpg, Cng, Hydrogen, Electric, Hybrid,
    Other
}

public enum FinalDriveType
{
    Chain, Belt, Shaft
}