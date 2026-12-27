using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace TrigonometricCalculatorWindows
{
    public sealed class GraphCanvas : Control
    {
        
        //public string Function { get; set; } = "tan";
        //public double MinDeg { get; set; }

        public GraphCanvas()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
        }
    }
}
