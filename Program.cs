using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Method
{
        public class Methods
        {
                public int Calculate(decimal quantityMaterialInProduct, decimal defectsPercentage, int quantityProduct)
                {
                        if (quantityMaterialInProduct <= 0 || defectsPercentage <= 0 || quantityProduct <= 0) return -1;

                        decimal result = 0;

                        result = quantityMaterialInProduct * decimal.Parse(quantityProduct.ToString());

                        result += result * defectsPercentage / 100;

                        result = Math.Ceiling(result);

                        return int.Parse(result.ToString());
                }
        }
}