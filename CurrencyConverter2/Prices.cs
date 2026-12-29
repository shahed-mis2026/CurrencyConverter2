using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace CurrencyConverter2
{
    // أسعار يوم واحد
    public class DayRates
    {
        public DateTime Date { get; private set; }
        public Dictionary<string, decimal> Rates { get; private set; }

        public DayRates(DateTime date, Dictionary<string, decimal> rates)
        {
            Date = date;
            Rates = rates;
        }
    }

    public interface IRateLoader
    {
        DayRates Load(string path);
    }

    // قراءة ملف JSON والتحقق منه
    public class JsonRateLoader : IRateLoader
    {
        public DayRates Load(string path)
        {
            var data = new JavaScriptSerializer()
                .Deserialize<Dictionary<string, object>>(File.ReadAllText(path));
            DateTime date = DateTime.ParseExact((string)data["date"],
                "yyyy-MM-dd", CultureInfo.InvariantCulture);
            var rates = new Dictionary<string, decimal>();
            foreach (var item in (Dictionary<string, object>)data["rates"])
            {
                decimal value = Convert.ToDecimal(item.Value, CultureInfo.InvariantCulture);
                if (value <= 0) throw new Exception("السعر يجب أن يكون موجباً");
                rates[item.Key] = value;
            }
            if ((string)data["base"] != "USD" || !rates.ContainsKey("USD") || rates["USD"] != 1)
                throw new Exception("الدولار يجب أن يكون العملة المرجعية بسعر 1");
            return new DayRates(date, rates);
        }
    }

    // كل الأيام مرتبة حسب التاريخ
    public static class RateArchive
    {
        public static SortedList<DateTime, DayRates> Days = new SortedList<DateTime, DayRates>();
        private static IRateLoader loader = new JsonRateLoader();

        static RateArchive()
        {
            string folder = Path.Combine(Application.StartupPath, "Data");
            if (Directory.Exists(folder))
                foreach (string file in Directory.GetFiles(folder, "*.json"))
                    Import(file);
        }

        public static void Import(string path)
        {
            try
            {
                DayRates day = loader.Load(path);
                Days[day.Date] = day;
            }
            catch (Exception ex)
            {
                MessageBox.Show("تعذرت قراءة الملف " + Path.GetFileName(path) + "\n" + ex.Message);
            }
        }
    }

    // الأساس لكل الشاشات
    public abstract class BaseScreen : UserControl
    {
        public abstract string Title { get; }

        protected BaseScreen()
        {
            Dock = DockStyle.Fill;
            RightToLeft = RightToLeft.Yes;
            Font = new Font("Tahoma", 11);
        }

        protected void AddTitle()
        {
            Controls.Add(new Label
            {
                Text = Title,
                Dock = DockStyle.Top,
                Height = 45,
                Font = new Font("Tahoma", 16)
            });
        }
    }

    public class PricesScreen : BaseScreen
    {
        private ComboBox dates = new ComboBox();
        private DataGridView grid = new DataGridView();
        private Label info = new Label();

        private Dictionary<string, string> names = new Dictionary<string, string>
        {
            { "USD", "دولار أمريكي" }, { "ILS", "شيكل" }, { "JOD", "دينار أردني" },
            { "EGP", "جنيه مصري" }, { "SAR", "ريال سعودي" }, { "AED", "درهم إماراتي" },
            { "KWD", "دينار كويتي" }, { "QAR", "ريال قطري" }, { "BHD", "دينار بحريني" },
            { "OMR", "ريال عماني" }, { "TRY", "ليرة تركية" }
        };

        public override string Title { get { return "أسعار العملات اليومية"; } }

        public PricesScreen()
        {
            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.RowHeadersVisible = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.Columns.Add("code", "الرمز");
            grid.Columns.Add("name", "العملة");
            grid.Columns.Add("rate", "لكل دولار");

            dates.DropDownStyle = ComboBoxStyle.DropDownList;
            dates.Width = 180;
            dates.SelectedIndexChanged += (s, e) => ShowDay();

            var import = new Button { Text = "استيراد JSON", AutoSize = true };
            import.Click += (s, e) => ImportFiles();

            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 45 };
            bar.Controls.Add(new Label { Text = "التاريخ", AutoSize = true });
            bar.Controls.Add(dates);
            bar.Controls.Add(import);

            info.Dock = DockStyle.Bottom;
            info.Height = 30;

            Controls.Add(grid);
            Controls.Add(info);
            Controls.Add(bar);
            AddTitle();
            FillDates();
        }

        private void FillDates()
        {
            dates.Items.Clear();
            foreach (DateTime d in RateArchive.Days.Keys)
                dates.Items.Add(d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            if (dates.Items.Count > 0) dates.SelectedIndex = dates.Items.Count - 1;
            else info.Text = "لا توجد أسعار";
        }

        private void ShowDay()
        {
            DayRates day = RateArchive.Days.Values[dates.SelectedIndex];
            grid.Rows.Clear();
            foreach (var item in day.Rates)
            {
                string name = names.ContainsKey(item.Key) ? names[item.Key] : item.Key;
                grid.Rows.Add(item.Key, name, item.Value.ToString("0.0000", CultureInfo.InvariantCulture));
            }
            info.Text = "عدد العملات: " + day.Rates.Count + "   التاريخ: " + dates.Text;
        }

        private void ImportFiles()
        {
            using (var dialog = new OpenFileDialog { Filter = "JSON|*.json", Multiselect = true })
            {
                if (dialog.ShowDialog() != DialogResult.OK) return;
                foreach (string file in dialog.FileNames) RateArchive.Import(file);
                FillDates();
            }
        }
    }
}