using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class UserFlagsList : List<UserFlag>
    {
        public UserFlagsList() { }
        public UserFlagsList(IEnumerable<UserFlag> list) : base(list) { }
        public UserFlagsList(IEnumerable<BaseEntity> list) : base(list.Cast<UserFlag>().ToList()) { }

        // שליפת כל הדגלים שנפתחו עבור משתמש ספציפי (למסך האלבום האישי)
        public UserFlagsList GetByUserId(int userId)
        {
            return new UserFlagsList(
                this.Where(uf => uf.User != null && uf.User.Id == userId)
                    .OrderByDescending(uf => uf.UnlockedDate)
            );
        }

        // בדיקה האם דגל מסוים כבר נפתח על ידי המשתמש
        public bool IsFlagUnlocked(int userId, int flagId)
        {
            return this.Any(uf => uf.User != null && uf.User.Id == userId &&
                                  uf.Flag != null && uf.Flag.Id == flagId);
        }
    }
}
