namespace DeluxeAuto.UITests.Infrastructure
{
    [CollectionDefinition(Name)]
    public sealed class UiCollection : ICollectionFixture<AppServer>
    {
        public const string Name = "UI";
    }
}
