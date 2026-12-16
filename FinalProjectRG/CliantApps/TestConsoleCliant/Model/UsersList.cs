// UsersList.cs
using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class UsersList : List<User>
    {
        public UsersList() { }
        public UsersList(IEnumerable<User> list) : base(list) { }
        public UsersList(IEnumerable<BaseEntity> list) : base(list.Cast<User>().ToList()) { }

        // סינון משתמשים פעילים בלבד
        public UsersList FilterActiveUsers()
        {
            return new UsersList(this.Where(u => u.IsActive));
        }

        // סינון משתמשים לפי תפקיד (Role)
        public UsersList FilterByRole(int roleId)
        {
            return new UsersList(this.Where(u => u.Role != null && u.Role.Id == roleId));
        }

        // טבלת שיאים (Leaderboard) - מיון מהניקוד הגבוה לנמוך
        public UsersList OrderByScoreDescending()
        {
            return new UsersList(this.OrderByDescending(u => u.Score));
        }

        // שליפת שחקנים רגילים בלבד (ללא מנהלי מערכת)
        public UsersList GetPlayersOnly()
        {
            return new UsersList(this.Where(u => !u.IsAdmin));
        }
    }
}
