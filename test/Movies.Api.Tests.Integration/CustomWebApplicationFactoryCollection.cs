namespace Movies.Api.Tests.Integration;

[CollectionDefinition("WebApplicationFactory")]
public class CustomWebApplicationFactoryCollection : ICollectionFixture<CustomWebApplicationFactory>
{
    //This class has no code by default, it just allows us to re-use the CustomWebApplicationFactory between test classes.
}
