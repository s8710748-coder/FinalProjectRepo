using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Rank : BaseEntity
    {
        private string rankName;
        private int minScore; // הניקוד המינימלי הנדרש להשגת הדרגה

        public string RankName 
        { 
            get => rankName; 
            set => rankName = value; 
        }

        public int MinScore 
        { 
            get => minScore; 
            set => minScore = value; 
        }
    }
}
