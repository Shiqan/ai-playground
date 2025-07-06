namespace McpServer.Models;

public class ListingResponse
{
    public Price Price { get; set; }
    public List<KenmerkSection> KenmerkSections { get; set; }
    public ListingDescription ListingDescription { get; set; }
    public AddressDetails AddressDetails { get; set; }
    public Coordinates Coordinates { get; set; }
    public Promo Promo { get; set; }
    public FastView FastView { get; set; }
    public bool IsSoldOrRented { get; set; }
    public string ObjectType { get; set; }
    public string OfferingType { get; set; }
    public DateTime PublicationDate { get; set; }
    public ObjectInsights ObjectInsights { get; set; }
}


public class AddressDetails
{
    public string Title { get; set; }
    public string SubTitle { get; set; }
    public bool IsInternational { get; set; }
    public string NeighborhoodName { get; set; }
    public string NeighborhoodIdentifier { get; set; }
    public string City { get; set; }
    public string Province { get; set; }
    public string Country { get; set; }
    public string HouseNumber { get; set; }
    public string HouseNumberExtension { get; set; }
    public string PostCode { get; set; }
}

public class Blikvanger
{
    public string Text { get; set; }
}

public class Broker
{
    public int broker_id { get; set; }
    public string broker_association { get; set; }
}

public class Coordinates
{
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}

public class EnergyData
{
    public string EnergyLabel { get; set; }
}

public class FastView
{
    public string LivingArea { get; set; }
    public string PlotArea { get; set; }
    public string NumberOfBedrooms { get; set; }
    public string EnergyLabel { get; set; }
}

public class Kenmerk
{
    public int Index { get; set; }
    public string Id { get; set; }
    public string Label { get; set; }
    public string Value { get; set; }
    public string LabelStyle { get; set; }
    public List<Kenmerk> KenmerkenList { get; set; }
    public string EnergyLabel { get; set; }
}

public class KenmerkSection
{
    public int Index { get; set; }
    public string Id { get; set; }
    public string Title { get; set; }
    public List<Kenmerk> KenmerkenList { get; set; }
}

public class ListingDescription
{
    public string Title { get; set; }
    public string Description { get; set; }
}

public class ObjectInsights
{
    public string Views { get; set; }
    public string Saves { get; set; }
}

public class Price
{
    public string SellingPrice { get; set; }
    public int NumericSellingPrice { get; set; }
    public bool IsAuction { get; set; }
}

public class Promo
{
    public Blikvanger Blikvanger { get; set; }
}
