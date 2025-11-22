using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantSystem
{
    public class Drink : MenuItem
    {
        public int Volume { get; }
        public bool IsAlcoholic { get; }

        public Drink(int id, string name, decimal price, string category,
                     int volume, bool isAlcoholic)
            : base(id, name, price, category)
        {
            Volume = volume;
            IsAlcoholic = isAlcoholic;
        }

        public override string GetInfo()
        {
            var alc = IsAlcoholic ? "алк." : "без алк.";
            return $"{Name} ({Volume} мл, {alc}) - {Price} грн";
        }
    }
}
