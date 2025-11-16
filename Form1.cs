
namespace CompOG3
{
    public partial class Form1 : Form
    {
        private Bitmap canvas;
        private Graphics g;
        private int canvasWidth = 600;
        private int canvasHeight = 600;

        public Form1()
        {
            InitializeComponent();
            InitializeCanvas();
            SetupEventHandlers();
            this.Resize += Form1_Resize;
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            // При изменении размера окна пересчитываем центр
            this.Invalidate();
        }

        private void InitializeCanvas()
        {
            canvas = new Bitmap(canvasWidth, canvasHeight);
            g = Graphics.FromImage(canvas);
            Clear();
        }

        private void SetupEventHandlers()
        {
            btnCircle.Click += (s, e) =>
            {
                Point center = GetCanvasCenter();
                DrawCircle(center.X, center.Y, 100, Color.Black);
                this.Invalidate();
            };

            btnHorizontalLine.Click += (s, e) =>
            {
                Point center = GetCanvasCenter();
                DrawLineBresenham(center.X - 100, center.Y, center.X + 100, center.Y, Color.Black);
                this.Invalidate();
            };

            btnVerticalLine.Click += (s, e) =>
            {
                Point center = GetCanvasCenter();
                DrawLineBresenham(center.X, center.Y - 100, center.X, center.Y + 100, Color.Black);
                this.Invalidate();
            };

            btnFillOrange.Click += (s, e) =>
            {
                Point center = GetCanvasCenter();
                FillSeed(center.X - 50, center.Y - 50, Color.Orange);
            };

            btnFillBlue.Click += (s, e) =>
            {
                Point center = GetCanvasCenter();
                FillSeed(center.X + 50, center.Y + 50, Color.Blue);
            };

            btnFillRed1.Click += (s, e) =>
            {
                Point center = GetCanvasCenter();
                FillKoroed(center.X + 50, center.Y - 50, Color.Red);
            };

            btnFillRed2.Click += (s, e) =>
            {
                Point center = GetCanvasCenter();
                FillKoroed(center.X - 50, center.Y + 50, Color.Red);
            };

            btnClear.Click += (s, e) => { Clear(); this.Invalidate(); };
        }

        private Point GetCanvasCenter()
        {
            return new Point(canvasWidth / 2, canvasHeight / 2);
        }

        private Point GetDrawingCenter()
        {
            int drawAreaX = 0;
            int drawAreaY = buttonPanel.Height;
            int drawAreaWidth = this.ClientSize.Width;
            int drawAreaHeight = this.ClientSize.Height - buttonPanel.Height;

            return new Point(drawAreaWidth / 2, drawAreaY + drawAreaHeight / 2);
        }

        private void Clear()
        {
            g.Clear(Color.White);
        }

        // ======= Алгоритм Брезенхема =======
        public void DrawLineBresenham(int x1, int y1, int x2, int y2, Color color)
        {
            int dx = Math.Abs(x2 - x1);
            int dy = Math.Abs(y2 - y1);
            int sx = x1 < x2 ? 1 : -1;
            int sy = y1 < y2 ? 1 : -1;
            int err = dx - dy;

            while (true)
            {
                SetPixel(x1, y1, color);
                if (x1 == x2 && y1 == y2) break;
                int e2 = 2 * err;
                if (e2 > -dy)
                {
                    err -= dy;
                    x1 += sx;
                }
                if (e2 < dx)
                {
                    err += dx;
                    y1 += sy;
                }
            }
        }

        // ======= Окружность (алгоритм Брезенхема) =======
        public void DrawCircle(int xc, int yc, int r, Color color)
        {
            int x = 0, y = r;
            int d = 3 - 2 * r;
            while (y >= x)
            {
                DrawCirclePoints(xc, yc, x, y, color);
                x++;
                if (d > 0)
                {
                    y--;
                    d = d + 4 * (x - y) + 10;
                }
                else
                {
                    d = d + 4 * x + 6;
                }
            }
        }

        private void DrawCirclePoints(int xc, int yc, int x, int y, Color color)
        {
            SetPixel(xc + x, yc + y, color);
            SetPixel(xc - x, yc + y, color);
            SetPixel(xc + x, yc - y, color);
            SetPixel(xc - x, yc - y, color);
            SetPixel(xc + y, yc + x, color);
            SetPixel(xc - y, yc + x, color);
            SetPixel(xc + y, yc - x, color);
            SetPixel(xc - y, yc - x, color);
        }

        // ======= Заливка с затравкой =======
        public void FillSeed(int x, int y, Color fillColor)
        {
            if (x < 0 || x >= canvasWidth || y < 0 || y >= canvasHeight) return;

            Color targetColor = canvas.GetPixel(x, y);
            if (targetColor.ToArgb() == fillColor.ToArgb()) return;

            Stack<Point> stack = new Stack<Point>();
            stack.Push(new Point(x, y));

            while (stack.Count > 0)
            {
                Point p = stack.Pop();
                int px = p.X;
                int py = p.Y;

                // Проверка границ
                if (px < 0 || py < 0 || px >= canvasWidth || py >= canvasHeight) continue;

                if (canvas.GetPixel(px, py).ToArgb() == targetColor.ToArgb())
                {
                    SetPixel(px, py, fillColor);

                    stack.Push(new Point(px + 1, py));
                    stack.Push(new Point(px - 1, py));
                    stack.Push(new Point(px, py + 1));
                    stack.Push(new Point(px, py - 1));
                }
            }

            this.Invalidate();
        }

        // ======= Алгоритм "Короед" (в шахматном порядке) =======
        public void FillKoroed(int x, int y, Color fillColor)
        {
            if (x < 0 || x >= canvasWidth || y < 0 || y >= canvasHeight) return;

            Color targetColor = canvas.GetPixel(x, y);
            if (targetColor.ToArgb() == fillColor.ToArgb()) return;

            Stack<Point> stack = new Stack<Point>();
            stack.Push(new Point(x, y));

            while (stack.Count > 0)
            {
                Point p = stack.Pop();
                int px = p.X;
                int py = p.Y;

                if (px < 0 || py < 0 || px >= canvasWidth || py >= canvasHeight) continue;

                if (canvas.GetPixel(px, py).ToArgb() == targetColor.ToArgb())
                {
                    // Закрашиваем в шахматном порядке
                    if ((px + py) % 2 == 0)
                    {
                        SetPixel(px, py, fillColor);
                    }

                    stack.Push(new Point(px + 1, py));
                    stack.Push(new Point(px - 1, py));
                    stack.Push(new Point(px, py + 1));
                    stack.Push(new Point(px, py - 1));
                }
            }

            this.Invalidate();
        }

        private void SetPixel(int x, int y, Color color)
        {
            if (x >= 0 && x < canvasWidth && y >= 0 && y < canvasHeight)
            {
                canvas.SetPixel(x, y, color);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            // Центрируем canvas в области рисования
            int drawAreaX = (this.ClientSize.Width - canvasWidth) / 2;
            int drawAreaY = buttonPanel.Height + (this.ClientSize.Height - buttonPanel.Height - canvasHeight) / 2;

            e.Graphics.DrawImage(canvas, drawAreaX, drawAreaY);
        }

        private void btnFillBlue_Click(object sender, EventArgs e)
        {

        }
    }
}