using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace CurrencyConverter2
{
    public class HistoryScreen : BaseScreen
    {
        private DateTimePicker from = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd", Width = 130 };
        private DateTimePicker to = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd", Width = 130 };
        private ComboBox currency = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 80 };
        private Panel chart = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
        private Label info = new Label { Dock = DockStyle.Bottom, Height = 30 };
        private List<Tuple<DateTime, decimal>> points = new List<Tuple<DateTime, decimal>>();

        public override string Title { get { return "التحليل التاريخي مقابل الدولار"; } }

        public HistoryScreen()
        {
            var show = new Button { Text = "عرض الرسم", AutoSize = true };
            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 75 };
            bar.Controls.Add(new Label { Text = "من تاريخ", AutoSize = true });
            bar.Controls.Add(from);
            bar.Controls.Add(new Label { Text = "إلى تاريخ", AutoSize = true });
            bar.Controls.Add(to);
            bar.Controls.Add(new Label { Text = "العملة", AutoSize = true });
            bar.Controls.Add(currency);
            bar.Controls.Add(show);

            Controls.Add(chart);
            Controls.Add(info);
            Controls.Add(bar);
            AddTitle();

            chart.Paint += DrawChart;
            chart.Resize += (s, e) => chart.Invalidate();
            show.Click += (s, e) => LoadPoints();

            if (RateArchive.Days.Count == 0) { info.Text = "لا توجد بيانات"; return; }
            from.Value = RateArchive.Days.Keys[0];
            to.Value = RateArchive.Days.Keys[RateArchive.Days.Count - 1];
            foreach (string code in RateArchive.Days.Values.SelectMany(d => d.Rates.Keys).Distinct())
                if (code != "USD") currency.Items.Add(code);
            if (currency.Items.Count > 0) currency.SelectedIndex = 0;
        }

        private void LoadPoints()
        {
            points.Clear();
            info.Text = "";
            chart.Invalidate();
            if (from.Value.Date > to.Value.Date)
            {
                MessageBox.Show("تاريخ البداية يجب أن يكون قبل النهاية");
                return;
            }
            foreach (var day in RateArchive.Days.Values)
                if (day.Date >= from.Value.Date && day.Date <= to.Value.Date && day.Rates.ContainsKey(currency.Text))
                    points.Add(Tuple.Create(day.Date, day.Rates[currency.Text]));

            if (points.Count == 0) { MessageBox.Show("لا توجد بيانات لهذه الفترة"); return; }

            info.Text = "عدد الأيام: " + points.Count
                + "   أدنى: " + Format(points.Min(p => p.Item2))
                + "   أعلى: " + Format(points.Max(p => p.Item2))
                + "   المتوسط: " + Format(points.Average(p => p.Item2));
        }

        private string Format(decimal value)
        {
            return value.ToString("0.0000", CultureInfo.InvariantCulture);
        }

        private void DrawChart(object sender, PaintEventArgs e)
        {
            if (points.Count == 0) return;
            Graphics g = e.Graphics;
            float left = 70, top = 20;
            float width = chart.Width - 110, height = chart.Height - 60;
            decimal min = points.Min(p => p.Item2), max = points.Max(p => p.Item2);
            decimal range = max == min ? 1 : max - min;

            g.DrawLine(Pens.Black, left, top, left, top + height);
            g.DrawLine(Pens.Black, left, top + height, left + width, top + height);
            g.DrawString(Format(max), Font, Brushes.Black, 5, top - 8);
            g.DrawString(Format(min), Font, Brushes.Black, 5, top + height - 20);

            var dots = new PointF[points.Count];
            for (int i = 0; i < points.Count; i++)
            {
                float x = left + 20 + (points.Count == 1 ? 0 : i * (width - 40) / (points.Count - 1));
                float y = top + height - 10 - (float)((points[i].Item2 - min) / range) * (height - 20);
                dots[i] = new PointF(x, y);
                g.FillEllipse(Brushes.SteelBlue, x - 4, y - 4, 8, 8);
                g.DrawString(points[i].Item1.ToString("dd-MM", CultureInfo.InvariantCulture),
                    Font, Brushes.Black, x - 20, top + height + 5);
            }
            if (dots.Length > 1) g.DrawLines(Pens.SteelBlue, dots);
        }
    }
}