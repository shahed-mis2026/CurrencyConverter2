using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;

namespace CurrencyConverter2
{
    // منطق التحويل لحاله، بعيد عن الأزرار
    public static class CurrencyService
    {
        public static decimal Convert(decimal amount, string from, string to, DayRates day)
        {
            return amount * (day.Rates[to] / day.Rates[from]);
        }
    }

    // المفضلة بالذاكرة فقط
    public static class FavoriteStore
    {
        public static List<Tuple<string, string>> Pairs = new List<Tuple<string, string>>();

        public static bool Add(string from, string to)
        {
            var pair = Tuple.Create(from, to);
            if (Pairs.Contains(pair)) return false;
            Pairs.Add(pair);
            return true;
        }
    }

    public class ConvertScreen : BaseScreen
    {
        private ComboBox from = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200 };
        private ComboBox to = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200 };
        private TextBox amount = new TextBox { Width = 200, Text = "100" };
        private TextBox result = new TextBox { Width = 200, ReadOnly = true };
        private Label rate = new Label { AutoSize = true };
        private DayRates day;

        public override string Title { get { return "تحويل العملات"; } }

        public ConvertScreen(string source = "USD", string target = "ILS")
        {
            var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
            AddRow(table, "من عملة", from);
            AddRow(table, "المبلغ", amount);
            AddRow(table, "إلى عملة", to);
            AddRow(table, "المبلغ بعد التحويل", result);

            var swap = new Button { Text = "تبديل العملات", AutoSize = true };
            var convert = new Button { Text = "تحويل", AutoSize = true };
            var favorite = new Button { Text = "إضافة للمفضلة", AutoSize = true };
            AddRow(table, "", swap);
            AddRow(table, "", convert);
            AddRow(table, "", favorite);
            AddRow(table, "", rate);

            Controls.Add(table);
            AddTitle();

            if (RateArchive.Days.Count == 0) { rate.Text = "لا توجد أسعار"; return; }
            day = RateArchive.Days.Values[RateArchive.Days.Count - 1];
            AddRow(table, "أحدث تاريخ", new Label
            {
                AutoSize = true,
                Text = day.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
            });

            foreach (string code in day.Rates.Keys)
            {
                from.Items.Add(code);
                to.Items.Add(code);
            }
            from.SelectedItem = source;
            to.SelectedItem = target;

            from.SelectedIndexChanged += (s, e) => Calculate();
            to.SelectedIndexChanged += (s, e) => Calculate();
            amount.TextChanged += (s, e) => Calculate();
            convert.Click += (s, e) =>
            {
                if (!Calculate()) MessageBox.Show("أدخلي مبلغاً رقمياً غير سالب");
            };
            swap.Click += (s, e) =>
            {
                object old = from.SelectedItem;
                from.SelectedItem = to.SelectedItem;
                to.SelectedItem = old;
            };
            favorite.Click += (s, e) =>
            {
                if (from.SelectedItem == null || to.SelectedItem == null) return;
                bool added = FavoriteStore.Add(from.Text, to.Text);
                MessageBox.Show(added ? "تمت الإضافة" : "الزوج موجود مسبقاً");
            };
            Calculate();
        }

        private void AddRow(TableLayoutPanel table, string text, Control control)
        {
            table.Controls.Add(new Label { Text = text, AutoSize = true });
            table.Controls.Add(control);
        }

        private bool Calculate()
        {
            decimal value;
            result.Text = "";
            if (from.SelectedItem == null || to.SelectedItem == null) return false;
            if (!decimal.TryParse(amount.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out value)
                || value < 0) return false;

            decimal total = CurrencyService.Convert(value, from.Text, to.Text, day);
            decimal one = CurrencyService.Convert(1, from.Text, to.Text, day);
            result.Text = total.ToString("0.0000", CultureInfo.InvariantCulture) + " " + to.Text;
            rate.Text = "1 " + from.Text + " = " + one.ToString("0.000000", CultureInfo.InvariantCulture) + " " + to.Text;
            return true;
        }
    }

    public class FavoritesScreen : BaseScreen
    {
        private DataGridView grid = new DataGridView();

        public override string Title { get { return "التحويلات المفضلة"; } }

        public FavoritesScreen(Action<string, string> use)
        {
            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.Columns.Add("from", "من عملة");
            grid.Columns.Add("to", "إلى عملة");

            var useButton = new Button { Text = "استخدام الزوج", AutoSize = true };
            var delete = new Button { Text = "حذف المحدد", AutoSize = true };
            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 45 };
            bar.Controls.Add(useButton);
            bar.Controls.Add(delete);

            useButton.Click += (s, e) => UseRow(use);
            grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) UseRow(use); };
            delete.Click += (s, e) =>
            {
                if (grid.CurrentRow == null) return;
                FavoriteStore.Pairs.RemoveAt(grid.CurrentRow.Index);
                Fill();
            };

            Controls.Add(grid);
            Controls.Add(bar);
            AddTitle();
            Fill();
        }

        private void Fill()
        {
            grid.Rows.Clear();
            foreach (var pair in FavoriteStore.Pairs)
                grid.Rows.Add(pair.Item1, pair.Item2);
        }

        private void UseRow(Action<string, string> use)
        {
            if (grid.CurrentRow == null) return;
            var pair = FavoriteStore.Pairs[grid.CurrentRow.Index];
            use(pair.Item1, pair.Item2);
        }
    }
}