using System.Text.Json;
using FluentAssertions;

namespace CalculaTaxa.Tests
{
    [Trait("Category","Unit")]
    public class UnitTests
    {
        private static List<List<TaxOut>> ParseProgramOutput(string output)
        {
            var lines = output.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var result = new List<List<TaxOut>>(lines.Length);

            foreach (var line in lines)
            {
                var arr = JsonSerializer.Deserialize<List<TaxOut>>(line);
                arr.Should().NotBeNull();
                result.Add(arr!);
            }
            return result;
        }

        [Fact]
        public void SingleArray_Should_Return_AllTaxes()
        {
            var input = """
            [{"operation":"buy","unit-cost":10.00,"quantity":100},
             {"operation":"sell","unit-cost":15.00,"quantity":50},
             {"operation":"sell","unit-cost":15.00,"quantity":50}]
            """;

            var output = TaxProgram.ReceiveJson(input);
            var parsed = ParseProgramOutput(output);

            parsed.Should().HaveCount(1);
            parsed[0].Select(x => x.Tax).Should().BeEquivalentTo(new[] { 0m, 0m, 0m });
        }

        [Fact]
        public void Exemption_When_Gross_Is_Exactly_20000_Should_Be_TaxFree()
        {
            var input = """
            [{"operation":"buy","unit-cost":10.00,"quantity":1000},
             {"operation":"sell","unit-cost":20.00,"quantity":1000}]
            """;

            var output = TaxProgram.ReceiveJson(input);
            var parsed = ParseProgramOutput(output);

            parsed.Should().HaveCount(1);
            parsed[0].Select(x => x.Tax).Should().BeEquivalentTo(new[] { 0m, 0m });
        }

        [Fact]
        public void Tax_When_Gross_Is_Over_20000_Should_Apply_20Percent_On_Profit_After_LossCarry()
        {
            var input = """
            [{"operation":"buy","unit-cost":10.00,"quantity":10000},
             {"operation":"sell","unit-cost":20.00,"quantity":5000},
             {"operation":"sell","unit-cost":5.00,"quantity":5000}]
            """;

            var output = TaxProgram.ReceiveJson(input);
            var parsed = ParseProgramOutput(output);

            parsed.Should().HaveCount(1);
            parsed[0].Select(x => x.Tax).Should().BeEquivalentTo(new[] { 0m, 10000m, 0m });
        }

        [Fact]
        public void LossCarry_Should_Offset_Future_Profit()
        {
            var input = """
            [{"operation":"buy","unit-cost":10.00,"quantity":100},
             {"operation":"sell","unit-cost":5.00,"quantity":100},
             {"operation":"buy","unit-cost":10.00,"quantity":100},
             {"operation":"sell","unit-cost":12.00,"quantity":100}]
            """;

            var output = TaxProgram.ReceiveJson(input);
            var parsed = ParseProgramOutput(output);

            parsed.Should().HaveCount(1);
            parsed[0].Select(x => x.Tax).Should().BeEquivalentTo(new[] { 0m, 0m, 0m, 0m });
        }
    }
}
