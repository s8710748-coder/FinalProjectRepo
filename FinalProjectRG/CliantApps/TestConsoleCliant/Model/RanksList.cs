using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class RanksList : List<Rank>
    {
        public RanksList() { }
        public RanksList(IEnumerable<Rank> list) : base(list) { }
        public RanksList(IEnumerable<BaseEntity> list) : base(list.Cast<Rank>().ToList()) { }

        // חישוב הדרגה הגבוהה ביותר שהשחקן זכאי לה לפי הניקוד שצבר
        public Rank GetRankForScore(int score)
        {
            return this.Where(r => r.MinScore <= score)
                       .OrderByDescending(r => r.MinScore)
                       .FirstOrDefault();
        }
    }
}
