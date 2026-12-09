using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace mvc_prodcut_ex.Models
{
    public class Feedback
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public int Rating { get; set; }
        public List<string> Topics { get; set; }
        public int CalScore
        {
            get { return Rating * 20; }
        }

        public string TopicsCsv
        {
            get { return Topics != null  ? TopicsCsv : "No Topic Selected"; }
        }
    }
}