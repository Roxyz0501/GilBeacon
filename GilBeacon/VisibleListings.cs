using System.Globalization;

namespace GilBeacon;

// Owned by ItemPriceCache. No native references, coordinates or UI match results
// survive a frame. Listing indices are bounded by MarketReadiness.CanDraw.
internal sealed class VisibleListings
{
    private struct Row
    {
        public ulong Id;
        public uint Price, Quantity, Tax;
        public bool Hq, Evaluated;
        public string? Label;
    }

    private readonly Row[] rows = new Row[100];
    private readonly int[] order = new int[100];
    private int first, end, count;
    private bool sortNeeded;

    public void Clear()
    {
        Array.Clear(rows);
        first = end = count = 0;
        sortNeeded = false;
    }

    public void Begin(int start, int limit)
    {
        sortNeeded |= first != start || end != limit;
        first = start;
        end = limit;
    }

    // Supply every visible slot, including id 0 for missing or excluded listings.
    public void Set(int index, ulong id, uint price, uint quantity, uint tax, bool hq)
    {
        ref var row = ref rows[index];
        if (id == 0)
        {
            if (row.Id != 0) { row = default; sortNeeded = true; }
            return;
        }
        if (row.Id == 0 || row.Price != price) sortNeeded = true;
        else if (row.Id == id && row.Quantity == quantity && row.Tax == tax && row.Hq == hq) return;
        row = new Row { Id = id, Price = price, Quantity = quantity, Tax = tax, Hq = hq };
    }

    public ReadOnlySpan<int> Ordered()
    {
        if (sortNeeded)
        {
            count = 0;
            for (int i = first; i < end; i++)
            {
                if (rows[i].Id == 0) continue;
                int at = count++;
                while (at > 0 && rows[order[at - 1]].Price > rows[i].Price)
                {
                    order[at] = order[at - 1];
                    at--;
                }
                order[at] = i;
            }
            sortNeeded = false;
        }
        return order.AsSpan(0, count);
    }

    public uint Price(int index) => rows[index].Price;

    public string? GetLabel(int index, VendorInfo vendor, out uint quantity, out bool hq)
    {
        ref var row = ref rows[index];
        quantity = row.Quantity;
        hq = row.Hq;
        if (!row.Evaluated)
        {
            ulong profit = Profit.Calculate(vendor.Price, row.Price, quantity, row.Tax, hq, vendor.Materia);
            row.Label = profit == 0 ? null : "+" + profit.ToString("N0", CultureInfo.InvariantCulture) + " G";
            row.Evaluated = true;
        }
        return row.Label;
    }
}
