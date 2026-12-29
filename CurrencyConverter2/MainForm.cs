using System;
using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverter2
{
    public partial class MainForm : Form
    {
        public bool LoggedOut;
        private Panel content = new Panel();
        private Panel menu = new Panel();

        public MainForm()
        {
            InitializeComponent();
            Text = "Currency Converter Application";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(900, 550);
            StartPosition = FormStartPosition.CenterScreen;

            content.Dock = DockStyle.Fill;
            menu.Dock = DockStyle.Right;
            menu.Width = 180;
            menu.BackColor = Color.FromArgb(26, 58, 92);
            Controls.Add(content);
            Controls.Add(menu);

            AddButton("☰ القائمة", (s, e) => menu.Width = menu.Width == 180 ? 50 : 180);
            AddButton("الرئيسية", (s, e) => ShowHome());
            AddButton("أسعار العملات", (s, e) => ShowScreen(new PricesScreen()));
            AddButton("تحويل العملات", (s, e) => ShowScreen(new ConvertScreen()));
            AddButton("المفضلة", (s, e) => ShowScreen(new FavoritesScreen(
                (from, to) => ShowScreen(new ConvertScreen(from, to)))));
            AddButton("التحليل التاريخي", (s, e) => ShowScreen(new HistoryScreen()));
            AddButton("تسجيل الخروج", (s, e) =>
            {
                FavoriteStore.Pairs.Clear();
                LoggedOut = true;
                Close();
            });

            ShowHome();
        }

        private void AddButton(string text, EventHandler click)
        {
            Button b = new Button();
            b.Text = text;
            b.Dock = DockStyle.Top;
            b.Height = 45;
            b.ForeColor = Color.White;
            b.FlatStyle = FlatStyle.Flat;
            b.Click += click;
            menu.Controls.Add(b);
            b.BringToFront();
        }

        private void ShowScreen(Control screen)
        {
            content.Controls.Clear();
            content.Controls.Add(screen);
        }

        private void ShowHome()
        {
            ShowText("مرحباً بك في نظام تحويل العملات\n\nإدارة أسعار الصرف وتحويل العملات وتحليلها تاريخياً\n\nاختر إحدى الوظائف من القائمة الجانبية");
        }

        private void ShowText(string text)
        {
            Label label = new Label();
            label.Text = text;
            label.Dock = DockStyle.Fill;
            label.TextAlign = ContentAlignment.MiddleCenter;
            label.Font = new Font("Tahoma", 14);
            ShowScreen(label);
        }
    }
}