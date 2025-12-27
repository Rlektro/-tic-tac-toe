using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.Models
{
    class Game
    {
        private string[,] turns;
        private bool myTurn;
        public Game(bool host)
        {
            turns = new string[3, 3] { { "", "", "" }, { "", "", "" }, { "", "", "" } };
            myTurn = host ? true : false;
        }
        public void SelectSpace() { }
    }
}
