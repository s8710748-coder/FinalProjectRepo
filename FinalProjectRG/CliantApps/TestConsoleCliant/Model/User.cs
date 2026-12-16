// User.cs
using System;

namespace Model
{
    /// <summary>
    /// מייצגת חשבון משתמש להתחברות למערכת (טבלת UserTBL).
    /// תרגום מפתחות זרים ליחסי הכלה: מכילה אובייקט Role ואובייקט Person.
    /// </summary>
    public class User : BaseEntity
    {
        private string username;
        private string password;
        private string email;
        private int score;
        private bool isAdmin;
        private Role role;     // יחס הכלה במקום Role (FK)
        private Person person; // יחס הכלה במקום PersonId (FK)
        private bool isActive = true;
        private DateTime joinDate;
        private Rank currentRank;

        public string Username
        {
            get { return username; }
            set { username = value; }
        }

        public string Password
        {
            get { return password; }
            set { password = value; }
        }

        public string Email 
        { 
            get => email; 
            set => email = value; 
        }

        public int Score 
        { 
            get => score; 
            set => score = value; 
        }

        public bool IsAdmin 
        { 
            get => isAdmin; 
            set => isAdmin = value; 
        }

        public Role Role
        {
            get { return role; }
            set { role = value; }
        }

        public Person Person
        {
            get { return person; }
            set { person = value; }
        }

        public bool IsActive
        {
            get { return isActive; }
            set { isActive = value; }
        }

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
        public User() { }
    }
}
