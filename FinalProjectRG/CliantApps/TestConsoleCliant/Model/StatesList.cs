using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class StatesList : List<State>
    {
        public StatesList() { }
        public StatesList(IEnumerable<State> list) : base(list) { }
        public StatesList(IEnumerable<BaseEntity> list) : base(list.Cast<State>().ToList()) { }

        // סינון מדינות/אימפריות לפי יבשת או אזור גיאוגרפי
        public StatesList GetByRegion(string region)
        {
            return new StatesList(
                this.Where(s => s.Region != null && s.Region.Equals(region))
                    .OrderBy(s => s.StateName)
            );
        }

        // חיפוש מדינה/אימפריה לפי שם
        public StatesList SearchByName(string keyword)
        {
            return new StatesList(
                this.Where(s => s.StateName != null && s.StateName.Contains(keyword))
            );
        }
    }
}
