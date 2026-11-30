using System.Net;

namespace PeopleFlow.Web.Services;

public sealed class CookieContainerHolder
{
    public CookieContainer Container { get; } = new();
}