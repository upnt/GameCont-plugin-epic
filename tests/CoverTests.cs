using System.IO;
using System.Text;

namespace GameCont.Plugin.Epic.Tests;

public sealed class CoverTests : IDisposable
{
    readonly string _dir = Directory.CreateTempSubdirectory("gamecont-test-").FullName;

    public void Dispose() => Directory.Delete(_dir, recursive: true);

    [Fact]
    public void Epic_covers_are_read_from_the_catalog()
    {
        var file = Path.Combine(_dir, "catcache.bin");
        File.WriteAllText(file, Convert.ToBase64String(Encoding.UTF8.GetBytes("""
            [
              {"id":"a","keyImages":[
                {"type":"DieselGameBoxTall","url":"https://cdn1.epicgames.com/tall.jpg"},
                {"type":"DieselGameBox","url":"https://cdn1.epicgames.com/wide.jpg"}]},
              {"id":"b","keyImages":[{"type":"DieselGameBox","url":"http://example.com/insecure.jpg"}]},
              {"id":"c"}
            ]
            """)));
        var covers = EpicScanner.ReadCovers(file);
        Assert.Equal("https://cdn1.epicgames.com/wide.jpg?w=640&h=360&resize=1", Assert.Single(covers).Value);
    }

    [Fact]
    public void Broken_epic_catalog_is_ignored()
    {
        var file = Path.Combine(_dir, "catcache.bin");
        File.WriteAllText(file, "not base64!");
        Assert.Empty(EpicScanner.ReadCovers(file));
    }
}
