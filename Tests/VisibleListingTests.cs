using System.Text;
using GilBeacon;

internal static class VisibleListingTests
{
    public static int Run()
    {
        int checks = 0;
        void Check(bool ok)
        {
            checks++;
            if (!ok) throw new Exception($"Visible listing check {checks} failed.");
        }

        var cache = new ItemPriceCache();
        var rows = cache.Listings;
        var vendor = cache.Get(1, _ => new(144, false, true));
        string? Label(int i) => rows.GetLabel(i, vendor, out _, out _);
        rows.Begin(5, 8);
        rows.Set(5, 55, 159, 1, 0, false);
        rows.Set(6, 66, 99, 1, 4, false);
        rows.Set(7, 77, 99, 10, 49, false);
        Check(rows.Ordered().SequenceEqual([6, 7, 5]));
        var label = Label(6);
        Check(label == "+56 G" && Label(7) == "+551 G" && Label(5) == null);
        rows.Begin(5, 8);
        rows.Set(6, 66, 99, 1, 4, false);
        Check(ReferenceEquals(label, Label(6)));
        rows.Set(6, 66, 99, 1, 60, false);
        Check(Label(6) == null);
        rows.Set(6, 66, 99, 2, 60, false);
        Check(Label(6) == "+60 G");
        rows.Set(6, 66, 98, 2, 60, false);
        Check(Label(6) == "+62 G");
        rows.Set(5, 55, 10, 1, 0, false);
        Check(rows.Ordered().SequenceEqual([5, 6, 7]));
        rows.Set(6, 0, 0, 0, 0, false);
        Check(rows.Ordered().SequenceEqual([5, 7]));
        rows.Set(6, 111, 98, 2, 60, false);
        Check(rows.Ordered().SequenceEqual([5, 6, 7]) && Label(6) == "+62 G");
        rows.Begin(6, 7);
        Check(rows.Ordered().SequenceEqual([6]));
        rows.Begin(99, 100);
        rows.Set(99, 11, 10, 100, 0, false);
        Check(rows.Ordered().SequenceEqual([99]) && Label(99) == "+14,900 G");

        vendor = cache.Get(2, _ => new(100, true, false));
        Check(rows.Ordered().IsEmpty);
        rows.Begin(99, 100);
        rows.Set(99, 11, 10, 100, 0, false);
        Check(Label(99) == "+9,000 G");
        rows.Set(99, 11, 104, 1, 5, false);
        Check(Label(99) == null);
        rows.Set(99, 11, 104, 1, 5, true);
        Check(Label(99) == "+1 G");
        rows.Set(99, 11, 104, 1, 5, false);
        Check(Label(99) == null);
        cache.Clear();
        Check(rows.Ordered().IsEmpty);

        // Compare against an uncached, stable sort across partial pages, scrolls,
        // same-price replacements, and quantity/quality/tax-only changes.
        var random = new Random(719);
        var data = new (ulong id, uint price, uint count, uint tax, bool hq)[100];
        vendor = cache.Get(3, _ => new(100, true, false));
        int first = 0, end = 100;
        for (int frame = 0; frame < 2000; frame++)
        {
            if (frame % 8 == 7)
            {
                first = random.Next(100);
                end = Math.Min(100, first + random.Next(1, 21));
            }
            if (frame % 4 != 1)
            {
                int index = random.Next(first, end);
                data[index] = ((ulong)random.Next(6), (uint)random.Next(90, 115),
                    (uint)random.Next(1, 10), (uint)random.Next(15), random.Next(2) != 0);
            }
            rows.Begin(first, end);
            for (int i = first; i < end; i++)
            {
                var r = data[i];
                rows.Set(i, r.id, r.price, r.count, r.tax, r.hq);
            }
            var expected = Enumerable.Range(first, end - first).Where(i => data[i].id != 0)
                .OrderBy(i => data[i].price).ToArray();
            Check(rows.Ordered().SequenceEqual(expected));
            foreach (var i in rows.Ordered())
            {
                var r = data[i];
                var actual = rows.GetLabel(i, vendor, out uint count, out bool hq);
                ulong profit = Profit.Calculate(vendor.Price, r.price, r.count, r.tax, r.hq);
                Check(count == r.count && hq == r.hq && rows.Price(i) == r.price &&
                    actual == (profit == 0 ? null : $"+{profit} G"));
            }
        }

        foreach (var (text, price, ok) in new (string, uint, bool)[]
        {
            ("99 ギル", 99, true), ("1,234", 1234, true), ("1\u202f234", 1234, true),
            ("", 0, false), ("ギル", 0, false), ("0", 0, true), ("９９", 99, false),
            ("4,294,967,295", uint.MaxValue, true), ("4294967296", 0, false),
            ("18446744073709551616", 0, false), ("00000000000000000000000001", 1, true)
        })
        {
            Check(MarketReadiness.MatchesUtf8Row(Encoding.UTF8.GetBytes(text), "2"u8, true, price, 2, true) == ok);
            Check(MarketReadiness.MatchesRow(text, "2", true, price, 2, true) == ok);
        }
        Check(!MarketReadiness.MatchesUtf8Row("99"u8, "1"u8, false, 99, 1, true));
        Check(!MarketReadiness.MatchesUtf8Row("99"u8, "2"u8, true, 99, 1, true));
        Check(!MarketReadiness.MatchesUtf8Row("199"u8, "1"u8, true, 99, 1, true));
        return checks;
    }
}
