using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Laba
{
    public partial class Form1 : Form
    {
        private readonly List<PointD> points = new List<PointD>();
        private Circle? result = null;
        private readonly Random rng = new Random();
        private long lastElapsedMs = -1;
        private long lastHullMs = -1;
        private long lastWelzlMs = -1;
        private int lastHullSize = -1;
        private PointD[] boundaryPoints = null;
        private PointD[] hullPoints = null;

        private double zoom = 1.0;
        private double panX = 0, panY = 0;
        private bool isPanning = false;
        private Point lastMouse;

        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            typeof(Panel).GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic)
                .SetValue(panelCanvas, true, null);

            panelCanvas.MouseWheel += panelCanvas_MouseWheel;
            panelCanvas.MouseDown += panelCanvas_MouseDown;
            panelCanvas.MouseMove += panelCanvas_MouseMove;
            panelCanvas.MouseUp += panelCanvas_MouseUp;
            panelCanvas.MouseEnter += (s, e) => panelCanvas.Focus();

            UpdateInfo();
        }

        private PointD ScreenToWorld(int sx, int sy)
        {
            return new PointD((sx - panX) / zoom, (sy - panY) / zoom);
        }

        private PointD ScreenToWorld(double sx, double sy)
        {
            return new PointD((sx - panX) / zoom, (sy - panY) / zoom);
        }

        private void ZoomAt(double factor, int screenX, int screenY)
        {
            var w = ScreenToWorld(screenX, screenY);
            zoom *= factor;
            if (zoom < 0.001) zoom = 0.001;
            if (zoom > 1000) zoom = 1000;
            panX = screenX - w.X * zoom;
            panY = screenY - w.Y * zoom;
            panelCanvas.Invalidate();
        }

        private void FitToView()
        {
            double minX = double.PositiveInfinity, minY = double.PositiveInfinity;
            double maxX = double.NegativeInfinity, maxY = double.NegativeInfinity;

            foreach (var p in points)
            {
                if (p.X < minX) minX = p.X; if (p.X > maxX) maxX = p.X;
                if (p.Y < minY) minY = p.Y; if (p.Y > maxY) maxY = p.Y;
            }
            if (result.HasValue)
            {
                var c = result.Value;
                if (c.Cx - c.R < minX) minX = c.Cx - c.R;
                if (c.Cy - c.R < minY) minY = c.Cy - c.R;
                if (c.Cx + c.R > maxX) maxX = c.Cx + c.R;
                if (c.Cy + c.R > maxY) maxY = c.Cy + c.R;
            }
            if (double.IsInfinity(minX))
            {
                zoom = 1.0; panX = 0; panY = 0;
                panelCanvas.Invalidate(); return;
            }

            double w = Math.Max(maxX - minX, 1);
            double h = Math.Max(maxY - minY, 1);
            int margin = 30;
            double sw = panelCanvas.ClientSize.Width - 2 * margin;
            double sh = panelCanvas.ClientSize.Height - 2 * margin;
            zoom = Math.Min(sw / w, sh / h);
            if (zoom < 0.001) zoom = 0.001;
            panX = margin - minX * zoom + (sw - w * zoom) / 2;
            panY = margin - minY * zoom + (sh - h * zoom) / 2;
            panelCanvas.Invalidate();
        }

        private void panelCanvas_MouseWheel(object sender, MouseEventArgs e)
        {
            double factor = e.Delta > 0 ? 1.2 : 1.0 / 1.2;
            ZoomAt(factor, e.X, e.Y);
        }

        private void panelCanvas_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right || e.Button == MouseButtons.Middle)
            {
                isPanning = true;
                lastMouse = e.Location;
                panelCanvas.Cursor = Cursors.SizeAll;
            }
        }

        private void panelCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (isPanning)
            {
                panX += e.X - lastMouse.X;
                panY += e.Y - lastMouse.Y;
                lastMouse = e.Location;
                panelCanvas.Invalidate();
            }
        }

        private void panelCanvas_MouseUp(object sender, MouseEventArgs e)
        {
            if (isPanning && (e.Button == MouseButtons.Right || e.Button == MouseButtons.Middle))
            {
                isPanning = false;
                panelCanvas.Cursor = Cursors.Default;
            }
        }

        private void panelCanvas_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            var w = ScreenToWorld(e.X, e.Y);
            points.Add(w);
            result = null;
            boundaryPoints = null;
            UpdateInfo();
            panelCanvas.Invalidate();
        }

        private void btnZoomIn_Click(object sender, EventArgs e)
        {
            ZoomAt(1.25, panelCanvas.ClientSize.Width / 2, panelCanvas.ClientSize.Height / 2);
        }
        private void btnZoomOut_Click(object sender, EventArgs e)
        {
            ZoomAt(1.0 / 1.25, panelCanvas.ClientSize.Width / 2, panelCanvas.ClientSize.Height / 2);
        }
        private void btnFit_Click(object sender, EventArgs e)
        {
            FitToView();
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            int n = (int)numN.Value;
            points.Clear();
            result = null;
            boundaryPoints = null;

            int w = panelCanvas.ClientSize.Width;
            int h = panelCanvas.ClientSize.Height;
            int margin = 30;

            for (int i = 0; i < n; i++)
            {
                double sx = margin + rng.NextDouble() * (w - 2 * margin);
                double sy = margin + rng.NextDouble() * (h - 2 * margin);
                points.Add(ScreenToWorld(sx, sy));
            }

            UpdateInfo();
            panelCanvas.Invalidate();
        }

        private void chkShowPoints_CheckedChanged(object sender, EventArgs e)
        {
            panelCanvas.Invalidate();
        }

        private void btnWorst_Click(object sender, EventArgs e)
        {
            int n = (int)numN.Value;
            points.Clear();
            result = null;
            boundaryPoints = null;
            hullPoints = null;

            int sw = panelCanvas.ClientSize.Width;
            int sh = panelCanvas.ClientSize.Height;
            double cx = sw / 2.0;
            double cy = sh / 2.0;
            double radius = Math.Min(sw, sh) * 0.4;

            for (int i = 0; i < n; i++)
            {
                double angle = 2 * Math.PI * i / n;
             
                double r = radius * (1 + (rng.NextDouble() - 0.5) * 1e-9);
                double sx = cx + r * Math.Cos(angle);
                double sy = cy + r * Math.Sin(angle);
              
                points.Add(ScreenToWorld(sx, sy));
            }

            UpdateInfo();
            panelCanvas.Invalidate();
        }

        
        private void btnBenchmark_Click(object sender, EventArgs e)
        {
            int[] sizes = { 1000, 5000, 10000, 50000, 100000 };
            int trials = 3; 
            int w = panelCanvas.ClientSize.Width;
            int h = panelCanvas.ClientSize.Height;
            int margin = 30;

            var sb = new System.Text.StringBuilder();
            sb.AppendLine("ЕКСПЕРИМЕНТ: перевірка асимптотики O(N log N)");
            sb.AppendLine(new string('-', 56));
            sb.AppendLine(string.Format("{0,8} | {1,10} | {2,12} | {3,14}",
                "N", "t, мс", "t/N, мкс", "t/(N·log N)"));
            sb.AppendLine(new string('-', 56));

            this.Cursor = Cursors.WaitCursor;
            var pts = new List<PointD>();

            foreach (int n in sizes)
            {
                double totalMs = 0;
                for (int t = 0; t < trials; t++)
                {
                    pts.Clear();
                    for (int i = 0; i < n; i++)
                    {
                        double sx = margin + rng.NextDouble() * (w - 2 * margin);
                        double sy = margin + rng.NextDouble() * (h - 2 * margin);
                        pts.Add(new PointD(sx, sy));
                    }
                    var sw = Stopwatch.StartNew();
                    var solver = new SmallestEnclosingCircle();
                    solver.Compute(pts);
                    sw.Stop();
                    totalMs += sw.Elapsed.TotalMilliseconds;
                }
                double avgMs = totalMs / trials;
                double perPointUs = avgMs * 1000.0 / n;
                double ratio = avgMs / (n * Math.Log(n) / Math.Log(2));
                sb.AppendLine(string.Format("{0,8} | {1,10:F2} | {2,12:F3} | {3,14:F6}",
                    n, avgMs, perPointUs, ratio));
            }

            this.Cursor = Cursors.Default;
            sb.AppendLine(new string('-', 56));
            sb.AppendLine();
            sb.AppendLine("Якщо алгоритм має складність O(N log N),");
            sb.AppendLine("остання колонка t/(N·log₂N) має бути приблизно сталою.");
            sb.AppendLine("Це і є експериментальне підтвердження оцінки.");
            MessageBox.Show(sb.ToString(), "Експеримент: складність",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            points.Clear();
            result = null;
            boundaryPoints = null;
            hullPoints = null;
            lastElapsedMs = -1;
            lastHullMs = -1;
            lastWelzlMs = -1;
            lastHullSize = -1;
            UpdateInfo();
            panelCanvas.Invalidate();
        }

        private void btnRun_Click(object sender, EventArgs e)
        {
            if (points.Count == 0)
            {
                MessageBox.Show("Спочатку додайте точки.", "Увага");
                return;
            }

            this.Cursor = Cursors.WaitCursor;
            var sw = Stopwatch.StartNew();
            var solver = new SmallestEnclosingCircle();
            result = solver.Compute(points);
            sw.Stop();
            lastElapsedMs = sw.ElapsedMilliseconds;
            lastHullMs = solver.HullMs;
            lastWelzlMs = solver.WelzlMs;
            lastHullSize = solver.Hull?.Length ?? 0;
            boundaryPoints = solver.BoundaryPoints;
            hullPoints = solver.Hull;
            this.Cursor = Cursors.Default;

            UpdateInfo();
            panelCanvas.Invalidate();
        }

        private void UpdateInfo()
        {
            string s = "Точок: " + points.Count;
            if (result.HasValue)
            {
                var c = result.Value;
                s += "\r\n\r\nЦентр:\r\n  X = " + c.Cx.ToString("F3") +
                     "\r\n  Y = " + c.Cy.ToString("F3");
                s += "\r\n\r\nРадіус: " + c.R.ToString("F3");
                if (lastHullSize >= 0)
                    s += "\r\n\r\nТочок на опуклій\r\n оболонці: " + lastHullSize;
                if (lastElapsedMs >= 0)
                    s += "\r\n\r\nЗагальний час: " + lastElapsedMs + " мс";
                if (lastHullMs >= 0)
                    s += "\r\n  оболонка: " + lastHullMs + " мс";
                if (lastWelzlMs >= 0)
                    s += "\r\n  Welzl: " + lastWelzlMs + " мс";
                if (boundaryPoints != null)
                    s += "\r\n\r\nОпорних точок: " + boundaryPoints.Length;
            }
            lblInfo.Text = s;
        }

        private void panelCanvas_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            g.TranslateTransform((float)panX, (float)panY);
            g.ScaleTransform((float)zoom, (float)zoom);

            float invZoom = (float)(1.0 / zoom);

            if (chkShowPoints.Checked)
            {
                using (var br = new SolidBrush(Color.FromArgb(40, 80, 160)))
                {
                    float r = (points.Count > 2000 ? 1.5f : 2.5f) * invZoom;
                    foreach (var p in points)
                        g.FillEllipse(br, (float)p.X - r, (float)p.Y - r, 2 * r, 2 * r);
                }
            }

            if (hullPoints != null && hullPoints.Length >= 2)
            {
                using (var pen = new Pen(Color.FromArgb(180, 100, 160, 100), 1.5f * invZoom))
                {
                    var hp = new PointF[hullPoints.Length];
                    for (int i = 0; i < hullPoints.Length; i++)
                        hp[i] = new PointF((float)hullPoints[i].X, (float)hullPoints[i].Y);
                    g.DrawPolygon(pen, hp);
                }
            }

            if (result.HasValue)
            {
                var c = result.Value;
                using (var pen = new Pen(Color.Red, 2f * invZoom))
                {
                    g.DrawEllipse(pen,
                        (float)(c.Cx - c.R), (float)(c.Cy - c.R),
                        (float)(2 * c.R), (float)(2 * c.R));
                }
                float cr = 3f * invZoom;
                using (var br = new SolidBrush(Color.Red))
                {
                    g.FillEllipse(br, (float)c.Cx - cr, (float)c.Cy - cr, 2 * cr, 2 * cr);
                }
                if (boundaryPoints != null)
                {
                    float br_ = 4f * invZoom;
                    using (var br = new SolidBrush(Color.DarkGreen))
                    {
                        foreach (var p in boundaryPoints)
                            g.FillEllipse(br, (float)p.X - br_, (float)p.Y - br_, 2 * br_, 2 * br_);
                    }
                }
            }

            g.ResetTransform();
            using (var f = new Font("Segoe UI", 8f))
            using (var br = new SolidBrush(Color.Gray))
            {
                g.DrawString(string.Format("Масштаб: {0:F2}×", zoom), f, br, 6, 4);
            }
        }
    }

    public struct PointD
    {
        public double X, Y;
        public PointD(double x, double y) { X = x; Y = y; }
        public double DistTo(PointD o)
        {
            double dx = X - o.X, dy = Y - o.Y;
            return Math.Sqrt(dx * dx + dy * dy);
        }
    }

    public struct Circle
    {
        public double Cx, Cy, R;
        public Circle(double cx, double cy, double r) { Cx = cx; Cy = cy; R = r; }

        public bool Contains(PointD p, double eps = 1e-10)
        {
            double dx = p.X - Cx, dy = p.Y - Cy;
            return dx * dx + dy * dy <= R * R + eps;
        }

        public static Circle FromTwoPoints(PointD a, PointD b)
        {
            double cx = (a.X + b.X) / 2.0;
            double cy = (a.Y + b.Y) / 2.0;
            double r = a.DistTo(b) / 2.0;
            return new Circle(cx, cy, r);
        }

        public static Circle? FromThreePoints(PointD a, PointD b, PointD c)
        {
            double ax = a.X, ay = a.Y;
            double bx = b.X, by = b.Y;
            double cx = c.X, cy = c.Y;
            double d = 2 * (ax * (by - cy) + bx * (cy - ay) + cx * (ay - by));
            if (Math.Abs(d) < 1e-20) return null;
            double ux = ((ax * ax + ay * ay) * (by - cy)
                       + (bx * bx + by * by) * (cy - ay)
                       + (cx * cx + cy * cy) * (ay - by)) / d;
            double uy = ((ax * ax + ay * ay) * (cx - bx)
                       + (bx * bx + by * by) * (ax - cx)
                       + (cx * cx + cy * cy) * (bx - ax)) / d;
            double r = Math.Sqrt((ux - ax) * (ux - ax) + (uy - ay) * (uy - ay));
            return new Circle(ux, uy, r);
        }
    }

    public static class ConvexHull
    {
        public static PointD[] Build(List<PointD> input)
        {
            int n = input.Count;
            if (n <= 1) return input.ToArray();

            var pts = new PointD[n];
            for (int i = 0; i < n; i++) pts[i] = input[i];

            Array.Sort(pts, (a, b) =>
            {
                int c = a.X.CompareTo(b.X);
                return c != 0 ? c : a.Y.CompareTo(b.Y);
            });

            var hull = new PointD[2 * n];
            int k = 0;

            for (int i = 0; i < n; i++)
            {
                while (k >= 2 && Cross(hull[k - 2], hull[k - 1], pts[i]) <= 0) k--;
                hull[k++] = pts[i];
            }
          
            int lower = k + 1;
            for (int i = n - 2; i >= 0; i--)
            {
                while (k >= lower && Cross(hull[k - 2], hull[k - 1], pts[i]) <= 0) k--;
                hull[k++] = pts[i];
            }

            var result = new PointD[k - 1];
            Array.Copy(hull, result, k - 1);
            return result;
        }

        private static double Cross(PointD o, PointD a, PointD b)
        {
            return (a.X - o.X) * (b.Y - o.Y) - (a.Y - o.Y) * (b.X - o.X);
        }
    }

    public class SmallestEnclosingCircle
    {
        public PointD[] BoundaryPoints { get; private set; }
        public PointD[] Hull { get; private set; }
        public long HullMs { get; private set; }
        public long WelzlMs { get; private set; }

        public Circle Compute(List<PointD> input)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            Hull = ConvexHull.Build(input);
            sw.Stop();
            HullMs = sw.ElapsedMilliseconds;

            sw.Restart();
            var hullList = new List<PointD>(Hull);
            var d = Welzl(hullList);
            sw.Stop();
            WelzlMs = sw.ElapsedMilliseconds;
            return d;
        }

        private Circle Welzl(List<PointD> input)
        {
            int n = input.Count;
            var pts = new PointD[n];
            for (int i = 0; i < n; i++) pts[i] = input[i];

            var rng = new Random(12345);
            for (int i = n - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                var t = pts[i]; pts[i] = pts[j]; pts[j] = t;
            }

            Circle d;
            PointD p1 = default, p2 = default, p3 = default;
            int bcount = 0;

            if (n == 0) { BoundaryPoints = new PointD[0]; return new Circle(0, 0, 0); }
            if (n == 1) { BoundaryPoints = new[] { pts[0] }; return new Circle(pts[0].X, pts[0].Y, 0); }

            d = Circle.FromTwoPoints(pts[0], pts[1]);
            p1 = pts[0]; p2 = pts[1]; bcount = 2;

            for (int i = 2; i < n; i++)
            {
                if (d.Contains(pts[i])) continue;
                d = new Circle(pts[i].X, pts[i].Y, 0);
                p1 = pts[i]; bcount = 1;

                for (int j = 0; j < i; j++)
                {
                    if (d.Contains(pts[j])) continue;
                    d = Circle.FromTwoPoints(pts[i], pts[j]);
                    p1 = pts[i]; p2 = pts[j]; bcount = 2;

                    for (int k = 0; k < j; k++)
                    {
                        if (d.Contains(pts[k])) continue;
                        var c3 = Circle.FromThreePoints(pts[i], pts[j], pts[k]);
                        if (c3.HasValue)
                        {
                            d = c3.Value;
                            p1 = pts[i]; p2 = pts[j]; p3 = pts[k]; bcount = 3;
                        }
                    }
                }
            }

            if (bcount == 1) BoundaryPoints = new[] { p1 };
            else if (bcount == 2) BoundaryPoints = new[] { p1, p2 };
            else BoundaryPoints = new[] { p1, p2, p3 };

            return d;
        }
    }
}
