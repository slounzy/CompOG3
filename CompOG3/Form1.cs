
using System.Drawing;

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
                DrawCircle(center.X - 80, center.Y - 80, 80, Color.Black);
                this.Invalidate();
            };

            btnVerticalLine.Click += (s, e) =>
            {
                Point center = GetCanvasCenter();
                DrawLineBresenham(center.X-181, center.Y - 181, center.X+141, center.Y + 141, Color.Black);
                this.Invalidate();
            };

            btnFillOrange.Click += (s, e) =>
            {
                Point center = GetCanvasCenter();
                DrawCircle(center.X - 120, center.Y - 80, 2, Color.Black);
                DrawCircle(center.X - 40, center.Y - 80, 5, Color.Black);
                DrawCircle(center.X - 80, center.Y - 40, 10, Color.Black);
                DrawCircle(center.X - 80, center.Y - 120, 10, Color.Black);
                DrawCircle(center.X+50, center.Y-50, 15, Color.Black);
                DrawCircle(center.X-50, center.Y+50, 15, Color.Black);
                this.Invalidate();
            };

            btnFillBlue.Click += (s, e) =>
            {
                Point center = GetCanvasCenter();
                FillSolid(center.X - 55, center.Y - 50, Color.Blue);
            };

            btnFillRed1.Click += (s, e) =>
            {
                Point center = GetCanvasCenter();
                PaternFill(center.X + 50, center.Y - 50, Color.Red);
            };

            btnFillRed2.Click += (s, e) =>
            {
                Point center = GetCanvasCenter();
                PaternFill(center.X - 90, center.Y - 100, Color.Red);
            };

            btnClear.Click += (s, e) => { Clear(); this.Invalidate(); };
        }

        private Point GetCanvasCenter()
        {
            return new Point(canvasWidth / 2, canvasHeight / 2);
        }


        private void Clear()
        {
            g.Clear(Color.White);
        }


        public void DrawLine(int x1, int y1, int x2, int y2, Color color)
        {
            using (Pen pen = new Pen(color, 1))
            {
                g.DrawLine(pen, x1, y1, x2, y2);
            }
        }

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

        public void DrawCircle(int xc, int yc, int r, Color color)
        {
            int x = 0, y = r;
            int d = 3 - 2 * r;
            while (y >= x)
            {
                DrawCirclePoints(xc, yc, x, y, color);
                if (d <= 0)
                {
                    d = d + 4 * x + 6;
                }
                else
                {
                    d = d + 4 * (x - y) + 10;
                    y--;
                }
                x++;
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

        private bool IsPixelFillable(int x, int y, Color startColor)
        {
            if (x < 0 || x >= canvas.Width || y < 0 || y >= canvas.Height)
                return false;

            Color pixelColor = canvas.GetPixel(x, y);

            return pixelColor.ToArgb() == startColor.ToArgb() &&
                   pixelColor.ToArgb() != Color.Black.ToArgb();
        }

        public void FillSolid(int x, int y, Color fillColor)
        {
            if (x < 0 || x >= canvas.Width || y < 0 || y >= canvas.Height)
                return;

            Color startColor = canvas.GetPixel(x, y);

            if (startColor.ToArgb() == Color.Black.ToArgb() ||
                startColor.ToArgb() == fillColor.ToArgb())
                return;

            Stack<Point> stack = new Stack<Point>();
            stack.Push(new Point(x, y));

            while (stack.Count > 0)
            {
                Point current = stack.Pop();
                int currentX = current.X;
                int currentY = current.Y;

                int leftX = currentX;
                while (leftX >= 0 && IsPixelFillable(leftX, currentY, startColor))
                {
                    leftX--;
                }
                leftX++; 


                int rightX = currentX;
                while (rightX < canvas.Width && IsPixelFillable(rightX, currentY, startColor))
                {
                    rightX++;
                }
                rightX--; 

                for (int i = leftX; i <= rightX; i++)
                {
                    canvas.SetPixel(i, currentY, fillColor);
                }

                FindNewSeeds(currentY + 1, leftX, rightX, startColor, stack);

                FindNewSeeds(currentY - 1, leftX, rightX, startColor, stack);
            }
            this.Invalidate();
        }

        private void FindNewSeeds(int scanY, int leftX, int rightX, Color startColor, Stack<Point> stack)
        {
            if (scanY < 0 || scanY >= canvas.Height)
                return;

            for (int x = leftX; x <= rightX; x++)
            {
                if (IsPixelFillable(x, scanY, startColor))
                {
                    stack.Push(new Point(x, scanY));

                    while (x <= rightX && IsPixelFillable(x, scanY, startColor))
                    {
                        x++;
                    }
                }
            }
        }

        public void PaternFill(int x, int y, Color fillColor)
        {
            if (x < 0 || x >= canvasWidth || y < 0 || y >= canvasHeight) return;

            Color targetColor = canvas.GetPixel(x, y);
            if (targetColor.ToArgb() == fillColor.ToArgb()) return;

            // Паттерн буквы "В" 8x8 (более читаемая версия)
            bool[,] patternB = CreatePatternB();

            Stack<Point> stack = new Stack<Point>();
            stack.Push(new Point(x, y));

            HashSet<Point> visited = new HashSet<Point>();

            while (stack.Count > 0)
            {
                Point p = stack.Pop();

                if (visited.Contains(p)) continue;
                visited.Add(p);

                int px = p.X;
                int py = p.Y;

                if (px < 0 || py < 0 || px >= canvasWidth || py >= canvasHeight) continue;

                if (canvas.GetPixel(px, py).ToArgb() == targetColor.ToArgb())
                {
                    int patternX = px % 8;
                    int patternY = py % 8;

                    if (patternB[patternY, patternX])
                    {
                        SetPixel(px, py, fillColor);
                    }

                    // Добавляем только непосещенные соседние точки
                    Point[] neighbors = new Point[]
                    {
                new Point(px + 1, py),
                new Point(px - 1, py),
                new Point(px, py + 1),
                new Point(px, py - 1)
                    };

                    foreach (Point neighbor in neighbors)
                    {
                        if (!visited.Contains(neighbor))
                        {
                            stack.Push(neighbor);
                        }
                    }
                }
            }

            this.Invalidate();
        }

        private bool[,] CreatePatternB()
        {
            return new bool[8, 8]
            {
        { false,  true, true, true, true, true, false, false }, 
        { false,  true, true, false, false, true, true, false }, 
        { false,  true, true, false, false, true, true, false }, 
        { false,  true, true, true, true, true, false, false }, 
        { false,  true, true, false, false, true, true, false }, 
        { false,  true, true, false, false, true, true, false }, 
        { false,  true, true, true, true, true, false, false }, 
        { false,  false, false, false, false, false, false, false }  
            };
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

            int drawAreaX = (this.ClientSize.Width - canvasWidth) / 2;
            int drawAreaY = buttonPanel.Height + (this.ClientSize.Height - buttonPanel.Height - canvasHeight) / 2;

            e.Graphics.DrawImage(canvas, drawAreaX, drawAreaY);
        }

        private void btnFillBlue_Click(object sender, EventArgs e)
        {

        }

        private void btnHorizontalLine_Click(object sender, EventArgs e)
        {

        }
    }
}