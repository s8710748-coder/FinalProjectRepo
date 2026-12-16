using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Level : BaseEntity
    {
        private int levelNumber;
        private string title;
        private string description;

        public int LevelNumber 
        { 
            get => levelNumber; 
            set => levelNumber = value; 
        }
        public string Title 
        { 
            get => title; 
            set => title = value; 
        }
        public string Description 
        { 
            get => description; 
            set => description = value; 
        }
    }
}
