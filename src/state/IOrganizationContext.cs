namespace Reed
{
    public interface IOrganizationContext
    {
        string Slug { get; }

        OrganizationSettings Settings { get; }
    }
}