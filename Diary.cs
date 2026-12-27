using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Personal_Diary_Application
{

    public class Diary
    {
        public int id;
        public string title;
        public string content;
        public string mood;


        public static List<string> Moodslist = new List<string>
        {
        "Happy", "Tired", "Energetic", "Grateful", "Focused",
        "Frustrated", "Relaxed", "Excited", "Inspired", "Proud"
        };


    }
}
