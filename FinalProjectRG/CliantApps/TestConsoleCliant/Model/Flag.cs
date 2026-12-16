using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Flag : BaseEntity
    {
        private string flagTitle;      // תיאור הדגל (למשל: דגל ברית המועצות 1955–1980)
        private string imagePath;      // נתיב לקובץ תמונת הדגל
        private string cardInfo;       // כרטיסיית מידע היסטורית ספציפית על הדגל
        private State state;           // הכלה: המדינה/אימפריה לה שייך הדגל
        private Level unlockLevel;     // הכלה: השלב שבו הדגל נפתח במשחק

        public string FlagTitle 
        { 
            get => flagTitle; 
            set => flagTitle = value; 
        }

        public string ImagePath 
        { 
            get => imagePath; 
            set => imagePath = value; 
        }

        public string CardInfo 
        { 
            get => cardInfo; 
            set => cardInfo = value; 
        }

        public State State 
        { 
            get => state; 
            set => state = value; 
        }

        public Level UnlockLevel 
        { 
            get => unlockLevel; 
            set => unlockLevel = value; 
        }
    }
}
