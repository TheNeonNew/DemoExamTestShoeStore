using System;
using System.Collections.Generic;

namespace DemoExamTestShoeStore.Models;

public partial class ProductCategory
{
    public int IdProductCategory { get; set; }

    public string CategoryName { get; set; } = null!;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
