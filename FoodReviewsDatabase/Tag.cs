using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodReviewsDatabase
{
    internal class Tag
    {
        public int TagID { get; private set; }
        public string TagName { get; private set; }
        public Tag(int id, string name)
        {
            TagID = id;
            TagName = name;
        }
    }
}
