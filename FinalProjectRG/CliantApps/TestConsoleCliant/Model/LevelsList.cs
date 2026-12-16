using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class LevelsList : List<Level>
    {
        public LevelsList() { }
        public LevelsList(IEnumerable<Level> list) : base(list) { }
        public LevelsList(IEnumerable<BaseEntity> list) : base(list.Cast<Level>().ToList()) { }

        // מיון השלבים לפי הסדר הכרונולוגי במשחק
        public LevelsList OrderByLevelNumber()
        {
            return new LevelsList(this.OrderBy(l => l.LevelNumber));
        }

        // שליפת שלב ספציפי לפי מספרו
        public Level GetByNumber(int levelNumber)
        {
            return this.FirstOrDefault(l => l.LevelNumber == levelNumber);
        }
    }
}
