using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class FlagsList : List<Flag>
    {
        public FlagsList() { }
        public FlagsList(IEnumerable<Flag> list) : base(list) { }
        public FlagsList(IEnumerable<BaseEntity> list) : base(list.Cast<Flag>().ToList()) { }

        // שליפת כל הדגלים של מדינה/אימפריה מסוימת (לצפייה בכרטיסיות באלבום)
        public FlagsList GetFlagsByState(int stateId)
        {
            return new FlagsList(this.Where(f => f.State != null && f.State.Id == stateId));
        }

        // הגרלת 3 מסיחים שלא שייכים לאותה מדינה של הדגל הנכון!
        public FlagsList GetRandomDistractors(Flag correctFlag, int count = 3)
        {
            Random rnd = new Random();
            return new FlagsList(
                this.Where(f => f.Id != correctFlag.Id && f.State.Id != correctFlag.State.Id)
                    .OrderBy(f => rnd.Next())
                    .Take(count)
            );
        }
    }
}
