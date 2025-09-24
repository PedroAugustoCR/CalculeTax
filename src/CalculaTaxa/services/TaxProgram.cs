using System.Diagnostics;
using System.Text.Json;
using System.Text.RegularExpressions;
using CalculaTaxa;

public static class TaxProgram
{
    private class PositionState
    {
        public decimal Quantity { get; set; }
        public decimal Avg { get; set; }
        public decimal LossCarry { get; set; }
    }

    public static string ReceiveJson(string input)
    {
        var jsonInput = input.Trim();
        var result = ProcessJson(jsonInput);

        return result;
    }

    private static string ProcessJson(string input)
    {
        var lines = Regex.Split(input, @"(?<=\])\s*(?=\[)")
                         .Where(l => !string.IsNullOrWhiteSpace(l))
                         .ToArray();

            var outputs = new List<string>();
            foreach (var line in lines)
            {
                if (TryDeserialize<List<Operation>>(line.Trim(), out var ops))
                {
                    var taxes = CalculateTaxes(ops!);
                    outputs.Add(JsonSerializer.Serialize(taxes, GlobalJsonOptions.WriteOptions));
                }
            }
            return string.Join("\n", outputs);
    }

    private static bool TryDeserialize<T>(string json, out T? value)
    {
        try
        {
            value = JsonSerializer.Deserialize<T>(json, GlobalJsonOptions.ReadOptions);
            return value is not null;
        }
        catch
        {
            value = default;
            return false;
        }
    }

    private static List<TaxOut> CalculateTaxes(List<Operation> operations)
    {
        var result = new List<TaxOut>();

        var positionState = new PositionState();

        foreach (var op in operations)
        {
            decimal tax = 0.0m;

            if (op.Type.Equals("buy"))
            {
                var newQuantity = positionState.Quantity + op.Quantity;

                positionState.Avg = (positionState.Quantity == 0m)
                         ? op.UnitCost
                         : ((positionState.Quantity * positionState.Avg) + (op.Quantity * op.UnitCost)) / newQuantity;

                positionState.Quantity = newQuantity;
            }
            else if (op.Type.Equals("sell"))
            {
                var profitOrLoss = (op.UnitCost - positionState.Avg) * op.Quantity;
                if (profitOrLoss < 0.0m)
                {
                    positionState.LossCarry += -profitOrLoss;
                    tax = 0.0m;
                }
                else
                {
                    if (op.UnitCost * op.Quantity <= 20000m)
                    {
                        tax = 0.0m;
                    }
                    else
                    {
                        var taxable = Math.Max(0m, profitOrLoss - positionState.LossCarry);
                        positionState.LossCarry = Math.Max(0m, positionState.LossCarry - profitOrLoss);
                        tax = 0.2m * taxable;
                    }
                }

                positionState.Quantity -= op.Quantity;
                if (positionState.Quantity == 0m)
                    positionState.Avg = 0m;
            }

            result.Add(new TaxOut { Tax = tax });
        }

        return result;
    }
}