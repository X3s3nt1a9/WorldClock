using System;
using System.Collections.Generic;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Dispatching;
using Microsoft.Maui.Graphics;

namespace WorldClock
{
    public class ClockView : GraphicsView, IDrawable
    {
        private TimeSpan? _offset;

        public TimeSpan? Offset
        {
            get => _offset;
            set
            {
                _offset = value;
                Invalidate();
            }
        }

        private static Dictionary<int, string> Segments = new()
        {
            { 0, "ABCDEF"},
            { 1, "BC"},
            { 2, "ABDEG"},
            { 3, "ABCDG"},
            { 4, "BCFG"},
            { 5, "ACDFG"},
            { 6, "ACDEFG"},
            { 7, "ABC"},
            { 8, "ABCDEFG"},
            { 9, "ABCDFG"}
        };

        private IDispatcherTimer _timer;

        public ClockView()
        {
            Drawable = this;
            _timer = Dispatcher.CreateTimer();
            _timer.Interval = TimeSpan.FromMilliseconds(50);
            _timer.Tick += (s, e) => Invalidate();
            _timer.Start();
        }

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            canvas.FillColor = Color.FromArgb("#030712");
            canvas.FillRectangle(dirtyRect);

            DateTime now = Offset == null ? DateTime.Now : DateTime.UtcNow + Offset.Value;

            float centerX = dirtyRect.Center.X;
            float centerY = dirtyRect.Center.Y;
            float minDim = Math.Min(dirtyRect.Width, dirtyRect.Height);
            float radius = minDim * 0.45f;

            // Расчет процента заполнения для каждого кольца (0 до 360 градусов)
            float secondProgress = (now.Second + now.Millisecond / 1000f) / 60f * 360f;
            float minuteProgress = (now.Minute + now.Second / 60f) / 60f * 360f;
            // Для часов берем шкафу на 12 часов (поэтому час % 12)
            float hourProgress = ((now.Hour % 12) + now.Minute / 60f) / 12f * 360f;

            DrawClockArc(canvas, centerX, centerY, radius, 8, Color.FromArgb("#022C22"), Color.FromArgb("#0D9488"), hourProgress);       // Часы
            DrawClockArc(canvas, centerX, centerY, radius - 12, 8, Color.FromArgb("#064E3B"), Color.FromArgb("#10B981"), minuteProgress); // Минуты
            DrawClockArc(canvas, centerX, centerY, radius - 24, 8, Color.FromArgb("#065F46"), Color.FromArgb("#4ADE80"), secondProgress); // СекундыFromArgb("#4ADE80"), secondProgress);

            // Цифровые сегменты по центру
            var off = Color.FromArgb("#062314");
            var on = Color.FromArgb("#4ADE80");

            float w = 24;
            float h = 42;
            float totalWidth = (6 * w) + (5 * 6) + 20;
            float startX = centerX - (totalWidth / 2);
            float y = centerY - (h / 2);

            int[] digits = { now.Hour / 10, now.Hour % 10, now.Minute / 10, now.Minute % 10, now.Second / 10, now.Second % 10 };

            float cursorX = startX;
            for (int i = 0; i < 6; i++)
            {
                DrawSegments(canvas, "ABCDEFG", off, cursorX, y, w, h);
                DrawSegments(canvas, Segments[digits[i]], on, cursorX, y, w, h);
                cursorX += w + 6;

                if (i == 1 || i == 3)
                {
                    canvas.FillColor = on;
                    canvas.FillCircle(cursorX + 4, y + h * 0.3f, 3);
                    canvas.FillCircle(cursorX + 4, y + h * 0.7f, 3);
                    cursorX += 16;
                }
            }
        }

        // Специальный метод для рисования дуги строго по часовой стрелке, начиная с 12 часов вверх
        private void DrawClockArc(ICanvas canvas, float x, float y, float radius, float strokeWidth, Color trackColor, Color progressColor, float sweepAngle)
        {
            if (radius <= 0) return;

            // 1. Рисуем фоновую полную окружность
            canvas.StrokeColor = trackColor;
            canvas.StrokeSize = strokeWidth;
            canvas.StrokeLineCap = LineCap.Round;
            canvas.DrawCircle(x, y, radius);

            if (sweepAngle <= 0) return;

            // 2. Рисуем заполненную дугу
            canvas.StrokeColor = progressColor;
            canvas.StrokeSize = strokeWidth;
            canvas.StrokeLineCap = LineCap.Round;

            float diameter = radius * 2;

            // В .NET MAUI Graphics: 0 градусов — справа, угол идет против часовой.
            // Чтобы верх (12 часов) был началом (0 градусов для пользователя), 
            // а заполнение шло ПО часовой стрелке, стартовый угол = 90, а конечный = 90 - sweepAngle.
            canvas.DrawArc(x - radius, y - radius, diameter, diameter, 90, 90 - sweepAngle, true, false);
        }

        private void DrawSegments(ICanvas canvas, string segments, Color color, float x, float y, float w, float h)
        {
            float t = 3.5f;
            float g = 4.0f;

            canvas.StrokeColor = color;
            canvas.StrokeSize = t;
            canvas.StrokeLineCap = LineCap.Round;

            foreach (var s in segments)
            {
                switch (s)
                {
                    case 'A':
                        canvas.DrawLine(x + g, y + t / 2, x + w - g, y + t / 2);
                        break;
                    case 'B':
                        canvas.DrawLine(x + w - t / 2, y + g, x + w - t / 2, y + h / 2 - g / 2);
                        break;
                    case 'C':
                        canvas.DrawLine(x + w - t / 2, y + h / 2 + g / 2, x + w - t / 2, y + h - g);
                        break;
                    case 'D':
                        canvas.DrawLine(x + g, y + h - t / 2, x + w - g, y + h - t / 2);
                        break;
                    case 'F':
                        canvas.DrawLine(x + t / 2, y + g, x + t / 2, y + h / 2 - g / 2);
                        break;
                    case 'E':
                        canvas.DrawLine(x + t / 2, y + h / 2 + g / 2, x + t / 2, y + h - g);
                        break;
                    case 'G':
                        canvas.DrawLine(x + g, y + h / 2, x + w - g, y + h / 2);
                        break;
                }
            }
        }
    }
}