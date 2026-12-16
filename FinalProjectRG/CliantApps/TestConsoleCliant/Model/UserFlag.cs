using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class UserFlag : BaseEntity
    {
        private User user;
        private Flag flag;
        private DateTime unlockedDate; // תאריך פתיחת הדגל באלבום
        private int attemptsCount;     // מספר ניסיונות עד לזיהוי

        public User User 
        { 
            get => user; 
            set => user = value; 
        
        }

        public Flag Flag 
        { 
            get => flag; 
            set => flag = value; 
        }

        public DateTime UnlockedDate 
        { 
            get => unlockedDate; 
            set => unlockedDate = value; 
        }

        public int AttemptsCount 
        { 
            get => attemptsCount; 
            set => attemptsCount = value; 
        }
    }
}
