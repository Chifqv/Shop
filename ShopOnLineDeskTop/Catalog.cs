using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopOnLineDeskTop
{
    class Catalog
    {
        List<Product> products = new List<Product>();
        public int Count { get { return products.Count; } }
        bool desending = false;

        public Product this[int ind]
        { 
            get { return products[ind]; }
        }

        public void InitializeConstant()
        {
            products.Add(new Product("Телефон", "IPhone 17, 512 MB, 2,2 GH", 150_000));
            products.Add(new Product("Фоамиран", "5 листов, 5 мм", 200));
            products.Add(new Product("Windows", "HomeEdition, v. 11", 350_000));
        }

        public List<Product> GetAll()
        {
            return new List<Product>(products);
        }

        public List<Product> GetLowPrise()
        {
            List<Product> temp = new List<Product>();
            foreach (var item in products)
            {
                if (item.Price < 10000)
                {
                    temp.Add(item);
                }
            }
            return temp;
        }

		public List<Product> GetPhone()
		{
			List<Product> temp = new List<Product>();
			foreach (var item in products)
			{
				if (item.Name.Contains("Телефон"))
				{
					temp.Add(item);
				}
			}
			return temp;
		}

        int comparer(Product a, Product b)
        {
            if (desending)
            {
				return a.Price.CompareTo(b.Price);
			}
            else
            {
                return b.Price.CompareTo(a.Price);
			}
        }

        public List<Product> SortByPrise()
        {
            var temp = new List<Product>(products);
            temp.Sort(comparer);
            desending = !desending;
            return temp;
        }

		public List<Product> SortByName()
		{
			var temp = new List<Product>(products);
			temp.Sort((a,b) => desending ? a.Name.CompareTo(b.Name): b.Name.CompareTo(a.Name));
			desending = !desending;
			return temp;
		}


		public Product GetById(int id)
        {
            foreach (var product in products)
            { 
                if (product.Id == id) return product;
            }
            return null;
        }
    }
}
