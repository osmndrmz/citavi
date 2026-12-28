namespace CitaviMcp.AddOn.Tests
{
    public class CategoryNameTests
    {
        [Fact]
        public void LooseNameDropsIconGlyphsAndExtraSpaces()
        {
            Assert.True(CitaviContext.LooseName("\uE10BTerim Meselesi ve \u0130lliyet Teriminin Tercihi") == "Terim Meselesi ve \u0130lliyet Teriminin Tercihi");
            Assert.True(CitaviContext.LooseName("\uE1DF Kaynak Tarama") == "Kaynak Tarama");
            Assert.True(CitaviContext.LooseName("  Fiil \u200B ") == "Fiil");
            Assert.True(CitaviContext.LooseName("I\u0307lliyet") == "\u0130lliyet");
            Assert.True(CitaviContext.LooseName("\uE10B") == "");
        }
    }
}
