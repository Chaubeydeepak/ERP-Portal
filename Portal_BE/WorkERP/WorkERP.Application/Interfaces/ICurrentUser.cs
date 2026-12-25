namespace WorkERP.Application.Interfaces
{
    // The user of the current request. Empty at startup and for anonymous requests.
    public interface ICurrentUser
    {
        Guid? UserId { get; }
        string? Name { get; }
        bool Can(string permission);
    }
}
