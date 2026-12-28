using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace ViewModel
{
    public class RankDB : BaseDB
    {
        private static RanksList list = null;

        protected override BaseEntity NewEntity()
        {
            return new Rank();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Rank rank = entity as Rank;
            rank.Id = (int)reader["Id"];
            rank.RankName = reader["RankName"].ToString();
            rank.MinScore = (int)reader["MinScore"];
            return rank;
        }

        public RanksList SelectAll()
        {
            command.CommandText = "SELECT * FROM Ranks";
            list = new RanksList(base.Select());
            return list;
        }

        public static Rank SelectById(int id)
        {
            if (list == null)
            {
                RankDB db = new RankDB();
                list = db.SelectAll();
            }
            return list.FirstOrDefault(r => r.Id == id);
        }
    }
}
