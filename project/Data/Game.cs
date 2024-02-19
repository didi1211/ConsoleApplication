using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project.Data
{
    public class Game
    {
        public int GameId { get; set; }
        public string? PlayerChoice { get; set; }
        public string? ComputerChoice { get; set; }
        public string? Outcome { get; set; }
        public DateTime GameDate { get; set; }
    }

}
