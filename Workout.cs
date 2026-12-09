using System;
using System.Collections.Generic;
using System.Text;

namespace pr8
{
    public class Workout
    {
        public DateTime Date { get; set; }
        public string Type { get; set; }
        public int Time { get; set; }
        public string Load { get; set; }
        public string Description { get; set; }
        public string ShortInfo => $"{Date.ToShortDateString()} | {Type} | {(Time / 60.0):F1} ч. | Нагрузка: {Load}";
    }
}
