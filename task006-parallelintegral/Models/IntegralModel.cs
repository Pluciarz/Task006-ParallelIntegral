using System;
using System.Collections.Generic;
using System.Text;

namespace task006_parallelintegral.Models
{
    internal class IntegralModel
    {
        public double Resolution { get; set; }

        public int From { get; set; }

        public int To { get; set; }
        
        public Func<double, double> Integral {  get; set; }
    }
}
