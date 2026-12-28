using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Player : Person
    {
        private DateTime joinDate;
        private Rank currentRank;
        private int score;
        public Level currentLevel;

        public DateTime JoinDate
        {
            get => joinDate;
            set => joinDate = value;
        }

        public Rank CurrentRank
        {
            get => currentRank;
            set => currentRank = value;
        }

        public int Score
        {
            get => score;
            set => score = value;
        }

        public Level CurrentLevel
        {
            get => currentLevel;
            set => currentLevel = value;
        }
    }
}
