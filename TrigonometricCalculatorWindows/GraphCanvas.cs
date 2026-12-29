using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using Trigonometric_functions_claculator.Core;
using TrigonometricFunctionsCalculator.Core;

namespace TrigonometricCalculatorWindows
{
    public sealed class GraphCanvas : Control
    {

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Function { get; set; } = "tan";

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public double MinDeg { get; set; } = -180;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public double MaxDeg { get; set; } = 360;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public double MinY { get; set; } = -3.0;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public double MaxY { get; set; } = 3.0;


        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<double> HighlightedDeg { get; set; } = new List<double>();

        public GraphCanvas()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            const int pad = 32;
            if (Width <= 2 * pad || Height <= 2 * pad)
            {
                return;
            }

            List<GraphSample> graphSamples = GraphSampler.Sample(Function, MinDeg, MaxDeg, stepDeg: 0.5);

            using var axisPen = new Pen(Color.LightGray);
            float yZero = ToScreenY(0, pad);

            g.DrawLine(axisPen, pad, yZero, Width - pad, yZero);

            if (MinDeg <= 0 && MaxDeg >= 0)
            {
                float xZero = ToScreenX(0, pad);
                g.DrawLine(axisPen, xZero, pad, xZero, Height - pad);
            }

            using var asymPen = new Pen(Color.Red);
            using var curvePen = new Pen(Color.Green);

            PointF? previous = null;

            using var gridPen = new Pen(Color.FromArgb(230, 200, 230), 1f);
            using var labelFont = new Font("Times New Roman", 12f);
            using var zeroFont = new Font("Times New Roman", 15f, FontStyle.Bold);
            using var labelBrush = new SolidBrush(Color.Black);

            double xStep = (MaxDeg - MinDeg) <= 360 ? 45 : 90;
            double firstX = Math.Ceiling(MinDeg/ xStep) * xStep;

            for(double deg = firstX; deg <= MaxDeg + 1e-9;  deg+= xStep)
            {
                float px = ToScreenX(deg, pad);
                g.DrawLine(gridPen, px, pad, px, Height - pad);

                bool isZero = Math.Abs(deg) < 1e-9;
                Font fontToUse = isZero ? zeroFont : labelFont;
                string text = $"{deg:0}";
                SizeF size = g.MeasureString(text, labelFont);
                float labelX = px - size.Width / 2f;
                float labelY = Math.Clamp(yZero + 4, pad, Height - pad + 4);
                g.DrawString(text, fontToUse, labelBrush, labelX, labelY);

            }

            double yStep = (MaxY - MinY) <= 3.0 ? 0.5 : 1.0;
            double firstY = Math.Ceiling(MinY/ yStep) * yStep;
            float yAxisX = (MinDeg <= 0 && MaxDeg >= 0) ? ToScreenX(0, pad) : pad;

            for(double y = firstY; y <= MaxDeg + yStep; y+= yStep)
            {
                if (Math.Abs(y) < 1e-9)
                {
                    continue;
                }
                float py = ToScreenY(y, pad);
                g.DrawLine(gridPen, pad, py, Width - pad, py);
                string text = yStep < 1.0 ? $"{y:0.0}" : $"{y:0}";
                SizeF size = g.MeasureString(text, labelFont);
                float labelX = Math.Max(4, yAxisX - size.Width - 6);
                float labelY = py - size.Height / 2f;
                g.DrawString(text, labelFont, labelBrush, labelX, labelY);
            }

            foreach (GraphSample sample in graphSamples)
            {
                float px = ToScreenX(sample.degrees, pad);
                
                if (sample.isAsymptote || sample.Value is not double y || y < MinY || y > MaxY)
                {
                    if (sample.isAsymptote)
                    {
                        g.DrawLine(asymPen, px, pad, px, Height - pad);
                    }
                    previous = null;
                    continue;
                }

                var current = new PointF(px, ToScreenY(y, pad));
                if(previous is PointF prev)
                {
                    g.DrawLine(curvePen, prev, current);

                }
                previous = current;
            }

            //if(HighlightedDeg is double targetDeg && targetDeg >= MinDeg && targetDeg <= MaxDeg)
            //{
            //    double rad = targetDeg * Math.PI / 180.0;
            //    double? exactY = Function switch
            //    {
            //        "sin" => Calculations.SinCalculation(rad),
            //        "cos" => Calculations.CosCalculation(rad),
            //        "tan" => Math.Abs(Calculations.CosCalculation(rad)) <= 1e-12 ? null : Calculations.TanCalculation(rad),
            //        "cotan" => Math.Abs(Calculations.SinCalculation(rad)) <= 1e-12 ? null : Calculations.CotangCalculation(rad),
            //        _ => null
            //    };
            //    if (exactY is double yVal && yVal >= MinY && yVal <= MaxY)
            //    {
            //        float hx = ToScreenX(targetDeg, pad);
            //        float hy = ToScreenY(yVal, pad);
            //        using var dotBrush = new SolidBrush(Color.DarkOrange);
            //        g.FillEllipse(dotBrush, hx - 5, hy - 5, 10, 10);
            //    }
            //}

            using var dotBrush = new SolidBrush(Color.DarkOrange);
            using var dotFont = new Font("Times New Roman", 10f, FontStyle.Bold);

            foreach ( double targetDeg in HighlightedDeg )
            {
                if(targetDeg < MinDeg || targetDeg > MaxDeg)
                {
                    continue;
                }

                double rad = targetDeg * Math.PI / 180;
                double? exactY = Function switch
                {
                    "sin" => Calculations.SinCalculation(rad),
                    "cos" => Calculations.CosCalculation(rad),
                    "tan" => Math.Abs(Calculations.CosCalculation(rad)) <= 1e-12 ? null : Calculations.TanCalculation(rad),
                    "cotan" => Math.Abs(Calculations.SinCalculation(rad)) <= 1e-12 ? null : Calculations.CotangCalculation(rad),
                    _ => null
                };
                if (exactY is double yVal && yVal >= MinY && yVal <= MaxY)
                {
                    float hx = ToScreenX(targetDeg, pad);
                    float hy = ToScreenY(yVal, pad);
                    g.FillEllipse(dotBrush, hx - 5, hy - 5, 10, 10);

                    double displayY = Math.Abs(yVal) <= 1e-12 ? 0.0 : yVal;
                    g.DrawString($"{targetDeg:0.#}° ({displayY:0.00})", dotFont, dotBrush, hx + 7, hy - 14);
                }

            }    


        }

        private float ToScreenX(double deg, int pad)
            => pad + (float)((deg - MinDeg) / (MaxDeg - MinDeg) * (Width - 2 * pad));

        private float ToScreenY(double y, int pad)
            => pad + (float)((MaxY - y) / (MaxY - MinY) * (Height - 2 * pad));
        
    }
}
