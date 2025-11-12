using System;
using System.Globalization;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Dispatching;
using Microsoft.Maui.Graphics;

namespace ClockApp
{
    public partial class MainPage : ContentPage
    {
        private IDispatcherTimer _timer;
        private bool _is24HourFormat = true;
        private readonly CultureInfo _russianCulture = new CultureInfo("ru-RU");
        private readonly ClockDrawable _clockDrawable = new ClockDrawable();

        public MainPage()
        {
            InitializeComponent();
            ClockCanvas.Drawable = _clockDrawable;
            StartClock();
        }

        private void StartClock()
        {
            _timer = Dispatcher.CreateTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += (s, e) => UpdateClock();
            _timer.Start();
            UpdateClock(); 
        }

        private void UpdateClock()
        {
            var now = DateTime.Now;
            UpdateDigitalClock(now);
            UpdateDate(now);
            _clockDrawable.UpdateTime(now);
            ClockCanvas.Invalidate(); 
        }

        private void UpdateDigitalClock(DateTime t)
        {
            var fmt = _is24HourFormat ? "HH:mm:ss" : "hh:mm:ss tt";
            TimeLabel.Text = t.ToString(fmt);
        }

        private void UpdateDate(DateTime d)
        {
            var day = char.ToUpper(_russianCulture.DateTimeFormat.GetDayName(d.DayOfWeek)[0]) +
                      _russianCulture.DateTimeFormat.GetDayName(d.DayOfWeek).Substring(1);
            var month = _russianCulture.DateTimeFormat.GetMonthName(d.Month);
            DateLabel.Text = $"{day}, {d.Day} {month} {d.Year}";
        }

        private void OnFormatButtonClicked(object sender, EventArgs e)
        {
            _is24HourFormat = !_is24HourFormat;
            FormatButton.Text = _is24HourFormat ? "12-часовой формат" : "24-часовой формат";
            UpdateClock();
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            _timer?.Stop();
        }
    }

    public class ClockDrawable : IDrawable
    {
        private DateTime _currentTime;

        public void UpdateTime(DateTime time) => _currentTime = time;

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            float centerX = dirtyRect.Width / 2;
            float centerY = dirtyRect.Height / 2;
            float radius = Math.Min(centerX, centerY) - 20;

            canvas.SaveState();

            canvas.StrokeColor = Colors.LimeGreen;
            canvas.StrokeSize = 3;
            canvas.DrawEllipse(centerX - radius, centerY - radius, radius * 2, radius * 2);

            DrawNumbers(canvas, centerX, centerY, radius);

            DrawHand(canvas, centerX, centerY, _currentTime.Second * 6, radius * 0.8f, 2, Colors.Yellow); 
            DrawHand(canvas, centerX, centerY, _currentTime.Minute * 6 + _currentTime.Second * 0.1, radius * 0.7f, 4, Color.FromHex("#4ecdc4"));
            DrawHand(canvas, centerX, centerY, (_currentTime.Hour % 12) * 30 + _currentTime.Minute * 0.5, radius * 0.5f, 6, Color.FromHex("#ff6b6b")); 

            canvas.FillColor = Colors.LimeGreen;
            canvas.FillEllipse(centerX - 7.5f, centerY - 7.5f, 15, 15);

            canvas.RestoreState();
        }

        private void DrawHand(ICanvas canvas, float cx, float cy, double angleDeg, float length, float thickness, Color color)
        {
            canvas.StrokeColor = color;
            canvas.StrokeSize = thickness;

            double angleRad = (angleDeg - 90) * Math.PI / 180; 

            float x = cx + length * (float)Math.Cos(angleRad);
            float y = cy + length * (float)Math.Sin(angleRad);

            canvas.DrawLine(cx, cy, x, y);
        }

        private void DrawNumbers(ICanvas canvas, float cx, float cy, float radius)
        {
            canvas.FontColor = Colors.White;
            canvas.FontSize = 20;

            for (int i = 1; i <= 12; i++)
            {
                double angleDeg = i * 30 - 90; 
                double angleRad = angleDeg * Math.PI / 180;

                float x = cx + (radius - 30) * (float)Math.Cos(angleRad);
                float y = cy + (radius - 30) * (float)Math.Sin(angleRad);

                string text = i.ToString();
                var size = canvas.GetStringSize(text, null, 20);

                canvas.DrawString(
                    text,
                    x - size.Width / 2,
                    y + size.Height / 4,
                    HorizontalAlignment.Left);
            }
        }
    }
}