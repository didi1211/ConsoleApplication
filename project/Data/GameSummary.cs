using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project.Data
{
    public class GameSummary
    {
        public int Id { get; set; }
        public string? Result { get; set; }
        public DateTime GameDate { get; set; }
        public double AverageWinRatio { get; set; }
    }

}
