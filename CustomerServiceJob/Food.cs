using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerServiceJob
{
    internal class Food
    {
        private string foodName;
        private double foodPrice;
        private string foodImage;



        public Food(string initialFoodName, double initialFoodPrice, string initialFoodImage)
        {
            foodName = initialFoodName;
            foodPrice = initialFoodPrice;
            foodImage = initialFoodImage;

        }
        public void apple()
        {
            foodName = "Apple";
            foodPrice = 1.50;
            foodImage = "Properties.Resources.Apple";
        }


        public void beans()
        {
            foodName = "Beans";
            foodPrice = 3.00;
            foodImage = "Properties.Resources.Beans";
        }
    }
}
