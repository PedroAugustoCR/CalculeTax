using System.Text.Json;
using FluentAssertions;

namespace CalculaTaxa.Tests
{
  public class EndToEndTests
  {

    private static List<List<TaxOut>> ParseProgramOutput(string output)
    {
      // Cada linha é um array JSON de TaxOut
      var lines = output.Split('\n');
      var result = new List<List<TaxOut>>();

      foreach (var line in lines)
      {
        var arr = JsonSerializer.Deserialize<List<TaxOut>>(line);
        arr.Should().NotBeNull();
        result.Add(arr!);
      }
      return result;
    }
    
    [Fact]
    [Trait("Category", "E2E")]
    public void FullE2E_ProgramMain_Should_ReadStdin_And_WriteStdout()
    {
      var input = """
        [{"operation":"buy", "unit-cost":10.00, "quantity": 100},
        {"operation":"sell", "unit-cost":15.00, "quantity": 50},
        {"operation":"sell", "unit-cost":15.00, "quantity": 50}]
        [{"operation":"buy", "unit-cost":10.00, "quantity": 10000},
         {"operation":"sell", "unit-cost":20.00, "quantity": 5000},
         {"operation":"sell", "unit-cost":5.00, "quantity": 5000}]
        """;

      var originalIn = Console.In;
      var originalOut = Console.Out;
      try
      {
        var read = new StringReader(input);
        var write = new StringWriter();
        Console.SetIn(read);
        Console.SetOut(write);

        Program.Main(); // chama seu Main que usa Console.In/Out

        var output = write.ToString().Trim();
        var parsed = ParseProgramOutput(output);

        parsed.Should().HaveCount(2);
        parsed[0].Select(x => x.Tax).Should().BeEquivalentTo(new[] { 0m, 0m, 0m });
        parsed[1].Select(x => x.Tax).Should().BeEquivalentTo(new[] { 0m, 10000m, 0m });
      }
      finally
      {
        Console.SetIn(originalIn);
        Console.SetOut(originalOut);
      }
    }
  }
}

